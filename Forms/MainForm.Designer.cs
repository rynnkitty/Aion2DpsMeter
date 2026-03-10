namespace Aion2DpsMeter.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timerUpdate = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBossName = new System.Windows.Forms.Label();
            this.btnSnapshot = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnCollapse = new System.Windows.Forms.Button();
            this.pnlBattleTime = new System.Windows.Forms.Panel();
            this.picStatusDot = new System.Windows.Forms.PictureBox();
            this.lblBattleTime = new System.Windows.Forms.Label();
            this.pnlMeter = new System.Windows.Forms.Panel();
            this.pnlSettings = new System.Windows.Forms.Panel();
            this.lblHotkeyInfo = new System.Windows.Forms.Label();
            this.btnCaptureHotkey = new System.Windows.Forms.Button();
            this.txtHotkey = new System.Windows.Forms.TextBox();
            this.btnSaveHotkey = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlBattleTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStatusDot)).BeginInit();
            this.pnlSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerUpdate
            // 
            this.timerUpdate.Interval = 500;
            this.timerUpdate.Tick += new System.EventHandler(this.timerUpdate_Tick);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(16)))), ((int)(((byte)(32)))));
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblBossName);
            this.pnlHeader.Controls.Add(this.btnSnapshot);
            this.pnlHeader.Controls.Add(this.btnSettings);
            this.pnlHeader.Controls.Add(this.btnReset);
            this.pnlHeader.Controls.Add(this.btnCollapse);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(423, 36);
            this.pnlHeader.TabIndex = 3;
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseDown);
            this.pnlHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseMove);
            this.pnlHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseUp);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(60)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("굴림", 8F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(390, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 24);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(4, 4);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(28, 28);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblBossName
            // 
            this.lblBossName.BackColor = System.Drawing.Color.Transparent;
            this.lblBossName.Font = new System.Drawing.Font("굴림", 9F);
            this.lblBossName.ForeColor = System.Drawing.Color.White;
            this.lblBossName.Location = new System.Drawing.Point(36, 9);
            this.lblBossName.Name = "lblBossName";
            this.lblBossName.Size = new System.Drawing.Size(160, 18);
            this.lblBossName.TabIndex = 1;
            this.lblBossName.Text = "대기중...";
            // 
            // btnSnapshot
            // 
            this.btnSnapshot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(60)))));
            this.btnSnapshot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSnapshot.Font = new System.Drawing.Font("굴림", 8F);
            this.btnSnapshot.ForeColor = System.Drawing.Color.White;
            this.btnSnapshot.Location = new System.Drawing.Point(260, 6);
            this.btnSnapshot.Name = "btnSnapshot";
            this.btnSnapshot.Size = new System.Drawing.Size(28, 24);
            this.btnSnapshot.TabIndex = 2;
            this.btnSnapshot.Text = "📷";
            this.btnSnapshot.UseVisualStyleBackColor = false;
            this.btnSnapshot.Click += new System.EventHandler(this.btnSnapshot_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(60)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("굴림", 8F);
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(290, 6);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(28, 24);
            this.btnSettings.TabIndex = 3;
            this.btnSettings.Text = "⚙";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(60)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("굴림", 8F);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(320, 6);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(28, 24);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "R";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnCollapse
            // 
            this.btnCollapse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(60)))));
            this.btnCollapse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCollapse.Font = new System.Drawing.Font("굴림", 8F);
            this.btnCollapse.ForeColor = System.Drawing.Color.White;
            this.btnCollapse.Location = new System.Drawing.Point(350, 6);
            this.btnCollapse.Name = "btnCollapse";
            this.btnCollapse.Size = new System.Drawing.Size(28, 24);
            this.btnCollapse.TabIndex = 5;
            this.btnCollapse.Text = "▲";
            this.btnCollapse.UseVisualStyleBackColor = false;
            this.btnCollapse.Click += new System.EventHandler(this.btnCollapse_Click);
            // 
            // pnlBattleTime
            // 
            this.pnlBattleTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(19)))), ((int)(((byte)(36)))));
            this.pnlBattleTime.Controls.Add(this.picStatusDot);
            this.pnlBattleTime.Controls.Add(this.lblBattleTime);
            this.pnlBattleTime.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBattleTime.Location = new System.Drawing.Point(0, 36);
            this.pnlBattleTime.Name = "pnlBattleTime";
            this.pnlBattleTime.Size = new System.Drawing.Size(423, 22);
            this.pnlBattleTime.TabIndex = 2;
            // 
            // picStatusDot
            // 
            this.picStatusDot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(72)))), ((int)(((byte)(72)))));
            this.picStatusDot.Location = new System.Drawing.Point(6, 6);
            this.picStatusDot.Name = "picStatusDot";
            this.picStatusDot.Size = new System.Drawing.Size(10, 10);
            this.picStatusDot.TabIndex = 0;
            this.picStatusDot.TabStop = false;
            // 
            // lblBattleTime
            // 
            this.lblBattleTime.BackColor = System.Drawing.Color.Transparent;
            this.lblBattleTime.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lblBattleTime.ForeColor = System.Drawing.Color.White;
            this.lblBattleTime.Location = new System.Drawing.Point(20, 3);
            this.lblBattleTime.Name = "lblBattleTime";
            this.lblBattleTime.Size = new System.Drawing.Size(60, 16);
            this.lblBattleTime.TabIndex = 1;
            this.lblBattleTime.Text = "00:00";
            // 
            // pnlMeter
            // 
            this.pnlMeter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.pnlMeter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMeter.Location = new System.Drawing.Point(0, 58);
            this.pnlMeter.Name = "pnlMeter";
            this.pnlMeter.Size = new System.Drawing.Size(423, 0);
            this.pnlMeter.TabIndex = 0;
            // 
            // pnlSettings
            // 
            this.pnlSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(16)))), ((int)(((byte)(32)))));
            this.pnlSettings.Controls.Add(this.lblHotkeyInfo);
            this.pnlSettings.Controls.Add(this.btnCaptureHotkey);
            this.pnlSettings.Controls.Add(this.txtHotkey);
            this.pnlSettings.Controls.Add(this.btnSaveHotkey);
            this.pnlSettings.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSettings.Location = new System.Drawing.Point(0, -18);
            this.pnlSettings.Name = "pnlSettings";
            this.pnlSettings.Size = new System.Drawing.Size(423, 60);
            this.pnlSettings.TabIndex = 1;
            this.pnlSettings.Visible = false;
            // 
            // lblHotkeyInfo
            // 
            this.lblHotkeyInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblHotkeyInfo.Font = new System.Drawing.Font("굴림", 8F);
            this.lblHotkeyInfo.ForeColor = System.Drawing.Color.White;
            this.lblHotkeyInfo.Location = new System.Drawing.Point(6, 6);
            this.lblHotkeyInfo.Name = "lblHotkeyInfo";
            this.lblHotkeyInfo.Size = new System.Drawing.Size(150, 16);
            this.lblHotkeyInfo.TabIndex = 0;
            this.lblHotkeyInfo.Text = "단축키: Ctrl+R";
            // 
            // btnCaptureHotkey
            // 
            this.btnCaptureHotkey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.btnCaptureHotkey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCaptureHotkey.Font = new System.Drawing.Font("굴림", 8F);
            this.btnCaptureHotkey.ForeColor = System.Drawing.Color.White;
            this.btnCaptureHotkey.Location = new System.Drawing.Point(6, 30);
            this.btnCaptureHotkey.Name = "btnCaptureHotkey";
            this.btnCaptureHotkey.Size = new System.Drawing.Size(60, 22);
            this.btnCaptureHotkey.TabIndex = 1;
            this.btnCaptureHotkey.Text = "키 변경";
            this.btnCaptureHotkey.UseVisualStyleBackColor = false;
            this.btnCaptureHotkey.Click += new System.EventHandler(this.btnCaptureHotkey_Click);
            // 
            // txtHotkey
            // 
            this.txtHotkey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(60)))));
            this.txtHotkey.Font = new System.Drawing.Font("굴림", 8F);
            this.txtHotkey.ForeColor = System.Drawing.Color.White;
            this.txtHotkey.Location = new System.Drawing.Point(72, 30);
            this.txtHotkey.Name = "txtHotkey";
            this.txtHotkey.Size = new System.Drawing.Size(100, 20);
            this.txtHotkey.TabIndex = 2;
            this.txtHotkey.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtHotkey_KeyDown);
            // 
            // btnSaveHotkey
            // 
            this.btnSaveHotkey.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(40)))), ((int)(((byte)(70)))));
            this.btnSaveHotkey.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveHotkey.Font = new System.Drawing.Font("굴림", 8F);
            this.btnSaveHotkey.ForeColor = System.Drawing.Color.White;
            this.btnSaveHotkey.Location = new System.Drawing.Point(178, 30);
            this.btnSaveHotkey.Name = "btnSaveHotkey";
            this.btnSaveHotkey.Size = new System.Drawing.Size(50, 22);
            this.btnSaveHotkey.TabIndex = 3;
            this.btnSaveHotkey.Text = "저장";
            this.btnSaveHotkey.UseVisualStyleBackColor = false;
            this.btnSaveHotkey.Click += new System.EventHandler(this.btnSaveHotkey_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(423, 42);
            this.Controls.Add(this.pnlMeter);
            this.Controls.Add(this.pnlSettings);
            this.Controls.Add(this.pnlBattleTime);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(300, 36);
            this.Name = "MainForm";
            this.Opacity = 0.85D;
            this.Text = "Aion2DpsMeter";
            this.TopMost = true;
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBattleTime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picStatusDot)).EndInit();
            this.pnlSettings.ResumeLayout(false);
            this.pnlSettings.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timerUpdate;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBossName;
        private System.Windows.Forms.Button btnSnapshot;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnCollapse;
        private System.Windows.Forms.Panel pnlBattleTime;
        private System.Windows.Forms.PictureBox picStatusDot;
        private System.Windows.Forms.Label lblBattleTime;
        private System.Windows.Forms.Panel pnlMeter;
        private System.Windows.Forms.Panel pnlSettings;
        private System.Windows.Forms.Label lblHotkeyInfo;
        private System.Windows.Forms.Button btnCaptureHotkey;
        private System.Windows.Forms.TextBox txtHotkey;
        private System.Windows.Forms.Button btnSaveHotkey;
        private System.Windows.Forms.Button btnClose;
    }
}
