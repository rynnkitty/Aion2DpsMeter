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
        // 색상 (styles.css 기반)
        private static readonly Color BackgroundColor   = Color.FromArgb(12, 22, 40);
        private static readonly Color NormalBarColor    = Color.FromArgb(255, 200, 55);
        private static readonly Color MyCharBarColor    = Color.FromArgb(101, 214, 53);
        private static readonly Color WarnBarColor      = Color.FromArgb(255, 165, 55);
        private static readonly Color ErrorBarColor     = Color.FromArgb(194, 67, 67);
        private static readonly Color DpsTextColor      = Color.FromArgb(41, 255, 111);
        private static readonly Color ForegroundColor   = Color.White;
        private static readonly Color DimTextColor      = Color.FromArgb(180, 180, 180);

        private double _fillRatio;
        private double _contribPct;
        private string _nickname = "";
        private string _dpsText  = "";
        private string _contribText = "";
        private string _jobName  = "";
        private bool _isMyChar;

        private Image _jobIcon;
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
            Cursor = Cursors.Hand;
        }

        public void UpdateData(
            string nickname, string job, double dps, double contribPct,
            double fillRatio, Image jobIcon, bool isMyChar)
        {
            _nickname   = nickname;
            _jobName    = job;
            _dpsText    = $"{dps:N0}/초";
            _contribText= $"{contribPct:F1}%";
            _contribPct = contribPct;
            _fillRatio  = Math.Max(0, Math.Min(1, fillRatio));
            _jobIcon    = jobIcon;
            _isMyChar   = isMyChar;
            Invalidate();
        }

        public void ClearData()
        {
            _nickname = ""; _jobName = ""; _dpsText = ""; _contribText = "";
            _contribPct = 0; _fillRatio = 0; _jobIcon = null; _isMyChar = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackgroundColor);

            if (string.IsNullOrEmpty(_nickname)) return;

            // DPS 바 그리기
            Color barColor;
            if (_isMyChar)          barColor = MyCharBarColor;
            else if (_contribPct < 3) barColor = ErrorBarColor;
            else if (_contribPct < 5) barColor = WarnBarColor;
            else                    barColor = NormalBarColor;

            int barWidth = (int)(Width * _fillRatio);
            if (barWidth > 0)
            {
                using (var brush = new SolidBrush(Color.FromArgb(80, barColor)))
                    g.FillRectangle(brush, 0, 0, barWidth, Height);
            }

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

            // 닉네임
            using (var font = new Font("굴림", 9f, FontStyle.Regular))
            using (var brush = new SolidBrush(ForegroundColor))
            {
                g.DrawString(_nickname, font, brush, x, 4);
            }

            // DPS / 기여도 (우측 정렬)
            using (var font = new Font("굴림", 8f, FontStyle.Regular))
            {
                using (var brush = new SolidBrush(DpsTextColor))
                {
                    SizeF sz = g.MeasureString(_dpsText, font);
                    g.DrawString(_dpsText, font, brush, Width - sz.Width - 4, 2);
                }
                using (var brush = new SolidBrush(DimTextColor))
                {
                    SizeF sz = g.MeasureString(_contribText, font);
                    g.DrawString(_contribText, font, brush, Width - sz.Width - 4, Height / 2 + 1);
                }
            }
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (!string.IsNullOrEmpty(_nickname))
                RowClicked?.Invoke(RowId);
        }
    }
}
