using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;

namespace QLEsport.Forms
{
    internal static class EsportTheme
    {
        // ==================== COLOR PALETTE (RED - BLACK ESPORT) ====================
        public static readonly Color MainCanvas = Color.FromArgb(11, 11, 15);           // #0B0B0F
        public static readonly Color SurfaceDark = Color.FromArgb(18, 18, 24);          // #121218
        public static readonly Color CardBg = Color.FromArgb(24, 24, 32);               // #181820
        public static readonly Color CardAltBg = Color.FromArgb(20, 20, 27);            // #14141B
        public static readonly Color KpiCardBg = Color.FromArgb(22, 22, 29);            // #16161D
        public static readonly Color KpiCardHoverBg = Color.FromArgb(30, 21, 25);       // #1E1519
        public static readonly Color Border = Color.FromArgb(42, 42, 53);               // #2A2A35
        public static readonly Color GridLine = Color.FromArgb(38, 38, 48);             // #262630
        public static readonly Color PrimaryRed = Color.FromArgb(229, 9, 20);           // #E50914
        public static readonly Color PrimaryRedHover = Color.FromArgb(255, 42, 59);     // #FF2A3B
        public static readonly Color ActiveRedBg = Color.FromArgb(43, 18, 22);          // #2B1216
        public static readonly Color GridSelectionBg = Color.FromArgb(58, 21, 26);      // #3A151A
        public static readonly Color GridHeaderBg = Color.FromArgb(36, 17, 21);         // #241115
        public static readonly Color HeroCardBg = Color.FromArgb(22, 17, 20);           // #161114
        public static readonly Color SidebarHover = Color.FromArgb(30, 30, 40);         // #1E1E28
        public static readonly Color InputBg = Color.FromArgb(18, 18, 24);              // #121218
        public static readonly Color ButtonSecondaryBg = Color.FromArgb(34, 34, 44);    // #22222C
        public static readonly Color ButtonSecondaryHover = Color.FromArgb(46, 46, 58); // #2E2E3A

        public static readonly Color TextPrimary = Color.FromArgb(245, 245, 247);       // #F5F5F7
        public static readonly Color TextBright = Color.FromArgb(248, 249, 250);        // #F8F9FA
        public static readonly Color TextMuted = Color.FromArgb(156, 163, 175);         // #9CA3AF

        public static readonly Color StatusLive = Color.FromArgb(255, 42, 59);          // #FF2A3B
        public static readonly Color StatusFinished = Color.FromArgb(16, 185, 129);     // #10B981
        public static readonly Color StatusUpcoming = Color.FromArgb(107, 114, 128);    // #6B7280

        public static readonly Color HeroBorder = Color.FromArgb(61, 28, 34);             // #3D1C22

        public static readonly Color[] RedChartRamp =
        [
            Color.FromArgb(229, 9, 20),    // #E50914
            Color.FromArgb(214, 12, 22),   // #D60C16
            Color.FromArgb(198, 14, 24),   // #C60E18
            Color.FromArgb(183, 16, 25),   // #B71019
            Color.FromArgb(168, 18, 27)    // #A8121B
        ];

        // ==================== SAFE LOGO LOADER ====================
        private static Image? _cachedLogo;
        private static bool _logoLoadAttempted;

        public static Image? EsportLogo
        {
            get
            {
                if (!_logoLoadAttempted)
                {
                    _logoLoadAttempted = true;
                    _cachedLogo = LoadLogoSafely();
                }
                return _cachedLogo;
            }
        }

        private static Image? LoadLogoSafely()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] candidatePaths =
                [
                    Path.Combine(baseDir, "Resources", "esport_logo.png"),
                    Path.Combine(baseDir, "esport_logo.png"),
                    Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "Resources", "esport_logo.png"))
                ];

                foreach (var path in candidatePaths)
                {
                    if (!File.Exists(path)) continue;
                    var bytes = File.ReadAllBytes(path);
                    using var ms = new MemoryStream(bytes);
                    using var loaded = Image.FromStream(ms);
                    return new Bitmap(loaded);
                }
            }
            catch
            {
                // Safely return null if logo asset is missing or unreadable
            }

            return null;
        }

        // ==================== WIN32 DARK TITLE BAR ====================
        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void ApplyDarkTitleBar(Form form)
        {
            void Apply()
            {
                try
                {
                    if (!form.IsHandleCreated) return;
                    int darkMode = 1;
                    // Windows 10 20H1+ & Windows 11 (attribute 20), fallback attribute 19
                    if (DwmSetWindowAttribute(form.Handle, 20, ref darkMode, sizeof(int)) != 0)
                    {
                        DwmSetWindowAttribute(form.Handle, 19, ref darkMode, sizeof(int));
                    }
                }
                catch
                {
                    // Ignore on unsupported OS versions
                }
            }

            if (form.IsHandleCreated) Apply();
            else form.HandleCreated += (_, _) => Apply();
        }

        // ==================== DOUBLE BUFFERING ====================
        public static void EnableDoubleBuffering(Control control)
        {
            var prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            prop?.SetValue(control, true, null);
        }

        public static void EnableDoubleBufferingRecursive(Control root)
        {
            EnableDoubleBuffering(root);
            foreach (Control child in root.Controls)
            {
                EnableDoubleBufferingRecursive(child);
            }
        }

        // ==================== DATAGRIDVIEW STYLING ====================
        public static void StyleDataGridView(DataGridView dgv, int rowHeight = 38)
        {
            EnableDoubleBuffering(dgv);

            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = CardBg;
            dgv.GridColor = GridLine;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = rowHeight;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridHeaderBg,
                ForeColor = TextPrimary,
                SelectionBackColor = GridHeaderBg,
                SelectionForeColor = TextPrimary,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CardBg,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                SelectionBackColor = GridSelectionBg,
                SelectionForeColor = Color.White,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = CardAltBg,
                ForeColor = TextPrimary,
                SelectionBackColor = GridSelectionBg,
                SelectionForeColor = Color.White
            };

            // Uppercase column headers & crisp 2px red underline beneath header row
            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
            dgv.CellPainting -= Dgv_CellPainting;
            dgv.CellPainting += Dgv_CellPainting;
        }

        private static void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is not DataGridView dgv) return;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderText = col.HeaderText.ToUpperInvariant();
            }
        }

        private static void Dgv_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1 || e.ColumnIndex < 0) return;

            e.PaintBackground(e.ClipBounds, false);
            e.PaintContent(e.ClipBounds);

            using var redPen = new Pen(PrimaryRed, 2f);
            e.Graphics!.DrawLine(
                redPen,
                e.CellBounds.Left,
                e.CellBounds.Bottom - 1,
                e.CellBounds.Right,
                e.CellBounds.Bottom - 1);

            e.Handled = true;
        }

        // ==================== BUTTON STYLING ====================
        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryRedHover;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 10, 18);
            btn.BackColor = PrimaryRed;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleOutlineButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = PrimaryRed;
            btn.FlatAppearance.MouseOverBackColor = PrimaryRed;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 10, 18);
            btn.BackColor = Color.FromArgb(24, 16, 19);
            btn.ForeColor = PrimaryRedHover;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter -= OutlineBtn_MouseEnter;
            btn.MouseLeave -= OutlineBtn_MouseLeave;
            btn.MouseEnter += OutlineBtn_MouseEnter;
            btn.MouseLeave += OutlineBtn_MouseLeave;
        }

        private static void OutlineBtn_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button b)
            {
                b.BackColor = PrimaryRed;
                b.ForeColor = Color.White;
            }
        }

        private static void OutlineBtn_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button b)
            {
                b.BackColor = Color.FromArgb(24, 16, 19);
                b.ForeColor = PrimaryRedHover;
            }
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Border;
            btn.FlatAppearance.MouseOverBackColor = ButtonSecondaryHover;
            btn.BackColor = ButtonSecondaryBg;
            btn.ForeColor = TextPrimary;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleSuccessButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = StatusFinished;
            btn.FlatAppearance.MouseOverBackColor = StatusFinished;
            btn.BackColor = Color.FromArgb(14, 42, 34);
            btn.ForeColor = StatusFinished;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            btn.MouseEnter -= SuccessBtn_MouseEnter;
            btn.MouseLeave -= SuccessBtn_MouseLeave;
            btn.MouseEnter += SuccessBtn_MouseEnter;
            btn.MouseLeave += SuccessBtn_MouseLeave;
        }

        private static void SuccessBtn_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button b)
            {
                b.BackColor = StatusFinished;
                b.ForeColor = Color.White;
            }
        }

        private static void SuccessBtn_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button b)
            {
                b.BackColor = Color.FromArgb(14, 42, 34);
                b.ForeColor = StatusFinished;
            }
        }

        // ==================== CARD & HERO PANEL STYLING ====================
        public static void StyleCardPanel(Panel panel, bool isHero = false)
        {
            EnableDoubleBuffering(panel);
            panel.BorderStyle = BorderStyle.None;
            panel.BackColor = isHero ? HeroCardBg : CardBg;

            panel.Paint -= CardPanel_Paint;
            panel.Paint -= HeroPanel_Paint;

            if (isHero)
                panel.Paint += HeroPanel_Paint;
            else
                panel.Paint += CardPanel_Paint;

            panel.Resize -= Panel_ResizeInvalidate;
            panel.Resize += Panel_ResizeInvalidate;
        }

        private static void Panel_ResizeInvalidate(object? sender, EventArgs e)
        {
            if (sender is Control c) c.Invalidate();
        }

        private static void CardPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var pen = new Pen(Border, 1f);
            g.DrawRectangle(pen, rect);
        }

        private static void HeroPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            // Subtle dark crimson diagonal glow
            using (var grad = new LinearGradientBrush(
                new Rectangle(0, 0, Math.Max(1, panel.Width), Math.Max(1, panel.Height)),
                Color.FromArgb(46, 15, 20),
                HeroCardBg,
                LinearGradientMode.ForwardDiagonal))
            {
                g.FillRectangle(grad, 1, 1, Math.Max(0, panel.Width - 2), Math.Max(0, panel.Height - 2));
            }

            // Subtle diagonal tactical lines on top-right
            using (var hatchPen = new Pen(Color.FromArgb(18, 229, 9, 20), 1f))
            {
                for (int x = panel.Width - 160; x < panel.Width + panel.Height; x += 14)
                {
                    g.DrawLine(hatchPen, x, 0, x - panel.Height, panel.Height);
                }
            }

            // Outer 1px #3D1C22 border + prominent 3px red top bar #E50914
            using (var borderPen = new Pen(HeroBorder, 1f))
            {
                g.DrawRectangle(borderPen, rect);
            }

            using (var topBarBrush = new SolidBrush(PrimaryRed))
            {
                g.FillRectangle(topBarBrush, 0, 0, panel.Width, 3);
            }
        }

        // ==================== INPUT & TABCONTROL STYLING ====================
        public static void StyleInputControls(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    tb.BackColor = InputBg;
                    tb.ForeColor = TextPrimary;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is ComboBox cb)
                {
                    cb.BackColor = InputBg;
                    cb.ForeColor = TextPrimary;
                    cb.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is NumericUpDown num)
                {
                    num.BackColor = InputBg;
                    num.ForeColor = TextPrimary;
                    num.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = CardBg;
                    dtp.CalendarForeColor = TextPrimary;
                    dtp.CalendarTitleBackColor = GridHeaderBg;
                    dtp.CalendarTitleForeColor = TextPrimary;
                }

                if (ctrl.HasChildren)
                {
                    StyleInputControls(ctrl);
                }
            }
        }

        public static void StyleTabControl(TabControl tab)
        {
            EnableDoubleBuffering(tab);
            tab.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab.Appearance = TabAppearance.Normal;
            tab.SizeMode = TabSizeMode.Fixed;
            tab.ItemSize = new Size(190, 38);

            tab.DrawItem -= Tab_DrawItem;
            tab.DrawItem += Tab_DrawItem;
        }

        private static void Tab_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is not TabControl tab || e.Index < 0 || e.Index >= tab.TabPages.Count)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = e.Index == tab.SelectedIndex;
            var rect = e.Bounds;

            using var bgBrush = new SolidBrush(isSelected ? ActiveRedBg : SurfaceDark);
            g.FillRectangle(bgBrush, rect);

            using var borderPen = new Pen(Border, 1f);
            g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);

            if (isSelected)
            {
                using var redBrush = new SolidBrush(PrimaryRed);
                g.FillRectangle(redBrush, rect.X, rect.Bottom - 3, rect.Width, 3);
            }

            var text = tab.TabPages[e.Index].Text.ToUpperInvariant();
            using var font = new Font("Segoe UI", 9F, isSelected ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(
                g,
                text,
                font,
                rect,
                isSelected ? TextPrimary : TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        // ==================== STATUS STRIP RENDERER ====================
        public static void StyleStatusStrip(StatusStrip strip)
        {
            strip.BackColor = SurfaceDark;
            strip.ForeColor = TextMuted;
            strip.Renderer = new DarkStatusStripRenderer();
        }

        private sealed class DarkStatusStripRenderer : ToolStripProfessionalRenderer
        {
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using var brush = new SolidBrush(SurfaceDark);
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using var pen = new Pen(Border, 1f);
                e.Graphics.DrawLine(pen, 0, 0, e.ToolStrip.Width, 0);
            }
        }
    }

    public class EsportTabControl : TabControl
    {
        public EsportTabControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint |
                ControlStyles.ResizeRedraw,
                true);

            DoubleBuffered = true;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(195, 38);
            Padding = new Point(12, 6);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            using var brush = new SolidBrush(EsportTheme.MainCanvas);
            pevent.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var bgBrush = new SolidBrush(EsportTheme.MainCanvas);
            g.FillRectangle(bgBrush, ClientRectangle);

            // Thin divider line beneath tab strip
            if (TabCount > 0)
            {
                int stripBottom = GetTabRect(0).Bottom;
                using var divPen = new Pen(EsportTheme.Border, 1f);
                g.DrawLine(divPen, 0, stripBottom, Width, stripBottom);
            }

            for (int i = 0; i < TabCount; i++)
            {
                bool isSelected = i == SelectedIndex;
                var rect = GetTabRect(i);
                var tabRect = new Rectangle(rect.X, rect.Y, rect.Width - 4, rect.Height);

                using var tabBrush = new SolidBrush(isSelected ? EsportTheme.ActiveRedBg : EsportTheme.SurfaceDark);
                g.FillRectangle(tabBrush, tabRect);

                using var borderPen = new Pen(isSelected ? EsportTheme.PrimaryRed : EsportTheme.Border, 1f);
                g.DrawRectangle(borderPen, tabRect.X, tabRect.Y, tabRect.Width - 1, tabRect.Height - 1);

                if (isSelected)
                {
                    using var accentBrush = new SolidBrush(EsportTheme.PrimaryRed);
                    g.FillRectangle(accentBrush, tabRect.X, tabRect.Bottom - 3, tabRect.Width, 3);
                }

                string title = TabPages[i].Text.ToUpperInvariant();
                using var font = new Font("Segoe UI", 9F, isSelected ? FontStyle.Bold : FontStyle.Regular);
                TextRenderer.DrawText(
                    g,
                    title,
                    font,
                    tabRect,
                    isSelected ? EsportTheme.TextPrimary : EsportTheme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }
    }
}
