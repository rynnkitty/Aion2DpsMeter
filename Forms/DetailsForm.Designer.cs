namespace Aion2DpsMeter.Forms
{
    partial class DetailsForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lblStatTotalDmg = new System.Windows.Forms.Label();
            this.lblStatContrib = new System.Windows.Forms.Label();
            this.lblStatCrit = new System.Windows.Forms.Label();
            this.lblStatPerfect = new System.Windows.Forms.Label();
            this.lblStatDouble = new System.Windows.Forms.Label();
            this.lblStatBack = new System.Windows.Forms.Label();
            this.lblStatParry = new System.Windows.Forms.Label();
            this.lblStatBattleTime = new System.Windows.Forms.Label();
            this.dgvSkills = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCrit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerfect = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDouble = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBack = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDmg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkills)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Height = 28;
            this.lblTitle.Padding = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.lblTitle.Text = "상세내역";

            // pnlStats
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Height = 144;
            this.pnlStats.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);

            // lblStatTotalDmg
            this.lblStatTotalDmg.AutoSize = true;
            this.lblStatTotalDmg.Location = new System.Drawing.Point(6, 4);
            this.lblStatTotalDmg.ForeColor = System.Drawing.Color.White;
            this.lblStatTotalDmg.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatTotalDmg.Text = "누적 피해량: -";

            // lblStatContrib
            this.lblStatContrib.AutoSize = true;
            this.lblStatContrib.Location = new System.Drawing.Point(6, 21);
            this.lblStatContrib.ForeColor = System.Drawing.Color.White;
            this.lblStatContrib.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatContrib.Text = "피해량 기여도: -";

            // lblStatCrit
            this.lblStatCrit.AutoSize = true;
            this.lblStatCrit.Location = new System.Drawing.Point(6, 38);
            this.lblStatCrit.ForeColor = System.Drawing.Color.White;
            this.lblStatCrit.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatCrit.Text = "치명타 비율: -";

            // lblStatPerfect
            this.lblStatPerfect.AutoSize = true;
            this.lblStatPerfect.Location = new System.Drawing.Point(6, 55);
            this.lblStatPerfect.ForeColor = System.Drawing.Color.White;
            this.lblStatPerfect.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatPerfect.Text = "완벽 비율: -";

            // lblStatDouble
            this.lblStatDouble.AutoSize = true;
            this.lblStatDouble.Location = new System.Drawing.Point(6, 72);
            this.lblStatDouble.ForeColor = System.Drawing.Color.White;
            this.lblStatDouble.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatDouble.Text = "강타 비율: -";

            // lblStatBack
            this.lblStatBack.AutoSize = true;
            this.lblStatBack.Location = new System.Drawing.Point(6, 89);
            this.lblStatBack.ForeColor = System.Drawing.Color.White;
            this.lblStatBack.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatBack.Text = "백어택 비율: -";

            // lblStatParry
            this.lblStatParry.AutoSize = true;
            this.lblStatParry.Location = new System.Drawing.Point(6, 106);
            this.lblStatParry.ForeColor = System.Drawing.Color.White;
            this.lblStatParry.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatParry.Text = "보스 막기비율: -";

            // lblStatBattleTime
            this.lblStatBattleTime.AutoSize = true;
            this.lblStatBattleTime.Location = new System.Drawing.Point(6, 123);
            this.lblStatBattleTime.ForeColor = System.Drawing.Color.White;
            this.lblStatBattleTime.Font = new System.Drawing.Font("굴림", 8.5F);
            this.lblStatBattleTime.Text = "전투시간: -";

            // pnlStats.Controls
            this.pnlStats.Controls.Add(this.lblStatTotalDmg);
            this.pnlStats.Controls.Add(this.lblStatContrib);
            this.pnlStats.Controls.Add(this.lblStatCrit);
            this.pnlStats.Controls.Add(this.lblStatPerfect);
            this.pnlStats.Controls.Add(this.lblStatDouble);
            this.pnlStats.Controls.Add(this.lblStatBack);
            this.pnlStats.Controls.Add(this.lblStatParry);
            this.pnlStats.Controls.Add(this.lblStatBattleTime);

            // dgvSkills
            this.dgvSkills.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSkills.AllowUserToAddRows = false;
            this.dgvSkills.AllowUserToDeleteRows = false;
            this.dgvSkills.ReadOnly = true;
            this.dgvSkills.RowHeadersVisible = false;
            this.dgvSkills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkills.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkills.ColumnHeadersHeight = 22;
            this.dgvSkills.RowTemplate.Height = 20;

            // columns
            this.colName.HeaderText = "스킬명";    this.colName.FillWeight = 30f;
            this.colHits.HeaderText = "횟수";     this.colHits.FillWeight = 8f;
            this.colCrit.HeaderText = "치명타";    this.colCrit.FillWeight = 9f;
            this.colParry.HeaderText = "막기";    this.colParry.FillWeight = 8f;
            this.colPerfect.HeaderText = "완벽";  this.colPerfect.FillWeight = 8f;
            this.colDouble.HeaderText = "강타";   this.colDouble.FillWeight = 8f;
            this.colBack.HeaderText = "백어택";   this.colBack.FillWeight = 9f;
            this.colDmg.HeaderText = "피해량";    this.colDmg.FillWeight = 20f;

            this.dgvSkills.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colName, this.colHits, this.colCrit, this.colParry,
                this.colPerfect, this.colDouble, this.colBack, this.colDmg });

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 480);
            this.MinimumSize = new System.Drawing.Size(480, 360);
            this.Controls.Add(this.dgvSkills);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "DetailsForm";
            this.Text = "상세내역";
            this.TopMost = true;
            this.ShowInTaskbar = false;

            this.pnlStats.ResumeLayout(false);
            this.pnlStats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkills)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblStatTotalDmg;
        private System.Windows.Forms.Label lblStatContrib;
        private System.Windows.Forms.Label lblStatCrit;
        private System.Windows.Forms.Label lblStatPerfect;
        private System.Windows.Forms.Label lblStatDouble;
        private System.Windows.Forms.Label lblStatBack;
        private System.Windows.Forms.Label lblStatParry;
        private System.Windows.Forms.Label lblStatBattleTime;
        private System.Windows.Forms.DataGridView dgvSkills;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCrit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParry;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPerfect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDouble;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBack;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDmg;
    }
}
