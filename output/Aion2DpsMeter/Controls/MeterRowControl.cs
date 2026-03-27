using System;
using System.Drawing;
using System.Windows.Forms;
using Aion2DpsMeter.Models;

namespace Aion2DpsMeter.Controls
{
    /// <summary>
    /// DPS 미터기 한 행 (커스텀 페인팅). 클릭 시 DetailsForm 열기.
    /// </summary>
    public partial class MeterRowControl : UserControl
    {
        // ── 색상 ────────────────────────────────────────────────────────────────
        private static readonly Color BackgroundColor   = Color.FromArgb(12, 22, 40);
        private static readonly Color NormalBarColor    = Color.FromArgb(255, 200, 55);
        private static readonly Color MyCharBarColor    = Color.FromArgb(101, 214, 53);
        private static readonly Color WarnBarColor      = Color.FromArgb(255, 165, 55);
        private static readonly Color ErrorBarColor     = Color.FromArgb(194, 67, 67);
        private static readonly Color DpsTextColor      = Color.White;
        private static readonly Color AmountTextColor   = Color.FromArgb(255, 229, 102);
        private static readonly Color ContribTextColor  = Color.FromArgb(255, 229, 102);
        private static readonly Color DimTextColor      = Color.FromArgb(180, 180, 180);
        // 서버별 이름 색상
        private static readonly Color ServerAColor      = Color.FromArgb(149, 221, 255); // 1001-1021
        private static readonly Color ServerBColor      = Color.FromArgb(243, 165, 255); // 2001-2021

        // ── 데이터 ──────────────────────────────────────────────────────────────
        private double _fillRatio;
        private double _contribPct;
        private double _amount;
        private double _dps;
        private string _nickname    = "";
        private string _jobName     = "";
        private bool   _isMyChar;
        private int    _server;
        private Image  _jobIcon;

        // ── 설정 ────────────────────────────────────────────────────────────────
        public DisplayMode     DisplayMode  { get; set; } = DisplayMode.DpsPercent;
        public NameDisplayMode NameDisplay  { get; set; } = NameDisplayMode.All;

        public int RowId { get; set; }
        public event Action<int> RowClicked;

        public MeterRowControl()
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.DoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            BackColor = BackgroundColor;
            Cursor    = Cursors.Hand;
        }

        public void UpdateData(
            string nickname, string job, double dps, double contribPct,
            double fillRatio, Image jobIcon, bool isMyChar,
            double amount = 0, int server = 0)
        {
            _nickname    = nickname;
            _jobName     = job;
            _dps         = dps;
            _amount      = amount;
            _contribPct  = contribPct;
            _fillRatio   = Math.Max(0, Math.Min(1, fillRatio));
            _jobIcon     = jobIcon;
            _isMyChar    = isMyChar;
            _server      = server;
            Invalidate();
        }

        public void ClearData()
        {
            _nickname = ""; _jobName = ""; _dps = 0; _amount = 0;
            _contribPct = 0; _fillRatio = 0; _jobIcon = null;
            _isMyChar = false; _server = 0;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackgroundColor);

            if (string.IsNullOrEmpty(_nickname)) return;

            // DPS 바
            Color barColor;
            if (_isMyChar)            barColor = MyCharBarColor;
            else if (_contribPct < 3) barColor = ErrorBarColor;
            else if (_contribPct < 5) barColor = WarnBarColor;
            else                      barColor = NormalBarColor;

            int barWidth = (int)(Width * _fillRatio);
            if (barWidth > 0)
                using (var brush = new SolidBrush(Color.FromArgb(80, barColor)))
                    g.FillRectangle(brush, 0, 0, barWidth, Height);

            // 직업 아이콘
            int iconSize = Height - 4;
            int x = 4;
            if (_jobIcon != null)
            {
                g.DrawImage(_jobIcon, x, 2, iconSize, iconSize);
                x += iconSize + 4;
            }
            else
            {
                x += 4;
            }

            // 닉네임 (이름 표기 모드 적용)
            string displayName = GetDisplayName(_nickname);
            Color  nameColor   = GetNameColor(_server);
            using (var font  = new Font("굴림", 9f, FontStyle.Regular))
            using (var brush = new SolidBrush(nameColor))
                g.DrawString(displayName, font, brush, x, 4);

            // 우측 수치 (표시 모드 적용)
            DrawStats(g);
        }

        private void DrawStats(Graphics g)
        {
            using (var font = new Font("굴림", 8f, FontStyle.Regular))
            {
                string dpsStr     = $"{_dps:N0}/초";
                string contribStr = $"{_contribPct:F1}%";
                string amountStr  = FormatAmount(_amount);

                float rightX = Width - 4;

                switch (DisplayMode)
                {
                    case DisplayMode.DpsPercent:
                    {
                        // 기여도% 아래, DPS 위
                        SizeF czSz = g.MeasureString(contribStr, font);
                        g.DrawString(contribStr, font,
                            new SolidBrush(ContribTextColor),
                            rightX - czSz.Width, Height / 2 + 1);

                        SizeF dzSz = g.MeasureString(dpsStr, font);
                        g.DrawString(dpsStr, font,
                            new SolidBrush(DpsTextColor),
                            rightX - dzSz.Width, 2);
                        break;
                    }
                    case DisplayMode.AmountDpsPercent:
                    {
                        // 세 줄이 한 줄에 들어가기엔 좁아서 두 줄로: 위=누적  DPS, 아래=기여도
                        string topStr = $"{amountStr}  {dpsStr}";
                        SizeF tSz = g.MeasureString(topStr, font);
                        g.DrawString(topStr, font,
                            new SolidBrush(DpsTextColor),
                            rightX - tSz.Width, 2);

                        SizeF czSz = g.MeasureString(contribStr, font);
                        g.DrawString(contribStr, font,
                            new SolidBrush(ContribTextColor),
                            rightX - czSz.Width, Height / 2 + 1);
                        break;
                    }
                    case DisplayMode.AmountPercent:
                    {
                        SizeF aSz = g.MeasureString(amountStr, font);
                        g.DrawString(amountStr, font,
                            new SolidBrush(AmountTextColor),
                            rightX - aSz.Width, 2);

                        SizeF czSz = g.MeasureString(contribStr, font);
                        g.DrawString(contribStr, font,
                            new SolidBrush(ContribTextColor),
                            rightX - czSz.Width, Height / 2 + 1);
                        break;
                    }
                }
            }
        }

        private string GetDisplayName(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            switch (NameDisplay)
            {
                case NameDisplayMode.All:    return name;
                case NameDisplayMode.MeOnly: return _isMyChar ? name : MaskName(name);
                case NameDisplayMode.Hidden: return MaskName(name);
                default:                     return name;
            }
        }

        private static string MaskName(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            return name[0] + "***";
        }

        private static Color GetNameColor(int server)
        {
            if (server >= 1001 && server <= 1021) return ServerAColor;
            if (server >= 2001 && server <= 2021) return ServerBColor;
            return Color.White;
        }

        private static string FormatAmount(double amount)
        {
            if (amount >= 1_000_000) return $"{amount / 1_000_000:F1}M";
            if (amount >= 1_000)     return $"{amount / 1_000:F1}k";
            return ((long)amount).ToString();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (!string.IsNullOrEmpty(_nickname))
                RowClicked?.Invoke(RowId);
        }
    }
}
