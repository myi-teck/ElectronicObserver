using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using ElectronicObserver.Utility;

namespace ElectronicObserver.Window.Dialog
{
	/// <summary>
	/// リモート通知（セルフホスト ntfy 経由のスマートフォンプッシュ）の設定ダイアログ。
	/// </summary>
	public partial class DialogRemoteNotification : Form
	{
		// 本ダイアログ専有の作業コピー。呼び出し元から渡されたインスタンスは所内で一切変更しない
		private readonly Configuration.ConfigurationData.ConfigRemoteNotify _working;

		/// <summary>
		/// このダイアログで確定された設定。
		/// 入力検証を通過して OK クリック時のみ設定される（Cancel 時は未確定のままである）。
		/// </summary>
		public Configuration.ConfigurationData.ConfigRemoteNotify Result { get; private set; }

		public DialogRemoteNotification(Configuration.ConfigurationData.ConfigRemoteNotify settings)
		{
			InitializeComponent();

			_working = new Configuration.ConfigurationData.ConfigRemoteNotify();
			_working.CopyFrom(settings);

			LoadSettings(_working);
			UpdateValidationState();
		}

		private void LoadSettings(Configuration.ConfigurationData.ConfigRemoteNotify s)
		{
			RemoteNotification_Enabled.Checked = s.Enabled;
			RemoteNotification_ServerUrl.Text = s.NtfyBaseUrl;
			RemoteNotification_Topic.Text = s.NtfyTopic;
			RemoteNotification_AccessToken.Text = s.NtfyAccessToken;
			RemoteNotification_Priority.SelectedIndex = Math.Max(0, Math.Min(4, s.Priority - 1));
			RemoteNotification_AllowUntrustedTls.Checked = s.AllowUntrustedTls;

			RemoteNotification_Expedition.Checked = s.NotifyExpedition;
			RemoteNotification_Repair.Checked = s.NotifyRepair;
			RemoteNotification_Condition.Checked = s.NotifyCondition;
			RemoteNotification_Construction.Checked = s.NotifyConstruction;
			RemoteNotification_Damage.Checked = s.NotifyDamage;
			RemoteNotification_AnchorageRepair.Checked = s.NotifyAnchorageRepair;
			RemoteNotification_BaseAirCorps.Checked = s.NotifyBaseAirCorps;
			RemoteNotification_ConditionRepair.Checked = s.NotifyConditionRepair;
		}

		private void InputChanged(object sender, EventArgs e)
		{
			UpdateValidationState();
		}

		private bool ValidateInputs(out string error)
		{
			error = "";

			// マスタ無効時は送信先欄を検証しない（未入力でも OK 可）
			if (!RemoteNotification_Enabled.Checked)
				return true;

			if (!RemoteNotify.NtfyChannel.IsValidServerUrl(RemoteNotification_ServerUrl.Text))
			{
				error = "サーバーURL: http/https で、末尾スラッシュなしで入力してください。";
				return false;
			}

			if (!RemoteNotify.NtfyChannel.IsValidTopic(RemoteNotification_Topic.Text))
			{
				error = "トピック: 英数字・ハイフン(-)・アンダースコア(_) の 1〜64 文字で入力してください。";
				return false;
			}

			return true;
		}

		private void UpdateValidationState()
		{
			if (ValidateInputs(out string error))
			{
				buttonOK.Enabled = true;
				RemoteNotification_Status.Text = "";
			}
			else
			{
				buttonOK.Enabled = false;
				RemoteNotification_Status.Text = error;
			}
		}

		private async void RemoteNotification_Test_Click(object sender, EventArgs e)
		{
			RemoteNotification_Test.Enabled = false;
			RemoteNotification_Status.Text = "テスト通知を送信中...";

			try
			{
				// キューを経由せず直接 1 通（リトライなし・10 秒タイムアウトで有界）
				var (ok, detail) = await RemoteNotify.RemoteNotifier.SendTestAsync(
					RemoteNotification_ServerUrl.Text.Trim(),
					RemoteNotification_Topic.Text.Trim(),
					RemoteNotification_AccessToken.Text.Trim(),
					RemoteNotification_Priority.SelectedIndex + 1,
					RemoteNotification_AllowUntrustedTls.Checked);

				if (ok)
					RemoteNotification_Status.Text = "テスト送信に成功しました。";
				else
				{
					RemoteNotification_Status.Text = "テスト送信に失敗しました: " + detail;
					Logger.Add(3, "リモート通知: テスト送信に失敗しました。" + detail);
				}
			}
			catch (Exception ex)
			{
				RemoteNotification_Status.Text = "テスト送信に失敗しました: " + ex.Message;
				Logger.Add(3, "リモート通知: テスト送信で例外が発生しました。" + ex.Message);
			}
			finally
			{
				RemoteNotification_Test.Enabled = true;
			}
		}

		private void buttonOK_Click(object sender, EventArgs e)
		{
			if (!ValidateInputs(out _))
				return;

			// UI 値から構築。UI に載らないメンバー（Channel 等）は作業コピーの値を引き継ぐ
			var r = new Configuration.ConfigurationData.ConfigRemoteNotify();
			r.CopyFrom(_working);
			r.Enabled = RemoteNotification_Enabled.Checked;
			r.NtfyBaseUrl = RemoteNotification_ServerUrl.Text.Trim();
			r.NtfyTopic = RemoteNotification_Topic.Text.Trim();
			r.NtfyAccessToken = RemoteNotification_AccessToken.Text.Trim();
			r.Priority = RemoteNotification_Priority.SelectedIndex + 1;
			r.AllowUntrustedTls = RemoteNotification_AllowUntrustedTls.Checked;
			r.NotifyExpedition = RemoteNotification_Expedition.Checked;
			r.NotifyRepair = RemoteNotification_Repair.Checked;
			r.NotifyCondition = RemoteNotification_Condition.Checked;
			r.NotifyConstruction = RemoteNotification_Construction.Checked;
			r.NotifyDamage = RemoteNotification_Damage.Checked;
			r.NotifyAnchorageRepair = RemoteNotification_AnchorageRepair.Checked;
			r.NotifyBaseAirCorps = RemoteNotification_BaseAirCorps.Checked;
			r.NotifyConditionRepair = RemoteNotification_ConditionRepair.Checked;

			Result = r;

			this.DialogResult = System.Windows.Forms.DialogResult.OK;
			Close();
		}

		private void buttonCancel_Click(object sender, EventArgs e)
		{
			// Cancel 時は Result を確定しない（呼び出し元は OK 分岐でのみ読む）
			this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			Close();
		}
	}
}
