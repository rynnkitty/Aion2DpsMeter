using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Aion2DpsMeter.Controls;
using Aion2DpsMeter.Models;
using Aion2DpsMeter.Services;
using Aion2DpsMeter.Utils;

namespace Aion2DpsMeter.Forms
{
    public partial class MainForm : Form
    {
        // ── 색상 상수 ────────────────────────────────────────────────────────────
        private static readonly Color BackCol        = Color.FromArgb(12, 22, 40);
        private static readonly Color HeaderBack     = Color.FromArgb(8, 16, 32);
        private static readonly Color FightingColor  = Color.FromArgb(41, 255, 111);
        private static readonly Color GraceColor     = Color.FromArgb(255, 165, 55);
        private static readonly Color EndedColor     = Color.FromArgb(72, 72, 72);
        private static readonly Color ForeCol        = Color.White;

        private const int MaxRows        = 6;
        private const int RowHeight      = 36;
        private const int HeaderHeight   = 36;
        private const int BattleTimeH    = 22;
        private const int SettingsPanelH = 140;
        private const int CollapsedH     = HeaderHeight + BattleTimeH;

        // ── 서비스 ───────────────────────────────────────────────────────────────
        private readonly DataStorage          _storage;
        private readonly StreamProcessor      _processor;
        private readonly StreamAssembler      _assembler;
        private readonly DpsCalculator        _calculator;
        private readonly PacketCaptureService _capturer;
        private readonly PropertyHandler      _props;
        private readonly HotkeyManager        _hotkey;
        private readonly AppConfig            _config;

        // ── UI 상태 ──────────────────────────────────────────────────────────────
        private readonly MeterRowControl[] _rows = new MeterRowControl[MaxRows];
        private readonly Dictionary<string, Image> _jobIcons = new Dictionary<string, Image>();
        private bool _collapsed;
        private bool _settingsVisible;
        private DetailsForm _detailsForm;
        private HistoryForm _historyForm;
        private DpsData _lastDpsData;

        // 표시 설정
        private DisplayMode    _displayMode = DisplayMode.DpsPercent;
        private NameDisplayMode _nameDisplay = NameDisplayMode.All;

        // 배틀타임 상태 추적
        private long _lastBattleTimeMs = -1;
        private long _lastChangedAt;
        private const long GraceArmMs = 1000;
        private const long GraceMs    = 30000;

        // 드래그
        private bool _dragging;
        private Point _dragStart;

        // 스냅샷 폴더
        private readonly string _snapshotFolder;

        public MainForm()
        {
            _props      = new PropertyHandler();
            _config     = AppConfig.LoadFromProperties(_props);
            _storage    = new DataStorage();
            _processor  = new StreamProcessor(_storage);
            _assembler  = new StreamAssembler(_processor);
            _calculator = new DpsCalculator(_storage);
            _capturer   = new PacketCaptureService(_config, _assembler);
            _hotkey     = new HotkeyManager(1);
            _snapshotFolder = Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? ".", "snapshots");

            InitializeComponent();
            LoadJobIcons();
            CreateMeterRows();
            SetupHotkey();
            SetupCaptureService();
            LoadDisplaySettings();

            var ver = Assembly.GetExecutingAssembly().GetName().Version;
            Text = $"Aion2DpsMeter v{ver.Major}.{ver.Minor}.{ver.Build}";
        }

        // ── 초기화 ───────────────────────────────────────────────────────────────

        private void LoadJobIcons()
        {
            string[] jobs = { "검성", "수호성", "살성", "궁성", "마도성", "치유성", "정령성", "호법성" };
            foreach (string job in jobs)
            {
                string resName = $"Aion2DpsMeter.Resources.{job}.png";
                using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resName))
                {
                    if (stream != null)
                        _jobIcons[job] = Image.FromStream(stream);
                }
            }
        }

        private void CreateMeterRows()
        {
            for (int i = 0; i < MaxRows; i++)
            {
                var row = new MeterRowControl
                {
                    RowId  = i,
                    Dock   = DockStyle.Top,
                    Height = RowHeight,
                };
                row.RowClicked += new Action<int>(OnRowClicked);
                _rows[i] = row;
                pnlMeter.Controls.Add(row);
            }
            for (int i = MaxRows - 1; i >= 0; i--)
                pnlMeter.Controls.SetChildIndex(_rows[i], MaxRows - 1 - i);
        }

        private void SetupHotkey()
        {
            string raw = _props.GetProperty("hotkey");
            int mod = HotkeyManager.MOD_CONTROL, vk = 0x52;
            if (!string.IsNullOrEmpty(raw))
                HotkeyManager.TryParseSettingString(raw, out mod, out vk);
            _hotkey.HotkeyPressed += ResetData;
            UpdateHotkeyLabel(mod, vk);
        }

        private void SetupCaptureService()
        {
            _capturer.OnError += (msg) =>
            {
                Invoke(new Action(() =>
                    MessageBox.Show(msg, "캡처 오류", MessageBoxButtons.OK, MessageBoxIcon.Error)));
            };
            _capturer.Start();
        }

        private void LoadDisplaySettings()
        {
            string dm = _props.GetProperty("displayMode");
            if (dm == "1") { _displayMode = DisplayMode.AmountDpsPercent; rbAmountDps.Checked    = true; }
            else if (dm == "2") { _displayMode = DisplayMode.AmountPercent; rbAmountPercent.Checked = true; }
            else { _displayMode = DisplayMode.DpsPercent; rbDpsPercent.Checked = true; }

            string nd = _props.GetProperty("nameDisplay");
            if (nd == "1") { _nameDisplay = NameDisplayMode.MeOnly; rbNameMeOnly.Checked = true; }
            else if (nd == "2") { _nameDisplay = NameDisplayMode.Hidden; rbNameHidden.Checked = true; }
            else { _nameDisplay = NameDisplayMode.All; rbNameAll.Checked = true; }
        }

        // ── 폼 이벤트 ────────────────────────────────────────────────────────────

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _hotkey.Register(Handle, HotkeyManager.MOD_CONTROL, 0x52);
            timerUpdate.Start();
            timerDummy.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timerUpdate.Stop();
            timerDummy.Stop();
            _hotkey.Unregister();
            _capturer.Stop();
            _detailsForm?.Close();
            _historyForm?.Close();
            base.OnFormClosed(e);
        }

        protected override void WndProc(ref Message m)
        {
            _hotkey.ProcessMessage(m);
            base.WndProc(ref m);
        }

        // ── 타이머 업데이트 (500ms) ───────────────────────────────────────────────

        private void timerUpdate_Tick(object sender, EventArgs e)
        {
            try
            {
                var data = _calculator.GetDps();
                _lastDpsData = data;

                UpdateBattleTime(data.BattleTime);
                UpdateMeterRows(data);
                UpdateBossLabel(data.TargetName);

                if (_detailsForm != null && !_detailsForm.IsDisposed && _detailsForm.Visible)
                    RefreshDetailsForm(data);
            }
            catch { }
        }

        private void timerDummy_Tick(object sender, EventArgs e)
        {
            try { _storage.CheckDummyTimeout(); }
            catch { }
        }

        private void UpdateBattleTime(long battleTimeMs)
        {
            long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            if (battleTimeMs != _lastBattleTimeMs)
            {
                _lastBattleTimeMs = battleTimeMs;
                _lastChangedAt    = now;
            }

            long frozenMs = Math.Max(0, now - _lastChangedAt);
            Color dotColor;
            if (_lastBattleTimeMs < 0)
                dotColor = EndedColor;
            else if (frozenMs >= GraceMs)
                dotColor = EndedColor;
            else if (frozenMs >= GraceArmMs)
                dotColor = GraceColor;
            else
                dotColor = FightingColor;

            picStatusDot.BackColor = dotColor;

            if (battleTimeMs > 0)
            {
                int sec = (int)(battleTimeMs / 1000);
                lblBattleTime.Text = $"{sec / 60:D2}:{sec % 60:D2}";
            }
            else
            {
                lblBattleTime.Text = "00:00";
            }
        }

        private void UpdateMeterRows(DpsData data)
        {
            var sorted = new List<KeyValuePair<int, PersonalData>>(data.Map);
            sorted.Sort((a, b) => b.Value.Dps.CompareTo(a.Value.Dps));

            double topDps = sorted.Count > 0 ? sorted[0].Value.Dps : 1;
            if (topDps <= 0) topDps = 1;

            for (int i = 0; i < MaxRows; i++)
            {
                _rows[i].DisplayMode = _displayMode;
                _rows[i].NameDisplay = _nameDisplay;

                if (i < sorted.Count)
                {
                    var p = sorted[i].Value;
                    Image icon = _jobIcons.TryGetValue(p.Job, out Image img) ? img : null;
                    _rows[i].UpdateData(
                        p.Nickname, p.Job, p.Dps, p.DamageContribution,
                        p.Dps / topDps, icon, p.IsExecutor,
                        p.Amount, p.Server);
                }
                else
                {
                    _rows[i].ClearData();
                }
            }

            if (!_collapsed)
            {
                int rows = Math.Min(sorted.Count, MaxRows);
                int newH = HeaderHeight + BattleTimeH + rows * RowHeight
                         + (_settingsVisible ? SettingsPanelH : 0);
                if (Height != newH)
                    Height = Math.Max(newH, CollapsedH);
            }
        }

        private void UpdateBossLabel(string bossName)
        {
            lblBossName.Text = string.IsNullOrEmpty(bossName) ? "대기중..." : bossName;
        }

        private void RefreshDetailsForm(DpsData data)
        {
            // 현재 DetailsForm이 열려있으면 UID 기준으로 재갱신 (차기 구현)
        }

        // ── 리셋 ─────────────────────────────────────────────────────────────────

        private void ResetData()
        {
            _calculator.ResetDataStorage();
            _lastBattleTimeMs = -1;
            _lastChangedAt    = 0;

            if (InvokeRequired)
                Invoke(new Action(ClearUI));
            else
                ClearUI();
        }

        private void ClearUI()
        {
            foreach (var row in _rows) row.ClearData();
            lblBossName.Text       = "대기중...";
            lblBattleTime.Text     = "00:00";
            picStatusDot.BackColor = EndedColor;
        }

        // ── 버튼 이벤트 ──────────────────────────────────────────────────────────

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetData();
        }

        private void btnHardReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("배틀로그를 포함한 모든 데이터를 초기화합니다.\n계속하시겠습니까?",
                "전체 초기화", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            _calculator.HardReset();
            _lastBattleTimeMs = -1;
            _lastChangedAt    = 0;
            ClearUI();
            _historyForm?.RefreshHistory();
        }

        private void btnCollapse_Click(object sender, EventArgs e)
        {
            _collapsed = !_collapsed;
            pnlMeter.Visible      = !_collapsed;
            pnlBattleTime.Visible = !_collapsed;
            pnlSettings.Visible   = !_collapsed && _settingsVisible;

            if (_collapsed)
            {
                Height = CollapsedH;
                btnCollapse.Text = "▼";
            }
            else
            {
                btnCollapse.Text = "▲";
                int rows = _lastDpsData != null ? Math.Min(_lastDpsData.Map.Count, MaxRows) : 0;
                Height = HeaderHeight + BattleTimeH + rows * RowHeight
                       + (_settingsVisible ? SettingsPanelH : 0);
                Height = Math.Max(Height, CollapsedH + RowHeight);
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (_collapsed) return;
            _settingsVisible = !_settingsVisible;
            pnlSettings.Visible = _settingsVisible;
            if (_settingsVisible)
                Height += SettingsPanelH;
            else
                Height -= SettingsPanelH;
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (_historyForm == null || _historyForm.IsDisposed)
            {
                _historyForm = new HistoryForm(_storage);
                _historyForm.Owner = this;
                _historyForm.EntrySelected += OnHistoryEntrySelected;
            }
            _historyForm.RefreshHistory();
            if (!_historyForm.Visible)
            {
                _historyForm.Left = Right + 4;
                _historyForm.Top  = Top;
                _historyForm.Show(this);
            }
            else
            {
                _historyForm.BringToFront();
            }
        }

        private void OnHistoryEntrySelected(BattleLogEntry entry)
        {
            if (_detailsForm == null || _detailsForm.IsDisposed)
            {
                _detailsForm = new DetailsForm();
                _detailsForm.Owner = this;
            }

            // 첫 번째 플레이어(기여도 높은 순)를 기본 선택
            if (entry.PlayerData.Count == 0) return;
            int bestUid = 0;
            double bestAmt = -1;
            foreach (var kv in entry.PlayerData)
                if (kv.Value.Amount > bestAmt) { bestAmt = kv.Value.Amount; bestUid = kv.Key; }

            if (entry.PlayerData.TryGetValue(bestUid, out var pd))
            {
                _detailsForm.ShowDetails(bestUid, pd.Nickname, pd, entry.BattleTime);
                if (!_detailsForm.Visible)
                {
                    _detailsForm.Left = Right + 4;
                    _detailsForm.Top  = Top;
                    _detailsForm.Show(this);
                }
            }
        }

        private void btnSnapshot_Click(object sender, EventArgs e)
        {
            if (_lastDpsData == null || _lastDpsData.Map.Count == 0)
            {
                MessageBox.Show("저장할 데이터가 없습니다.", "스냅샷", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                SnapshotService.SaveSnapshot(_lastDpsData, _snapshotFolder);
                MessageBox.Show($"스냅샷 저장 완료:\n{_snapshotFolder}", "스냅샷", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"저장 실패:\n{ex.Message}", "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveHotkey_Click(object sender, EventArgs e)
        {
            string hotkeyStr = txtHotkey.Text.Trim();
            if (HotkeyManager.TryParseSettingString($"modifiers=2,vkCode={VkFromText(hotkeyStr)}", out int mod, out int vk))
            {
                _hotkey.Unregister();
                _hotkey.Register(Handle, mod, vk);
                _props.SetProperty("hotkey", _hotkey.ToSettingString());
                UpdateHotkeyLabel(mod, vk);
                MessageBox.Show("단축키가 저장되었습니다.", "설정", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ── 표시 모드 RadioButton ──────────────────────────────────────────────

        private void rbDisplayMode_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDpsPercent.Checked)       _displayMode = DisplayMode.DpsPercent;
            else if (rbAmountDps.Checked)   _displayMode = DisplayMode.AmountDpsPercent;
            else if (rbAmountPercent.Checked) _displayMode = DisplayMode.AmountPercent;
            _props.SetProperty("displayMode", ((int)_displayMode).ToString());
            ApplyDisplaySettings();
        }

        private void rbNameDisplay_CheckedChanged(object sender, EventArgs e)
        {
            if (rbNameAll.Checked)         _nameDisplay = NameDisplayMode.All;
            else if (rbNameMeOnly.Checked) _nameDisplay = NameDisplayMode.MeOnly;
            else if (rbNameHidden.Checked) _nameDisplay = NameDisplayMode.Hidden;
            _props.SetProperty("nameDisplay", ((int)_nameDisplay).ToString());
            ApplyDisplaySettings();
        }

        private void ApplyDisplaySettings()
        {
            foreach (var row in _rows)
            {
                if (row == null) continue;
                row.DisplayMode = _displayMode;
                row.NameDisplay = _nameDisplay;
                row.Invalidate();
            }
        }

        // ── 행 클릭 ──────────────────────────────────────────────────────────────

        private void OnRowClicked(int rowIndex)
        {
            if (_lastDpsData == null) return;

            var sorted = new List<KeyValuePair<int, PersonalData>>(_lastDpsData.Map);
            sorted.Sort((a, b) => b.Value.Dps.CompareTo(a.Value.Dps));
            if (rowIndex >= sorted.Count) return;

            var kv = sorted[rowIndex];
            if (_detailsForm == null || _detailsForm.IsDisposed)
            {
                _detailsForm = new DetailsForm();
                _detailsForm.Owner = this;
            }
            _detailsForm.ShowDetails(kv.Key, kv.Value.Nickname, kv.Value, _lastDpsData.BattleTime);
            if (!_detailsForm.Visible)
            {
                _detailsForm.Left = Right + 4;
                _detailsForm.Top  = Top;
                _detailsForm.Show(this);
            }
        }

        // ── 드래그 이동 ──────────────────────────────────────────────────────────

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging  = true;
                _dragStart = e.Location;
            }
        }

        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                Left += e.X - _dragStart.X;
                Top  += e.Y - _dragStart.Y;
            }
        }

        private void pnlHeader_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }

        // ── 헬퍼 ─────────────────────────────────────────────────────────────────

        private void UpdateHotkeyLabel(int mod, int vk)
        {
            string modStr = "";
            if ((mod & HotkeyManager.MOD_CONTROL) != 0) modStr += "Ctrl+";
            if ((mod & HotkeyManager.MOD_ALT)     != 0) modStr += "Alt+";
            if ((mod & HotkeyManager.MOD_SHIFT)   != 0) modStr += "Shift+";
            lblHotkeyInfo.Text = $"단축키: {modStr}{(char)vk}";
        }

        private static int VkFromText(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0x52;
            return (int)char.ToUpper(text[text.Length - 1]);
        }

        private void btnCaptureHotkey_Click(object sender, EventArgs e)
        {
            txtHotkey.Focus();
            txtHotkey.Text = "키를 누르세요...";
        }

        private void txtHotkey_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { txtHotkey.Text = ""; return; }
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete) return;

            string mod = "";
            if (e.Control) mod += "Ctrl+";
            if (e.Alt)     mod += "Alt+";
            if (e.Shift)   mod += "Shift+";
            txtHotkey.Text = mod + e.KeyCode.ToString();
            e.Handled          = true;
            e.SuppressKeyPress = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
