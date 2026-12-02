using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using ElectronicObserver.Utility;

namespace ElectronicObserver.RemoteNotify
{
	/// <summary>
	/// UI スレッドから常駐バックグラウンドコンシューマへ遠隔通知を引き渡す静的ディスパッチャ。
	/// </summary>
	public static class RemoteNotifier
	{
		static readonly ConcurrentQueue<RemoteNotifyMessage> _queue = new ConcurrentQueue<RemoteNotifyMessage>();

		// Release は必ず Enqueue の直後。安定点（コンシューマが待機中）で許可数=キュー長、処理中窓でキュー長-1 になり、
		// 「WaitAsync 成功 ⟹ キューが空でない」を担保する
		static readonly SemaphoreSlim _signal = new SemaphoreSlim(0, int.MaxValue);

		static readonly object _startLock = new object();
		// 常駐コンシューマ。_startLock 内で一度だけ起動し、以後終了しない
		static Task _consumer;

		// チャネル選択契約: v1 は単一チャネル（ntfy）のみ。送信ループは _channels 全配列への fan-out である。
		// 第 2 チャネル（BarkChannel 等）を追加する場合は単純追加を禁止し、
		// (i) 設定値（ConfigRemoteNotify.Channel）によるチャネル選択ロジックの設計（安全側の既定）
		// または (ii) fan-out が意図的であることの設計明記（チャネル毎の結果結合・リトライ・ログ方針を含む）
		// のいずれかを必ず行う——いずれも定義しない単純追加は同一メッセージの二重送信になる
		static readonly IRemoteNotifyChannel[] _channels = { new NtfyChannel() };

		// 滞留上限（通）。通常 enqueue とリトライ再エンキューの全経路に適用する
		const int MaxQueueCount = 200;


		/// <summary>
		/// UI スレッドから呼ぶ（NotifierBase.Notify 内）。
		/// ゲート判定 → ペイロード＋設定スナップショットの構築 → enqueue → 合図 → （初回のみ）コンシューマ起動。
		/// 設定書込との競合を構造的に排除するため、このスナップショット以外はコンシューマが設定を読まない。
		/// </summary>
		public static void Dispatch(Notifier.NotifierBase notifier)
		{
			var cfg = Configuration.Config.RemoteNotify;
			if (cfg == null || !cfg.Enabled) return;

			var kind = notifier.RemoteKind;
			if (kind == RemoteNotifyKind.None || !cfg.IsEnabledFor(kind)) return;

			var m = new RemoteNotifyMessage
			{
				Kind = kind,
				Title = notifier.DialogData.Title,
				Message = notifier.DialogData.Message,
				ServerUrl = cfg.NtfyBaseUrl,
				Topic = cfg.NtfyTopic,
				AccessToken = cfg.NtfyAccessToken,
				Priority = cfg.Priority,
				AllowUntrustedTls = cfg.AllowUntrustedTls
			};

			// サーバー長時間障害時の無限滞留を防止
			if (_queue.Count >= MaxQueueCount)
			{
				Logger.Add(3, "リモート通知: キュー上限超過で破棄（" + m.Title + "）");
				return;
			}

			_queue.Enqueue(m);
			_signal.Release();
			EnsureConsumerStarted();
		}

		static void EnsureConsumerStarted()
		{
			// ロックの保持範囲はフラグ確認と Task.Run のみ（ネットワーク・ブロッキング無し）
			lock (_startLock)
			{
				if (_consumer == null)
					_consumer = Task.Run(LoopAsync);
			}
		}

		static async Task LoopAsync()
		{
			// 単一コンシューマで順次送信（1 回リトライは末尾再エンキューのため後続に後回しされることがある）
			while (true)
			{
				await _signal.WaitAsync();
				RemoteNotifyMessage m = null;
				try
				{
					// 「WaitAsync 成功 ⟹ キュー ≥ 1」により理論上到達不能。防御的ガード
					if (!_queue.TryDequeue(out m))
						continue;

					bool ok = false;
					foreach (var ch in _channels)
						if (ch.IsConfigured(m))
							ok = await ch.SendAsync(m, CancellationToken.None) || ok;

					if (!ok)
					{
						if (m.Attempt == 0)
						{
							// 1 回だけ再エンキュー（再エンキューも必ず Release と対で実行する）
							m.Attempt = 1;
							if (_queue.Count < MaxQueueCount)
							{
								_queue.Enqueue(m);
								_signal.Release();
							}
							else
								Logger.Add(3, "リモート通知: キュー上限で破棄（" + m.Title + "）");
						}
						else
							// 最終失敗のみ記録（試行回数は 1 件からリトライ発生が読めるように）。リトライ成功はログゼロ
							Logger.Add(3, "リモート通知: 送信失敗（" + (m.Attempt + 1) + " 回試行・" + m.Title + "）");
					}
				}
				catch (Exception ex)
				{
					// メッセージ処理経路の例外はここで終端。ループは生存し次のメッセージを処理する
					Logger.Add(3, "リモート通知: 処理例外（" + (m?.Title ?? "") + " / " + ex.Message + "）");
				}
			}
		}

		/// <summary>
		/// 設定ダイアログ「テスト送信」用（キューを経由せず直接 1 通・リトライなし・結果を返す）。
		/// キュー送信と同じチャネルインスタンスを使う（TLS 方針別のクライアント選択経路も同一）。
		/// </summary>
		public static async Task<(bool ok, string detail)> SendTestAsync(string url, string topic, string token, int priority, bool allowUntrustedTls)
		{
			var m = new RemoteNotifyMessage
			{
				Kind = RemoteNotifyKind.Expedition,
				Title = "テスト通知",
				Message = "ElectronicObserver",
				ServerUrl = url,
				Topic = topic,
				AccessToken = token,
				Priority = priority,
				AllowUntrustedTls = allowUntrustedTls
			};

			foreach (var ch in _channels)
			{
				if (ch.IsConfigured(m) && ch is NtfyChannel ntfy)
					return await ntfy.SendWithDetailAsync(m, CancellationToken.None);
			}

			return (false, "送信先が設定されていません。");
		}
	}
}
