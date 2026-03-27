using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Aion2DpsMeter.Models;
using Aion2DpsMeter.Services;

namespace Aion2DpsMeter.Forms
{
    public partial class DetailsForm : Form
    {
        private static readonly Color BackCol  = Color.FromArgb(18, 30, 52);
        private static readonly Color ForeCol  = Color.White;
        private static readonly Color BarCol   = Color.FromArgb(255, 200, 55);
        private static readonly Color GridBack = Color.FromArgb(14, 26, 44);

        private int _uid;
        private string _nickname;

        public DetailsForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            BackColor = BackCol;
            ForeColor = ForeCol;

            lblTitle.ForeColor = ForeCol;
            lblTitle.BackColor = BackCol;

            // Stats 라벨 테마
            foreach (Control c in pnlStats.Controls)
                c.ForeColor = ForeCol;

            // DGV 테마
            dgvSkills.BackgroundColor       = GridBack;
            dgvSkills.GridColor             = Color.FromArgb(40, 60, 90);
            dgvSkills.DefaultCellStyle.BackColor    = GridBack;
            dgvSkills.DefaultCellStyle.ForeColor    = ForeCol;
            dgvSkills.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 18, 34);
            dgvSkills.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(200, 200, 200);
            dgvSkills.EnableHeadersVisualStyles = false;
            dgvSkills.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(20, 36, 60);
        }

        public void ShowDetails(int uid, string nickname, PersonalData data, long battleTimeMs)
        {
            _uid = uid;
            _nickname = nickname;
            lblTitle.Text = $"{nickname} 상세내역";

            // 통계 업데이트
            long totalDmg  = (long)data.Amount;
            int totalTimes = 0, critTimes = 0, backTimes = 0, perfectTimes = 0, doubleTimes = 0, parryTimes = 0;
            foreach (var sk in data.AnalyzedData.Values)
            {
                totalTimes  += sk.Times;
                critTimes   += sk.CritTimes;
                backTimes   += sk.BackTimes;
                perfectTimes+= sk.PerfectTimes;
                doubleTimes += sk.DoubleTimes;
                parryTimes  += sk.ParryTimes;
            }

            string Pct(int num, int den) => den > 0 ? $"{(double)num / den * 100:F1}%" : "-";
            string TimeStr(long ms) { int s = (int)(ms / 1000); return $"{s / 60:D2}:{s % 60:D2}"; }

            lblStatTotalDmg.Text        = $"누적 피해량: {totalDmg:N0}";
            lblStatContrib.Text         = $"피해량 기여도: {data.DamageContribution:F1}%";
            lblStatCrit.Text            = $"치명타 비율: {Pct(critTimes, totalTimes)}";
            lblStatPerfect.Text         = $"완벽 비율: {Pct(perfectTimes, totalTimes)}";
            lblStatDouble.Text          = $"강타 비율: {Pct(doubleTimes, totalTimes)}";
            lblStatBack.Text            = $"백어택 비율: {Pct(backTimes, totalTimes)}";
            lblStatParry.Text           = $"보스 막기비율: {Pct(parryTimes, totalTimes)}";
            lblStatBattleTime.Text      = $"전투시간: {TimeStr(battleTimeMs)}";

            // 스킬 목록
            var sorted = data.AnalyzedData.Values
                .OrderByDescending(s => s.DamageAmount + s.DotDamageAmount)
                .ToList();

            dgvSkills.Rows.Clear();
            foreach (var sk in sorted)
            {
                string resolvedName = DpsCalculator.GetSkillName(sk.SkillCode);
                string name = !string.IsNullOrEmpty(resolvedName) ? resolvedName
                            : !string.IsNullOrEmpty(sk.SkillName) ? sk.SkillName
                            : string.Format("[{0}]", sk.SkillCode);
                long dmg    = sk.DamageAmount + sk.DotDamageAmount;
                string Pc(int n, int d) => d > 0 ? $"{(double)n / d * 100:F0}%" : "-";
                string pctDmg = totalDmg > 0 ? $"{(double)dmg / totalDmg * 100:F1}%" : "-";
                dgvSkills.Rows.Add(
                    name, sk.Times,
                    Pc(sk.CritTimes,    sk.Times),
                    Pc(sk.ParryTimes,   sk.Times),
                    Pc(sk.PerfectTimes, sk.Times),
                    Pc(sk.DoubleTimes,  sk.Times),
                    Pc(sk.BackTimes,    sk.Times),
                    $"{dmg:N0} ({pctDmg})"
                );
            }
        }
    }
}
