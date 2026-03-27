using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Aion2DpsMeter.Models;
using Aion2DpsMeter.Services;

namespace Aion2DpsMeter.Forms
{
    public partial class HistoryForm : Form
    {
        private static readonly Color BackCol    = Color.FromArgb(12, 22, 40);
        private static readonly Color HeaderBack = Color.FromArgb(8, 16, 32);
        private static readonly Color ForeCol    = Color.White;
        private static readonly Color BossColor  = Color.FromArgb(220, 60, 60);

        private readonly DataStorage _storage;
        private List<BattleLogEntry> _entries = new List<BattleLogEntry>();

        public event Action<BattleLogEntry> EntrySelected;

        public HistoryForm(DataStorage storage)
        {
            _storage = storage;
            InitializeComponent();
            SetupColors();
        }

        private void SetupColors()
        {
            BackColor         = BackCol;
            ForeColor         = ForeCol;
            pnlHeader.BackColor = HeaderBack;
        }

        // ── 공개 메서드 ────────────────────────────────────────────────────────

        public void RefreshHistory()
        {
            _entries = _storage.GetBattleLog();
            lvHistory.Items.Clear();

            foreach (var entry in _entries)
            {
                var item = new ListViewItem(entry.MobName);
                item.ForeColor = entry.IsBoss ? BossColor : ForeCol;

                string dateStr = "";
                if (entry.BattleStart > 0)
                {
                    var dt = DateTimeOffset.FromUnixTimeMilliseconds(entry.BattleStart).LocalDateTime;
                    dateStr = dt.ToString("MM/dd HH:mm:ss");
                }

                long sec = entry.BattleTime / 1000;
                string timeStr = $"{sec / 60:D2}:{sec % 60:D2}";

                string dmgStr = FormatAmount(entry.TotalDamage);

                item.SubItems.Add(dateStr);
                item.SubItems.Add(timeStr);
                item.SubItems.Add(dmgStr);
                item.Tag = entry;

                lvHistory.Items.Add(item);
            }

            lblCount.Text = $"전투 기록: {_entries.Count}건";
        }

        // ── 이벤트 ────────────────────────────────────────────────────────────

        private void lvHistory_DoubleClick(object sender, EventArgs e)
        {
            if (lvHistory.SelectedItems.Count == 0) return;
            var entry = lvHistory.SelectedItems[0].Tag as BattleLogEntry;
            if (entry == null) return;
            EntrySelected?.Invoke(entry);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshHistory();
        }

        // ── 헬퍼 ─────────────────────────────────────────────────────────────

        private static string FormatAmount(double amount)
        {
            if (amount >= 1_000_000)
                return $"{amount / 1_000_000:F1}M";
            if (amount >= 1_000)
                return $"{amount / 1_000:F1}k";
            return ((long)amount).ToString();
        }

        // ── 드래그 ────────────────────────────────────────────────────────────

        private bool _dragging;
        private Point _dragStart;

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { _dragging = true; _dragStart = e.Location; }
        }

        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging) { Left += e.X - _dragStart.X; Top += e.Y - _dragStart.Y; }
        }

        private void pnlHeader_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
    }
}
