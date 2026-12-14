using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace QLEsport.Forms
{
    public class EsportKpiCard : Panel
    {
        private string _title = "TỔNG QUAN";
        private string _value = "0";
        private string _subtitle = string.Empty;
        private string _iconGlyph = "shield";
        private bool _showProgressBar;
        private float _progressValue;
        private string _liveHighlightText = string.Empty;
        private Image? _watermarkImage;
        private bool _isHovered;

        public EsportKpiCard()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            DoubleBuffered = true;
            BackColor = EsportTheme.MainCanvas;
            Cursor = Cursors.Hand;
            MinimumSize = new Size(180, 96);
            Size = new Size(240, 108);
        }

        [Category("Esport KPI")]
        [DefaultValue("TỔNG QUAN")]
        public string Title
        {
            get => _title;
            set { _title = value ?? string.Empty; Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue("0")]
        public string Value
        {
            get => _value;
            set { _value = value ?? string.Empty; Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue("")]
        public string Subtitle
        {
            get => _subtitle;
            set { _subtitle = value ?? string.Empty; Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue("shield")]
        public string IconGlyph
        {
            get => _iconGlyph;
            set { _iconGlyph = value ?? "shield"; Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue(false)]
        public bool ShowProgressBar
        {
            get => _showProgressBar;
            set { _showProgressBar = value; Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue(0f)]
        public float ProgressValue
        {
            get => _progressValue;
            set { _progressValue = Math.Clamp(value, 0f, 100f); Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue("")]
        public string LiveHighlightText
        {
            get => _liveHighlightText;
            set { _liveHighlightText = value ?? string.Empty; Invalidate(); }
        }

        [Category("Esport KPI")]
        [DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? WatermarkImage
        {
            get => _watermarkImage;
            set { _watermarkImage = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var canvasBrush = new SolidBrush(Parent?.BackColor ?? EsportTheme.MainCanvas);
            e.Graphics.FillRectangle(canvasBrush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            int w = ClientSize.Width - 1;
            int h = ClientSize.Height - 1;
            if (w <= 20 || h <= 20) return;

            const int chamfer = 14;
            using var cardPath = CreateChamferedPath(0, 0, w, h, chamfer);

            // 1. Uniform dark card background (#16161D, hover #1E1519)
            Color fillBg = _isHovered ? EsportTheme.KpiCardHoverBg : EsportTheme.KpiCardBg;
            using (var bgBrush = new SolidBrush(fillBg))
            {
                g.FillPath(bgBrush, cardPath);
            }

            // 2. Clipped region for subtle tournament logo watermark + top bar + progress bar
            var savedClip = g.Clip;
            g.SetClip(cardPath, CombineMode.Intersect);

            var logo = _watermarkImage ?? EsportTheme.EsportLogo;
            if (logo != null)
            {
                DrawLogoWatermark(g, logo, w, h);
            }

            // 3. Top-left red accent bar (3px thick, 45px long)
            Color accentColor = _isHovered ? EsportTheme.PrimaryRedHover : EsportTheme.PrimaryRed;
            using (var accentBrush = new SolidBrush(accentColor))
            {
                g.FillRectangle(accentBrush, 0, 0, 45, 3);
            }

            // 4. Bottom progress bar (4px) or bottom-left red square dot (4x4px)
            if (_showProgressBar)
            {
                int barH = 4;
                int barY = h - barH;
                using var trackBrush = new SolidBrush(EsportTheme.Border);
                g.FillRectangle(trackBrush, 1, barY, w - 1, barH);

                int fillW = (int)Math.Round((w - 1) * (_progressValue / 100f));
                if (fillW > 0)
                {
                    using var progBrush = new SolidBrush(accentColor);
                    g.FillRectangle(progBrush, 1, barY, fillW, barH);
                }
            }
            else
            {
                using var dotBrush = new SolidBrush(accentColor);
                g.FillRectangle(dotBrush, 8, h - 10, 4, 4);
            }

            g.Clip = savedClip;

            // 5. Crisp 1px chamfered border
            Color borderColor = _isHovered ? EsportTheme.PrimaryRed : EsportTheme.Border;
            using (var borderPen = new Pen(borderColor, 1f))
            {
                g.DrawPath(borderPen, cardPath);
            }

            // 6. Header Row: "// TITLE" on left + 28x28 red icon badge on right
            int padX = 14;
            int headerY = 12;

            using var prefixFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            using var titleFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
            using var redBrush = new SolidBrush(EsportTheme.PrimaryRed);
            using var mutedBrush = new SolidBrush(EsportTheme.TextMuted);

            const string prefix = "// ";
            g.DrawString(prefix, prefixFont, redBrush, padX, headerY);
            float prefixW = g.MeasureString(prefix, prefixFont).Width - 3f;

            int iconSize = 28;
            int iconX = w - iconSize - 14;
            int iconY = 11;

            var titleRect = new RectangleF(padX + prefixW, headerY, Math.Max(40, iconX - (padX + prefixW) - 6), 18);
            using var ellipsisFmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            g.DrawString(_title.ToUpperInvariant(), titleFont, mutedBrush, titleRect, ellipsisFmt);

            // Icon container 28x28 (#211519 fill, #3D1C22 border)
            var iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);
            using (var iconBgBrush = new SolidBrush(Color.FromArgb(33, 21, 25)))
            using (var iconBorderPen = new Pen(_isHovered ? EsportTheme.PrimaryRed : EsportTheme.HeroBorder, 1f))
            {
                g.FillRectangle(iconBgBrush, iconRect);
                g.DrawRectangle(iconBorderPen, iconRect);
            }

            DrawVectorIcon(g, iconRect, _iconGlyph, EsportTheme.PrimaryRedHover);

            // 7. Middle Row: Sharp large KPI value (#F8F9FA)
            int valueY = 32;
            int valueMaxW = w - padX * 2 - 4;
            float valueFontSize = _value.Length <= 5 ? 26F : (_value.Length <= 10 ? 18F : 14F);
            using var valueFont = new Font("Segoe UI", valueFontSize, FontStyle.Bold);
            using var valueBrush = new SolidBrush(EsportTheme.TextBright);

            var valueRect = new RectangleF(padX - 1, valueY, valueMaxW, 44);
            g.DrawString(_value, valueFont, valueBrush, valueRect, ellipsisFmt);

            // 8. Footer Row: Optional live red highlight + muted uppercase subtitle
            int footerY = h - (_showProgressBar ? 23 : 22);
            int footerStartX = _showProgressBar ? padX : padX + 5;
            using var footerFont = new Font("Segoe UI", 8F, FontStyle.Regular);
            using var footerLiveFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var liveBrush = new SolidBrush(EsportTheme.StatusLive);

            if (!string.IsNullOrWhiteSpace(_liveHighlightText))
            {
                var liveText = _liveHighlightText.ToUpperInvariant();
                g.DrawString(liveText, footerLiveFont, liveBrush, footerStartX, footerY);
                float liveW = g.MeasureString(liveText, footerLiveFont).Width + 4f;

                if (!string.IsNullOrWhiteSpace(_subtitle))
                {
                    var subRect = new RectangleF(footerStartX + liveW, footerY, Math.Max(20, w - (footerStartX + liveW) - 10), 16);
                    g.DrawString(_subtitle.ToUpperInvariant(), footerFont, mutedBrush, subRect, ellipsisFmt);
                }
            }
            else if (!string.IsNullOrWhiteSpace(_subtitle))
            {
                var subRect = new RectangleF(footerStartX, footerY, Math.Max(20, w - footerStartX - 10), 16);
                g.DrawString(_subtitle.ToUpperInvariant(), footerFont, mutedBrush, subRect, ellipsisFmt);
            }
        }

        private static void DrawLogoWatermark(Graphics g, Image logo, int cardWidth, int cardHeight)
        {
            int wmSize = Math.Clamp((int)(cardHeight * 0.88f), 68, 108);
            int wmX = cardWidth - wmSize + 10;
            int wmY = cardHeight - wmSize + 14;

            var matrix = new ColorMatrix
            {
                Matrix33 = 0.10f
            };

            using var attrs = new ImageAttributes();
            attrs.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

            g.DrawImage(
                logo,
                new Rectangle(wmX, wmY, wmSize, wmSize),
                0, 0, logo.Width, logo.Height,
                GraphicsUnit.Pixel,
                attrs);
        }

        private static GraphicsPath CreateChamferedPath(int x, int y, int width, int height, int chamfer)
        {
            var path = new GraphicsPath();
            path.StartFigure();
            path.AddLine(x, y, x + width - chamfer, y);
            path.AddLine(x + width - chamfer, y, x + width, y + chamfer);
            path.AddLine(x + width, y + chamfer, x + width, y + height);
            path.AddLine(x + width, y + height, x, y + height);
            path.CloseFigure();
            return path;
        }

        private static void DrawVectorIcon(Graphics g, Rectangle rect, string glyph, Color color)
        {
            float cx = rect.X + rect.Width / 2f;
            float cy = rect.Y + rect.Height / 2f;

            using var pen = new Pen(color, 1.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var brush = new SolidBrush(color);

            switch (glyph.ToLowerInvariant())
            {
                case "shield":
                    PointF[] shield =
                    [
                        new(cx, rect.Y + 6),
                        new(rect.Right - 7, rect.Y + 9),
                        new(rect.Right - 8, cy + 2),
                        new(cx, rect.Bottom - 6),
                        new(rect.X + 8, cy + 2),
                        new(rect.X + 7, rect.Y + 9)
                    ];
                    g.DrawPolygon(pen, shield);
                    g.DrawLine(pen, cx, rect.Y + 9, cx, rect.Bottom - 9);
                    break;

                case "players":
                    g.FillEllipse(brush, cx - 2.6f, rect.Y + 7, 5.2f, 5.2f);
                    g.DrawArc(pen, cx - 5.5f, cy + 0.5f, 11f, 8f, 190, 160);
                    g.FillEllipse(brush, cx - 7.5f, rect.Y + 9.5f, 3.6f, 3.6f);
                    g.FillEllipse(brush, cx + 3.9f, rect.Y + 9.5f, 3.6f, 3.6f);
                    break;

                case "match":
                case "swords":
                    g.DrawLine(pen, rect.X + 7, rect.Y + 7, rect.Right - 7, rect.Bottom - 7);
                    g.DrawLine(pen, rect.Right - 7, rect.Y + 7, rect.X + 7, rect.Bottom - 7);
                    g.DrawLine(pen, rect.X + 7, rect.Bottom - 10, rect.X + 10, rect.Bottom - 7);
                    g.DrawLine(pen, rect.Right - 10, rect.Bottom - 7, rect.Right - 7, rect.Bottom - 10);
                    break;

                case "trophy":
                    g.DrawRectangle(pen, cx - 4.5f, rect.Y + 7, 9f, 7f);
                    g.DrawLine(pen, cx, rect.Y + 14, cx, rect.Bottom - 8);
                    g.DrawLine(pen, cx - 4f, rect.Bottom - 7, cx + 4f, rect.Bottom - 7);
                    g.DrawArc(pen, cx - 7.5f, rect.Y + 8, 3.5f, 4.5f, 90, 180);
                    g.DrawArc(pen, cx + 4f, rect.Y + 8, 3.5f, 4.5f, 270, 180);
                    break;

                case "bolt":
                case "diff":
                    PointF[] bolt =
                    [
                        new(cx + 1.5f, rect.Y + 6),
                        new(cx - 4.5f, cy + 1),
                        new(cx, cy + 1),
                        new(cx - 1.5f, rect.Bottom - 6),
                        new(cx + 4.5f, cy - 1),
                        new(cx, cy - 1)
                    ];
                    g.FillPolygon(brush, bolt);
                    break;

                default:
                    using (var glyphFont = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular))
                    {
                        var sz = g.MeasureString(glyph, glyphFont);
                        g.DrawString(glyph, glyphFont, brush, cx - sz.Width / 2f, cy - sz.Height / 2f);
                    }
                    break;
            }
        }
    }
}
