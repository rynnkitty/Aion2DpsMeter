namespace Aion2DpsMeter.Forms
{
    partial class HistoryForm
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
            this.pnlHeader  = new System.Windows.Forms.Panel();
            this.lblTitle   = new System.Windows.Forms.Label();
            this.lblCount   = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose   = new System.Windows.Forms.Button();
            this.lvHistory  = new System.Windows.Forms.ListView();
            this.colMob     = new System.Windows.Forms.ColumnHeader();
            this.colDate    = new System.Windows.Forms.ColumnHeader();
            this.colTime    = new System.Windows.Forms.ColumnHeader();
            this.colDmg     = new System.Windows.Forms.ColumnHeader();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblCount);
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Dock     = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height   = 36;
            this.pnlHeader.Name     = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseDown);
            this.pnlHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseMove);
            this.pnlHeader.MouseUp   += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseUp);

            // lblTitle
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Font      = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location  = new System.Drawing.Point(8, 8);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Text      = "전투 기록";

            // lblCount
            this.lblCount.AutoSize  = true;
            this.lblCount.Font      = new System.Drawing.Font("맑은 고딕", 8F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblCount.Location  = new System.Drawing.Point(90, 11);
            this.lblCount.Name      = "lblCount";
            this.lblCount.Text      = "전투 기록: 0건";

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(30, 50, 80);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location  = new System.Drawing.Point(290, 4);
            this.btnRefresh.Name      = "btnRefresh";
            this.btnRefresh.Size      = new System.Drawing.Size(52, 26);
            this.btnRefresh.TabIndex  = 1;
            this.btnRefresh.Text      = "새로고침";
            this.btnRefresh.Click    += new System.EventHandler(this.btnRefresh_Click);

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(30, 50, 80);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location  = new System.Drawing.Point(348, 4);
            this.btnClose.Name      = "btnClose";
            this.btnClose.Size      = new System.Drawing.Size(36, 26);
            this.btnClose.TabIndex  = 2;
            this.btnClose.Text      = "✕";
            this.btnClose.Click    += new System.EventHandler(this.btnClose_Click);

            // lvHistory
            this.lvHistory.BackColor       = System.Drawing.Color.FromArgb(18, 30, 52);
            this.lvHistory.BorderStyle     = System.Windows.Forms.BorderStyle.None;
            this.lvHistory.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colMob, this.colDate, this.colTime, this.colDmg });
            this.lvHistory.Dock            = System.Windows.Forms.DockStyle.Fill;
            this.lvHistory.Font            = new System.Drawing.Font("맑은 고딕", 9F);
            this.lvHistory.ForeColor       = System.Drawing.Color.White;
            this.lvHistory.FullRowSelect   = true;
            this.lvHistory.GridLines       = false;
            this.lvHistory.HeaderStyle     = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvHistory.MultiSelect     = false;
            this.lvHistory.Name            = "lvHistory";
            this.lvHistory.TabIndex        = 3;
            this.lvHistory.UseCompatibleStateImageBehavior = false;
            this.lvHistory.View            = System.Windows.Forms.View.Details;
            this.lvHistory.DoubleClick    += new System.EventHandler(this.lvHistory_DoubleClick);

            // colMob
            this.colMob.Text  = "몹 이름";
            this.colMob.Width = 130;

            // colDate
            this.colDate.Text  = "시작 시각";
            this.colDate.Width = 110;

            // colTime
            this.colTime.Text  = "전투 시간";
            this.colTime.Width = 70;

            // colDmg
            this.colDmg.Text  = "총 데미지";
            this.colDmg.Width = 70;

            // HistoryForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(400, 460);
            this.Controls.Add(this.lvHistory);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize         = new System.Drawing.Size(400, 300);
            this.Name                = "HistoryForm";
            this.Text                = "전투 기록";
            this.TopMost             = true;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel       pnlHeader;
        private System.Windows.Forms.Label       lblTitle;
        private System.Windows.Forms.Label       lblCount;
        private System.Windows.Forms.Button      btnRefresh;
        private System.Windows.Forms.Button      btnClose;
        private System.Windows.Forms.ListView    lvHistory;
        private System.Windows.Forms.ColumnHeader colMob;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.ColumnHeader colDmg;
    }
}
