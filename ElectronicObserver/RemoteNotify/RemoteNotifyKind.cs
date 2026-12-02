namespace ElectronicObserver.RemoteNotify
{
	/// <summary>
	/// 遠隔通知のイベント種。既存 Notifier 実装と 1:1 対応。None は「遠隔送信対象外」。
	/// </summary>
	public enum RemoteNotifyKind
	{
		None = 0,
		Expedition,
		Construction,
		Repair,
		Condition,
		Damage,
		AnchorageRepair,
		BaseAirCorps,
		ConditionRepair
	}
}
