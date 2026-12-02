using System.Threading.Tasks;

namespace ElectronicObserver.RemoteNotify
{
	/// <summary>
	/// 遠隔通知の送信チャネル。
	/// 実装は呼び出しスレッドが UI スレッドになることはない（常駐バックグラウンドコンシューマ／テスト送信ハンドラから呼ばれる）。
	/// </summary>
	public interface IRemoteNotifyChannel
	{
		/// <summary>
		/// ペイロードの送信先が設定済みで送信可能か（無効なら false=何もしない）。
		/// </summary>
		bool IsConfigured(RemoteNotifyMessage m);

		/// <summary>
		/// 1 通送る。成功 true・失敗 false（例外は内部で握らず戻り値化。呼び出し元がログする）。
		/// </summary>
		Task<bool> SendAsync(RemoteNotifyMessage m, System.Threading.CancellationToken ct);
	}
}
