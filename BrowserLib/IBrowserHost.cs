using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace BrowserLib
{
	/// <summary>
	/// FormBrowserHostのインターフェス
	/// WCFでプロセス間通信用
	/// </summary>
	[ServiceContract]
	public interface IBrowserHost
	{
		/// <summary>
		/// ブラウザ側で必要な設定情報
		/// </summary>
		BrowserConfiguration Configuration
		{
			[OperationContract]
			get;
		}

		/// <summary>
		/// キーメッセージの送り先
		/// </summary>
		IntPtr HWND
		{
			[OperationContract]
			get;
		}

		/// <summary>
		/// ブラウザのウィンドウハンドルが作成されたあとホスト側で処理するために呼び出す
		/// </summary>
		[OperationContract]
		void ConnectToBrowser(IntPtr hwnd);

		/// <summary>
		/// エラー報告
		/// 例外は送れるのかよく分からなかったら例外の名前だけ送るようにした
		/// </summary>
		[OperationContract]
		void SendErrorReport(string exceptionName, string message);

		/// <summary>
		/// ログ追加
		/// </summary>
		[OperationContract]
		void AddLog(int priority, string message);

		[OperationContract]
		void ConfigurationUpdated(BrowserConfiguration config);

		[OperationContract]
		void GetIconResource();

		[OperationContract]
		void RequestNavigation(string baseurl);

		[OperationContract]
		void SetProxyCompleted();

		[OperationContract]
		void ClearCache();

		/// <summary>
		/// ダミー映像トグルの永続値を Settings XML へ保存する（全トグル経路・自己治癒から送信）。
		/// BrowserConfiguration のスナップショットへは意図的に載せない — ConfigurationUpdated は
		/// 全ブラウザ設定をブラウザ側コピーで上書きし BGM ミュートまで再適用するため（FormBrowserHost.ConfigurationUpdated 参照）、
		/// 無関係な設定確定をトグル操作に紐づけないこと。
		/// </summary>
		[OperationContract]
		void SetDummyVideoPersisted(bool enabled);

		/// <summary>
		/// 任務データおよび任務進捗を初期化する（FormQuest の初期化と同等）。
		/// </summary>
		[OperationContract]
		void ResetQuestProgress();
	}

	/// <summary>
	/// ブラウザ側で必要な設定をまとめた
	/// 更新があったときにまとめて送る
	/// </summary>
	[DataContract]
	public class BrowserConfiguration
	{
		/// <summary>
		/// ブラウザの拡大率 10-1000(%)
		/// </summary>
		[DataMember]
		public double ZoomRate { get; set; }

		/// <summary>
		/// ブラウザをウィンドウサイズに合わせる
		/// </summary>
		[DataMember]
		public bool ZoomFit { get; set; }

		/// <summary>
		/// ログインページのURL
		/// </summary>
		[DataMember]
		public string LogInPageURL { get; set; }

		/// <summary>
		/// ブラウザを有効にするか
		/// </summary>
		[DataMember]
		public bool IsEnabled { get; set; }

		/// <summary>
		/// スクリーンショットの保存先フォルダ
		/// </summary>
		[DataMember]
		public string ScreenShotPath { get; set; }

		/// <summary>
		/// スクリーンショットのフォーマット
		/// 1=jpeg, 2=png
		/// </summary>
		[DataMember]
		public int ScreenShotFormat { get; set; }

		/// <summary>
		/// スクリーンショットの保存モード
		/// </summary>
		[DataMember]
		public int ScreenShotSaveMode { get; set; }

		/// <summary>
		/// 適用するスタイルシート
		/// </summary>
		[DataMember]
		public string StyleSheet { get; set; }

		/// <summary>
		/// スクロール可能かどうか
		/// </summary>
		[DataMember]
		public bool IsScrollable { get; set; }

		/// <summary>
		/// スタイルシートを適用するか
		/// </summary>
		[DataMember]
		public bool AppliesStyleSheet { get; set; }

		/// <summary>
		/// カラーフィルタ(グレースケール)を適用するか
		/// </summary>
		[DataMember]
		public bool AppliesColorFilter { get; set; }

		/// <summary>
		/// 適用するブラウザカラーフィルタ・プライバシーフィルタのモード
		/// </summary>
		[DataMember]
		public int ColorFilterMode { get; set; }

		/// <summary>
		/// ホバー時のみ表示するカバー機能（目隠し）を適用するか
		/// </summary>
		[DataMember]
		public bool AppliesHoverCover { get; set; }

		/// <summary>
		/// DMMによるページ更新ダイアログを表示するか
		/// </summary>
		[DataMember]
		public bool IsDMMreloadDialogDestroyable { get; set; }

		/// <summary>
		/// スクリーンショットにおいて、Twitter の画像圧縮を回避するか
		/// </summary>
		[DataMember]
		public bool AvoidTwitterDeterioration { get; set; }

		/// <summary>
		/// ツールメニューの配置
		/// </summary>
		[DataMember]
		public int ToolMenuDockStyle { get; set; }

		/// <summary>
		/// ツールメニューの可視性
		/// </summary>
		[DataMember]
		public bool IsToolMenuVisible { get; set; }

		/// <summary>
		/// 再読み込み時に確認ダイアログを入れるか
		/// </summary>
		[DataMember]
		public bool ConfirmAtRefresh { get; set; }

		/// <summary>
		/// 現在の音量
		/// </summary>
		[DataMember]
		public float Volume { get; set; }

		/// <summary>
		/// ミュートかどうか
		/// </summary>
		[DataMember]
		public bool IsMute { get; set; }

		/// <summary>
		/// ハードウェアアクセラレーションを有効にするか
		/// </summary>
		[DataMember]
		public bool HardwareAccelerationEnabled { get; set; }

		/// <summary>
		/// 描画バッファを保持するか
		/// </summary>
		[DataMember]
		public bool PreserveDrawingBuffer { get; set; }

		/// <summary>
		/// カラープロファイルを sRGB 固定にするか
		/// </summary>
		[DataMember]
		public bool ForceColorProfile { get; set; }

        /// <summary>
        /// ブラウザのログを保存するか
        /// </summary>
        [DataMember]
        public bool SavesBrowserLog { get; set; }

		/// <summary>
		/// デバッグメニューを有効にするか
		/// </summary>
		[DataMember]
		public bool EnableDebugMenu { get; set; }

		/// <summary>
		/// リモート操作サーバーのポート番号
		/// </summary>
		[DataMember]
		public int RemoteControllerPort { get; set; }

		/// <summary>
		/// リモート操作サーバーのリッスンIPアドレス
		/// </summary>
		[DataMember]
		public string RemoteControllerAddress { get; set; }

		/// <summary>
		/// リモート操作サーバーのログインパスワード（空=認証なし）
		/// </summary>
		[DataMember]
		public string RemoteControllerPassword { get; set; }

		/// <summary>
		/// リモート操作の入力時に CEF の論理フォーカスを自動的に取り直すか
		/// </summary>
		[DataMember]
		public bool RemoteInputFocusRecovery { get; set; }

		/// <summary>
		/// WebCodecs モードを有効にするか
		/// </summary>
		[DataMember]
		public bool WebCodecsEnabled { get; set; }

		/// <summary>
		/// WebCodecs エンコーダのビットレート（bps）
		/// </summary>
		[DataMember]
		public int WebCodecsBitrate { get; set; }

		/// <summary>
		/// WebCodecs エンコーダの FPS
		/// </summary>
		[DataMember]
		public double WebCodecsFps { get; set; }
	}
}
