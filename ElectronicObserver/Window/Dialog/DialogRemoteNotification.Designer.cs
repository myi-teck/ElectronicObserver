namespace ElectronicObserver.Window.Dialog
{
	partial class DialogRemoteNotification
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
			this.RemoteNotification_Enabled = new System.Windows.Forms.CheckBox();
			this.labelServerUrl = new System.Windows.Forms.Label();
			this.RemoteNotification_ServerUrl = new System.Windows.Forms.TextBox();
			this.labelTopic = new System.Windows.Forms.Label();
			this.RemoteNotification_Topic = new System.Windows.Forms.TextBox();
			this.labelAccessToken = new System.Windows.Forms.Label();
			this.RemoteNotification_AccessToken = new System.Windows.Forms.TextBox();
			this.labelTokenNote = new System.Windows.Forms.Label();
			this.labelPriority = new System.Windows.Forms.Label();
			this.RemoteNotification_Priority = new System.Windows.Forms.ComboBox();
			this.RemoteNotification_AllowUntrustedTls = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_GroupRequired = new System.Windows.Forms.GroupBox();
			this.RemoteNotification_Expedition = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_Repair = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_Condition = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_GroupOthers = new System.Windows.Forms.GroupBox();
			this.RemoteNotification_Construction = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_Damage = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_AnchorageRepair = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_BaseAirCorps = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_ConditionRepair = new System.Windows.Forms.CheckBox();
			this.RemoteNotification_Test = new System.Windows.Forms.Button();
			this.RemoteNotification_Status = new System.Windows.Forms.Label();
			this.buttonOK = new System.Windows.Forms.Button();
			this.buttonCancel = new System.Windows.Forms.Button();
			this.RemoteNotification_GroupRequired.SuspendLayout();
			this.RemoteNotification_GroupOthers.SuspendLayout();
			this.SuspendLayout();
			// 
			// RemoteNotification_Enabled
			// 
			this.RemoteNotification_Enabled.AutoSize = true;
			this.RemoteNotification_Enabled.Location = new System.Drawing.Point(12, 14);
			this.RemoteNotification_Enabled.Name = "RemoteNotification_Enabled";
			this.RemoteNotification_Enabled.Size = new System.Drawing.Size(130, 19);
			this.RemoteNotification_Enabled.TabIndex = 0;
			this.RemoteNotification_Enabled.Text = "遠隔通知を有効にする";
			this.RemoteNotification_Enabled.UseVisualStyleBackColor = true;
			this.RemoteNotification_Enabled.CheckedChanged += new System.EventHandler(this.InputChanged);
			// 
			// labelServerUrl
			// 
			this.labelServerUrl.AutoSize = true;
			this.labelServerUrl.Location = new System.Drawing.Point(12, 47);
			this.labelServerUrl.Name = "labelServerUrl";
			this.labelServerUrl.Size = new System.Drawing.Size(70, 12);
			this.labelServerUrl.TabIndex = 1;
			this.labelServerUrl.Text = "サーバーURL:";
			// 
			// RemoteNotification_ServerUrl
			// 
			this.RemoteNotification_ServerUrl.Location = new System.Drawing.Point(120, 44);
			this.RemoteNotification_ServerUrl.Name = "RemoteNotification_ServerUrl";
			this.RemoteNotification_ServerUrl.Size = new System.Drawing.Size(320, 19);
			this.RemoteNotification_ServerUrl.TabIndex = 2;
			this.RemoteNotification_ServerUrl.TextChanged += new System.EventHandler(this.InputChanged);
			// 
			// labelTopic
			// 
			this.labelTopic.AutoSize = true;
			this.labelTopic.Location = new System.Drawing.Point(12, 76);
			this.labelTopic.Name = "labelTopic";
			this.labelTopic.Size = new System.Drawing.Size(43, 12);
			this.labelTopic.TabIndex = 3;
			this.labelTopic.Text = "トピック:";
			// 
			// RemoteNotification_Topic
			// 
			this.RemoteNotification_Topic.Location = new System.Drawing.Point(120, 73);
			this.RemoteNotification_Topic.Name = "RemoteNotification_Topic";
			this.RemoteNotification_Topic.Size = new System.Drawing.Size(320, 19);
			this.RemoteNotification_Topic.TabIndex = 4;
			this.RemoteNotification_Topic.TextChanged += new System.EventHandler(this.InputChanged);
			// 
			// labelAccessToken
			// 
			this.labelAccessToken.AutoSize = true;
			this.labelAccessToken.Location = new System.Drawing.Point(12, 105);
			this.labelAccessToken.Name = "labelAccessToken";
			this.labelAccessToken.Size = new System.Drawing.Size(97, 12);
			this.labelAccessToken.TabIndex = 5;
			this.labelAccessToken.Text = "アクセストークン:";
			// 
			// RemoteNotification_AccessToken
			// 
			this.RemoteNotification_AccessToken.Location = new System.Drawing.Point(120, 102);
			this.RemoteNotification_AccessToken.Name = "RemoteNotification_AccessToken";
			this.RemoteNotification_AccessToken.Size = new System.Drawing.Size(320, 19);
			this.RemoteNotification_AccessToken.TabIndex = 6;
			this.RemoteNotification_AccessToken.UseSystemPasswordChar = true;
			// 
			// labelTokenNote
			// 
			this.labelTokenNote.AutoSize = true;
			this.labelTokenNote.ForeColor = System.Drawing.Color.Gray;
			this.labelTokenNote.Location = new System.Drawing.Point(120, 125);
			this.labelTokenNote.Name = "labelTokenNote";
			this.labelTokenNote.Size = new System.Drawing.Size(280, 12);
			this.labelTokenNote.TabIndex = 7;
			this.labelTokenNote.Text = "※ トークンは設定ファイル（Configuration.xml）に平文で保存されます。";
			// 
			// labelPriority
			// 
			this.labelPriority.AutoSize = true;
			this.labelPriority.Location = new System.Drawing.Point(12, 156);
			this.labelPriority.Name = "labelPriority";
			this.labelPriority.Size = new System.Drawing.Size(43, 12);
			this.labelPriority.TabIndex = 8;
			this.labelPriority.Text = "優先度:";
			// 
			// RemoteNotification_Priority
			// 
			this.RemoteNotification_Priority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.RemoteNotification_Priority.FormattingEnabled = true;
			this.RemoteNotification_Priority.Items.AddRange(new object[] {
				"1 (最小)",
				"2",
				"3",
				"4",
				"5 (最大)"});
			this.RemoteNotification_Priority.Location = new System.Drawing.Point(120, 153);
			this.RemoteNotification_Priority.Name = "RemoteNotification_Priority";
			this.RemoteNotification_Priority.Size = new System.Drawing.Size(120, 20);
			this.RemoteNotification_Priority.TabIndex = 9;
			this.RemoteNotification_Priority.SelectedIndex = 2;
			this.RemoteNotification_Priority.SelectedIndexChanged += new System.EventHandler(this.InputChanged);
			// 
			// RemoteNotification_AllowUntrustedTls
			// 
			this.RemoteNotification_AllowUntrustedTls.AutoSize = true;
			this.RemoteNotification_AllowUntrustedTls.Location = new System.Drawing.Point(12, 183);
			this.RemoteNotification_AllowUntrustedTls.Name = "RemoteNotification_AllowUntrustedTls";
			this.RemoteNotification_AllowUntrustedTls.Size = new System.Drawing.Size(272, 19);
			this.RemoteNotification_AllowUntrustedTls.TabIndex = 10;
			this.RemoteNotification_AllowUntrustedTls.Text = "自己署名TLS証明書を許可する（LAN運用）";
			this.RemoteNotification_AllowUntrustedTls.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_GroupRequired
			// 
			this.RemoteNotification_GroupRequired.Controls.Add(this.RemoteNotification_Expedition);
			this.RemoteNotification_GroupRequired.Controls.Add(this.RemoteNotification_Repair);
			this.RemoteNotification_GroupRequired.Controls.Add(this.RemoteNotification_Condition);
			this.RemoteNotification_GroupRequired.Location = new System.Drawing.Point(12, 209);
			this.RemoteNotification_GroupRequired.Name = "RemoteNotification_GroupRequired";
			this.RemoteNotification_GroupRequired.Size = new System.Drawing.Size(432, 70);
			this.RemoteNotification_GroupRequired.TabIndex = 11;
			this.RemoteNotification_GroupRequired.TabStop = false;
			this.RemoteNotification_GroupRequired.Text = "必須イベント（既定ON）";
			// 
			// RemoteNotification_Expedition
			// 
			this.RemoteNotification_Expedition.AutoSize = true;
			this.RemoteNotification_Expedition.Checked = true;
			this.RemoteNotification_Expedition.CheckState = System.Windows.Forms.CheckState.Checked;
			this.RemoteNotification_Expedition.Location = new System.Drawing.Point(12, 27);
			this.RemoteNotification_Expedition.Name = "RemoteNotification_Expedition";
			this.RemoteNotification_Expedition.Size = new System.Drawing.Size(83, 19);
			this.RemoteNotification_Expedition.TabIndex = 0;
			this.RemoteNotification_Expedition.Text = "遠征帰還";
			this.RemoteNotification_Expedition.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_Repair
			// 
			this.RemoteNotification_Repair.AutoSize = true;
			this.RemoteNotification_Repair.Checked = true;
			this.RemoteNotification_Repair.CheckState = System.Windows.Forms.CheckState.Checked;
			this.RemoteNotification_Repair.Location = new System.Drawing.Point(152, 27);
			this.RemoteNotification_Repair.Name = "RemoteNotification_Repair";
			this.RemoteNotification_Repair.Size = new System.Drawing.Size(95, 19);
			this.RemoteNotification_Repair.TabIndex = 1;
			this.RemoteNotification_Repair.Text = "入渠修理完了";
			this.RemoteNotification_Repair.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_Condition
			// 
			this.RemoteNotification_Condition.AutoSize = true;
			this.RemoteNotification_Condition.Checked = true;
			this.RemoteNotification_Condition.CheckState = System.Windows.Forms.CheckState.Checked;
			this.RemoteNotification_Condition.Location = new System.Drawing.Point(292, 27);
			this.RemoteNotification_Condition.Name = "RemoteNotification_Condition";
			this.RemoteNotification_Condition.Size = new System.Drawing.Size(71, 19);
			this.RemoteNotification_Condition.TabIndex = 2;
			this.RemoteNotification_Condition.Text = "疲労回復";
			this.RemoteNotification_Condition.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_GroupOthers
			// 
			this.RemoteNotification_GroupOthers.Controls.Add(this.RemoteNotification_Construction);
			this.RemoteNotification_GroupOthers.Controls.Add(this.RemoteNotification_Damage);
			this.RemoteNotification_GroupOthers.Controls.Add(this.RemoteNotification_AnchorageRepair);
			this.RemoteNotification_GroupOthers.Controls.Add(this.RemoteNotification_BaseAirCorps);
			this.RemoteNotification_GroupOthers.Controls.Add(this.RemoteNotification_ConditionRepair);
			this.RemoteNotification_GroupOthers.Location = new System.Drawing.Point(12, 285);
			this.RemoteNotification_GroupOthers.Name = "RemoteNotification_GroupOthers";
			this.RemoteNotification_GroupOthers.Size = new System.Drawing.Size(432, 86);
			this.RemoteNotification_GroupOthers.TabIndex = 12;
			this.RemoteNotification_GroupOthers.TabStop = false;
			this.RemoteNotification_GroupOthers.Text = "その他のイベント（既定OFF）";
			// 
			// RemoteNotification_Construction
			// 
			this.RemoteNotification_Construction.AutoSize = true;
			this.RemoteNotification_Construction.Location = new System.Drawing.Point(12, 27);
			this.RemoteNotification_Construction.Name = "RemoteNotification_Construction";
			this.RemoteNotification_Construction.Size = new System.Drawing.Size(83, 19);
			this.RemoteNotification_Construction.TabIndex = 0;
			this.RemoteNotification_Construction.Text = "建造完了";
			this.RemoteNotification_Construction.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_Damage
			// 
			this.RemoteNotification_Damage.AutoSize = true;
			this.RemoteNotification_Damage.Location = new System.Drawing.Point(152, 27);
			this.RemoteNotification_Damage.Name = "RemoteNotification_Damage";
			this.RemoteNotification_Damage.Size = new System.Drawing.Size(83, 19);
			this.RemoteNotification_Damage.TabIndex = 1;
			this.RemoteNotification_Damage.Text = "大破進撃";
			this.RemoteNotification_Damage.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_AnchorageRepair
			// 
			this.RemoteNotification_AnchorageRepair.AutoSize = true;
			this.RemoteNotification_AnchorageRepair.Location = new System.Drawing.Point(292, 27);
			this.RemoteNotification_AnchorageRepair.Name = "RemoteNotification_AnchorageRepair";
			this.RemoteNotification_AnchorageRepair.Size = new System.Drawing.Size(71, 19);
			this.RemoteNotification_AnchorageRepair.TabIndex = 2;
			this.RemoteNotification_AnchorageRepair.Text = "泊地修理";
			this.RemoteNotification_AnchorageRepair.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_BaseAirCorps
			// 
			this.RemoteNotification_BaseAirCorps.AutoSize = true;
			this.RemoteNotification_BaseAirCorps.Location = new System.Drawing.Point(12, 51);
			this.RemoteNotification_BaseAirCorps.Name = "RemoteNotification_BaseAirCorps";
			this.RemoteNotification_BaseAirCorps.Size = new System.Drawing.Size(83, 19);
			this.RemoteNotification_BaseAirCorps.TabIndex = 3;
			this.RemoteNotification_BaseAirCorps.Text = "基地航空隊";
			this.RemoteNotification_BaseAirCorps.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_ConditionRepair
			// 
			this.RemoteNotification_ConditionRepair.AutoSize = true;
			this.RemoteNotification_ConditionRepair.Location = new System.Drawing.Point(152, 51);
			this.RemoteNotification_ConditionRepair.Name = "RemoteNotification_ConditionRepair";
			this.RemoteNotification_ConditionRepair.Size = new System.Drawing.Size(95, 19);
			this.RemoteNotification_ConditionRepair.TabIndex = 4;
			this.RemoteNotification_ConditionRepair.Text = "母港給糧艦";
			this.RemoteNotification_ConditionRepair.UseVisualStyleBackColor = true;
			// 
			// RemoteNotification_Test
			// 
			this.RemoteNotification_Test.Location = new System.Drawing.Point(12, 381);
			this.RemoteNotification_Test.Name = "RemoteNotification_Test";
			this.RemoteNotification_Test.Size = new System.Drawing.Size(100, 25);
			this.RemoteNotification_Test.TabIndex = 13;
			this.RemoteNotification_Test.Text = "テスト送信";
			this.RemoteNotification_Test.UseVisualStyleBackColor = true;
			this.RemoteNotification_Test.Click += new System.EventHandler(this.RemoteNotification_Test_Click);
			// 
			// RemoteNotification_Status
			// 
			this.RemoteNotification_Status.AutoSize = true;
			this.RemoteNotification_Status.Location = new System.Drawing.Point(120, 387);
			this.RemoteNotification_Status.Name = "RemoteNotification_Status";
			this.RemoteNotification_Status.Size = new System.Drawing.Size(0, 12);
			this.RemoteNotification_Status.TabIndex = 14;
			// 
			// buttonOK
			// 
			this.buttonOK.Location = new System.Drawing.Point(268, 417);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.Size = new System.Drawing.Size(80, 25);
			this.buttonOK.TabIndex = 15;
			this.buttonOK.Text = "OK";
			this.buttonOK.UseVisualStyleBackColor = true;
			this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
			// 
			// buttonCancel
			// 
			this.buttonCancel.Location = new System.Drawing.Point(353, 417);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.Size = new System.Drawing.Size(80, 25);
			this.buttonCancel.TabIndex = 16;
			this.buttonCancel.Text = "キャンセル";
			this.buttonCancel.UseVisualStyleBackColor = true;
			this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
			// 
			// DialogRemoteNotification
			// 
			this.AcceptButton = this.buttonOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.buttonCancel;
			this.ClientSize = new System.Drawing.Size(460, 454);
			this.Controls.Add(this.RemoteNotification_Enabled);
			this.Controls.Add(this.labelServerUrl);
			this.Controls.Add(this.RemoteNotification_ServerUrl);
			this.Controls.Add(this.labelTopic);
			this.Controls.Add(this.RemoteNotification_Topic);
			this.Controls.Add(this.labelAccessToken);
			this.Controls.Add(this.RemoteNotification_AccessToken);
			this.Controls.Add(this.labelTokenNote);
			this.Controls.Add(this.labelPriority);
			this.Controls.Add(this.RemoteNotification_Priority);
			this.Controls.Add(this.RemoteNotification_AllowUntrustedTls);
			this.Controls.Add(this.RemoteNotification_GroupRequired);
			this.Controls.Add(this.RemoteNotification_GroupOthers);
			this.Controls.Add(this.RemoteNotification_Test);
			this.Controls.Add(this.RemoteNotification_Status);
			this.Controls.Add(this.buttonOK);
			this.Controls.Add(this.buttonCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "DialogRemoteNotification";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "リモート通知の設定";
			this.toolTip1.SetToolTip(this.RemoteNotification_Topic, "実質パスワードです。32 文字以上のランダム値を推奨します");
			this.RemoteNotification_GroupRequired.ResumeLayout(false);
			this.RemoteNotification_GroupRequired.PerformLayout();
			this.RemoteNotification_GroupOthers.ResumeLayout(false);
			this.RemoteNotification_GroupOthers.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private System.Windows.Forms.ToolTip toolTip1;
		private System.Windows.Forms.CheckBox RemoteNotification_Enabled;
		private System.Windows.Forms.Label labelServerUrl;
		private System.Windows.Forms.TextBox RemoteNotification_ServerUrl;
		private System.Windows.Forms.Label labelTopic;
		private System.Windows.Forms.TextBox RemoteNotification_Topic;
		private System.Windows.Forms.Label labelAccessToken;
		private System.Windows.Forms.TextBox RemoteNotification_AccessToken;
		private System.Windows.Forms.Label labelTokenNote;
		private System.Windows.Forms.Label labelPriority;
		private System.Windows.Forms.ComboBox RemoteNotification_Priority;
		private System.Windows.Forms.CheckBox RemoteNotification_AllowUntrustedTls;
		private System.Windows.Forms.GroupBox RemoteNotification_GroupRequired;
		private System.Windows.Forms.CheckBox RemoteNotification_Expedition;
		private System.Windows.Forms.CheckBox RemoteNotification_Repair;
		private System.Windows.Forms.CheckBox RemoteNotification_Condition;
		private System.Windows.Forms.GroupBox RemoteNotification_GroupOthers;
		private System.Windows.Forms.CheckBox RemoteNotification_Construction;
		private System.Windows.Forms.CheckBox RemoteNotification_Damage;
		private System.Windows.Forms.CheckBox RemoteNotification_AnchorageRepair;
		private System.Windows.Forms.CheckBox RemoteNotification_BaseAirCorps;
		private System.Windows.Forms.CheckBox RemoteNotification_ConditionRepair;
		private System.Windows.Forms.Button RemoteNotification_Test;
		private System.Windows.Forms.Label RemoteNotification_Status;
		private System.Windows.Forms.Button buttonOK;
		private System.Windows.Forms.Button buttonCancel;
	}
}
