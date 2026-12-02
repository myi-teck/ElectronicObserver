namespace ElectronicObserver.RemoteNotify
{
	/// <summary>
	/// 遠隔通知のキューを通過するペイロード。
	/// Dispatch 時点（UI スレッド）で確定した値のみを載せる。送信側はこのスナップショット以外を設定を読まない。
	/// </summary>
	public sealed class RemoteNotifyMessage
	{
		public RemoteNotifyKind Kind;
		public string Title;
		public string Message;

		/// <summary>
		/// リトライ試行回数（0=初回・1=再試行）。
		/// </summary>
		public int Attempt;

		// 設定スナップショット（Dispatch が UI スレッドで撮る）:
		public string ServerUrl;
		public string Topic;
		public string AccessToken;
		public int Priority;
		public bool AllowUntrustedTls;
	}
}
