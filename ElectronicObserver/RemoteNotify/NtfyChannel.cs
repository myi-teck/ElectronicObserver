using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ElectronicObserver.RemoteNotify
{
	/// <summary>
	/// ntfy サーバー（セルフホスト）への送信チャネル。
	/// 日本語本文をヘッダに乗せないため JSON 公開（POST {ServerUrl}/）を使う。
	/// </summary>
	public sealed class NtfyChannel : IRemoteNotifyChannel
	{
		// TLS 方針別のクライアント 2 個（接続プールも別）。
		// 検証コールバックは新規接続の TLS ハンドシェイク時のみ呼ばれるため、方針をインスタンス状態に載せられない——
		// 方針でクライアントを分けることで、プール済み接続の信頼レベルを常に Dispatch 時点のスナップショットと一致させる。
		static readonly HttpClient _strict = NewClient((request, certificate, chain, errors) => errors == SslPolicyErrors.None);
		static readonly HttpClient _insecure = NewClient((request, certificate, chain, errors) => true);

		// 日本語の過剰エスケープを避ける（ntfy は UTF-8 ボディをそのまま配信する）
		static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
		{
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		};

		// ntfy の本文上限（バイト、既定 message-size-limit）。上限と等しい本文はサーバーが attachment と見なすため
		// （ntfy v2.38.3 util.Peek: LimitReached は read == limit で成立し、等長ボディは attachment 経路へ落ちる・
		// attachments 無効のサーバーでは 400 を返す）、通知として確実に配信される最大サイズは上限未満
		const int MaxMessageBytes = 4096;

		static readonly Regex TopicPattern = new Regex(@"^[-_A-Za-z0-9]{1,64}$", RegexOptions.Compiled);

		// 種別 emoji タグ（ntfy 公式 emoji リストに実在する short name のみ）
		static readonly Dictionary<RemoteNotifyKind, string> KindTags = new Dictionary<RemoteNotifyKind, string>
		{
			{ RemoteNotifyKind.Expedition, "ship" },
			{ RemoteNotifyKind.Construction, "gear" },
			{ RemoteNotifyKind.Repair, "wrench" },
			{ RemoteNotifyKind.Condition, "zzz" },
			{ RemoteNotifyKind.Damage, "skull" },
			{ RemoteNotifyKind.AnchorageRepair, "anchor" },
			{ RemoteNotifyKind.BaseAirCorps, "airplane" },
			{ RemoteNotifyKind.ConditionRepair, "package" }
		};


		/// <summary>
		/// サーバー URL が ntfy 送信先に妥当か（http/https スキーム・末尾スラッシュ不可）。
		/// iOS アプリの Default Server 指定と文字列が完全一致しなければならないため末尾スラッシュは拒否する。
		/// </summary>
		public static bool IsValidServerUrl(string url)
		{
			if (string.IsNullOrWhiteSpace(url))
				return false;

			string u = url.Trim();
			if (u.EndsWith("/"))
				return false;

			return Uri.TryCreate(u, UriKind.Absolute, out var uri)
				&& !string.IsNullOrEmpty(uri.Host)
				&& (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
		}

		/// <summary>
		/// トピック名が ntfy の命名規則（[-_A-Za-z0-9] 最大 64 文字）に合致するか。
		/// </summary>
		public static bool IsValidTopic(string topic)
		{
			return !string.IsNullOrEmpty(topic) && TopicPattern.IsMatch(topic.Trim());
		}


		public bool IsConfigured(RemoteNotifyMessage m)
		{
			return m != null
				&& IsValidServerUrl(m.ServerUrl)
				&& IsValidTopic(m.Topic)
				&& m.Priority >= 1 && m.Priority <= 5;
		}

		/// <summary>
		/// 1 通送る（結果と失敗要約を返す）。キュー送信は戻り値の ok のみを利用する。
		/// </summary>
		public async Task<(bool ok, string detail)> SendWithDetailAsync(RemoteNotifyMessage m, System.Threading.CancellationToken ct)
		{
			try
			{
				if (!IsConfigured(m))
					return (false, "送信先が設定されていません（URL・トピック・優先度）。");

				// 上限以上は attachment 化（または 400）され通知として表示されないため本文として送らない
				if (Encoding.UTF8.GetByteCount(m.Message ?? "") >= MaxMessageBytes)
					return (false, "本文は " + MaxMessageBytes + " バイト未満である必要があります。");

				// TLS 方針は送信スナップショットで選ぶ（検証時点でライブ設定は読まない）
				var client = m.AllowUntrustedTls ? _insecure : _strict;

				var payload = new
				{
					topic = m.Topic.Trim(),
					title = m.Title,
					message = m.Message,
					priority = m.Priority,
					tags = KindTags.TryGetValue(m.Kind, out var tag) ? new[] { tag } : Array.Empty<string>()
				};

				using (var content = new StringContent(JsonSerializer.Serialize(payload, JsonOptions), Encoding.UTF8, "application/json"))
				{
					using (var request = new HttpRequestMessage(HttpMethod.Post, m.ServerUrl.Trim() + "/") { Content = content })
					{
						// トークン空 = 認証なし（匿名 write を許す LAN/VPN 形態のみ）
						if (!string.IsNullOrEmpty(m.AccessToken))
							request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", m.AccessToken.Trim());

						using (var response = await client.SendAsync(request, ct).ConfigureAwait(false))
						{
							if (response.IsSuccessStatusCode)
								return (true, "");

							var body = await response.Content.ReadAsStringAsync();
							return (false, (int)response.StatusCode + " " + body);
						}
					}
				}

			}
			catch (Exception ex)
			{
				return (false, ex.Message);
			}
		}

		async Task<bool> IRemoteNotifyChannel.SendAsync(RemoteNotifyMessage m, System.Threading.CancellationToken ct)
		{
			var (ok, _) = await SendWithDetailAsync(m, ct);
			return ok;
		}


		static HttpClient NewClient(Func<HttpRequestMessage, X509Certificate2, X509Chain, SslPolicyErrors, bool> certificateValidation)
		{
			return new HttpClient(new HttpClientHandler
			{
				ServerCertificateCustomValidationCallback = certificateValidation
			})
			{
				Timeout = TimeSpan.FromSeconds(10)
			};
		}
	}
}
