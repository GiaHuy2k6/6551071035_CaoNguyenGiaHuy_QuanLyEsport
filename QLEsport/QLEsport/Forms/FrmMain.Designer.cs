namespace QLEsport.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            pnlSidebarRightBorder = new Panel();
            pnlSidebarFooter = new Panel();
            pnlSidebarFooterTopBorder = new Panel();
            lblStudentInfo = new Label();
            btnAbout = new Button();
            btnSeedSample = new Button();
            btnQuickRefresh = new Button();
            lblToolSection = new Label();
            pnlSidebarDivider = new Panel();
            btnNavRanking = new Button();
            btnNavMatch = new Button();
            btnNavTeamPlayer = new Button();
            btnNavDashboard = new Button();
            lblNavSection = new Label();
            pnlBrand = new Panel();
            picBrandLogo = new PictureBox();
            pnlBrandBottomBorder = new Panel();
            lblAppSub = new Label();
            lblAppLogo = new Label();
            pnlRight = new Panel();
            statusStripMain = new StatusStrip();
            lblStatusDot = new ToolStripStatusLabel();
            lblStatusDb = new ToolStripStatusLabel();
            lblStatusSpacer = new ToolStripStatusLabel();
            lblStatusSummary = new ToolStripStatusLabel();
            pnlContent = new Panel();
            pnlDashboard = new Panel();
            tlpDashboardBody = new TableLayoutPanel();
            pnlTopTeams = new Panel();
            dgvTopTeams = new DataGridView();
            pnlTopTeamsHeader = new Panel();
            btnViewFullRanking = new Button();
            lblTopTeamsTitle = new Label();
            pnlRecentMatches = new Panel();
            dgvRecentMatches = new DataGridView();
            pnlRecentHeader = new Panel();
            btnManageMatches = new Button();
            lblRecentTitle = new Label();
            tlpDashboardBottom = new TableLayoutPanel();
            pnlRoleChartCard = new Panel();
            pnlRoleChart = new Panel();
            lblRoleChartTitle = new Label();
            pnlSpotlight = new Panel();
            btnSpotlightAction = new Button();
            lblSpotlightMeta = new Label();
            lblSpotlightMatchup = new Label();
            lblSpotlightBadge = new Label();
            tlpStats = new TableLayoutPanel();
            kpiTeams = new EsportKpiCard();
            kpiPlayers = new EsportKpiCard();
            kpiMatches = new EsportKpiCard();
            kpiFinished = new EsportKpiCard();
            pnlHeader = new Panel();
            lblHeaderDate = new Label();
            lblPageTitle = new Label();
            pnlHeaderBorder = new Panel();

            pnlSidebar.SuspendLayout();
            pnlSidebarFooter.SuspendLayout();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).BeginInit();
            pnlRight.SuspendLayout();
            statusStripMain.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlDashboard.SuspendLayout();
            tlpDashboardBody.SuspendLayout();
            pnlTopTeams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopTeams).BeginInit();
            pnlTopTeamsHeader.SuspendLayout();
            pnlRecentMatches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentMatches).BeginInit();
            pnlRecentHeader.SuspendLayout();
            tlpDashboardBottom.SuspendLayout();
            pnlRoleChartCard.SuspendLayout();
            pnlSpotlight.SuspendLayout();
            tlpStats.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(18, 18, 24);
            pnlSidebar.Controls.Add(btnAbout);
            pnlSidebar.Controls.Add(btnSeedSample);
            pnlSidebar.Controls.Add(btnQuickRefresh);
            pnlSidebar.Controls.Add(lblToolSection);
            pnlSidebar.Controls.Add(pnlSidebarDivider);
            pnlSidebar.Controls.Add(btnNavRanking);
            pnlSidebar.Controls.Add(btnNavMatch);
            pnlSidebar.Controls.Add(btnNavTeamPlayer);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(lblNavSection);
            pnlSidebar.Controls.Add(pnlSidebarFooter);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Controls.Add(pnlSidebarRightBorder);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(242, 680);
            pnlSidebar.TabIndex = 0;

            // pnlSidebarRightBorder (1px #2A2A35)
            pnlSidebarRightBorder.BackColor = Color.FromArgb(42, 42, 53);
            pnlSidebarRightBorder.Dock = DockStyle.Right;
            pnlSidebarRightBorder.Location = new Point(241, 0);
            pnlSidebarRightBorder.Name = "pnlSidebarRightBorder";
            pnlSidebarRightBorder.Size = new Size(1, 680);
            pnlSidebarRightBorder.TabIndex = 12;

            // pnlBrand
            pnlBrand.BackColor = Color.FromArgb(18, 18, 24);
            pnlBrand.Controls.Add(picBrandLogo);
            pnlBrand.Controls.Add(lblAppSub);
            pnlBrand.Controls.Add(lblAppLogo);
            pnlBrand.Controls.Add(pnlBrandBottomBorder);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(241, 84);
            pnlBrand.TabIndex = 0;

            picBrandLogo.BackColor = Color.Transparent;
            picBrandLogo.Location = new Point(14, 21);
            picBrandLogo.Name = "picBrandLogo";
            picBrandLogo.Size = new Size(42, 42);
            picBrandLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picBrandLogo.TabIndex = 2;
            picBrandLogo.TabStop = false;

            lblAppLogo.AutoSize = true;
            lblAppLogo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblAppLogo.ForeColor = Color.FromArgb(245, 245, 247);
            lblAppLogo.Location = new Point(62, 21);
            lblAppLogo.Name = "lblAppLogo";
            lblAppLogo.Size = new Size(140, 24);
            lblAppLogo.TabIndex = 0;
            lblAppLogo.Text = "Esport Gaming";

            lblAppSub.AutoSize = true;
            lblAppSub.Font = new Font("Segoe UI", 8.2F, FontStyle.Regular);
            lblAppSub.ForeColor = Color.FromArgb(156, 163, 175);
            lblAppSub.Location = new Point(64, 46);
            lblAppSub.Name = "lblAppSub";
            lblAppSub.Size = new Size(146, 15);
            lblAppSub.TabIndex = 1;
            lblAppSub.Text = "Quản lý Giải đấu Esport";

            pnlBrandBottomBorder.BackColor = Color.FromArgb(42, 42, 53);
            pnlBrandBottomBorder.Dock = DockStyle.Bottom;
            pnlBrandBottomBorder.Location = new Point(0, 83);
            pnlBrandBottomBorder.Name = "pnlBrandBottomBorder";
            pnlBrandBottomBorder.Size = new Size(241, 1);
            pnlBrandBottomBorder.TabIndex = 3;

            // lblNavSection
            lblNavSection.Dock = DockStyle.Top;
            lblNavSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNavSection.ForeColor = Color.FromArgb(107, 114, 128);
            lblNavSection.Location = new Point(0, 84);
            lblNavSection.Name = "lblNavSection";
            lblNavSection.Padding = new Padding(18, 14, 0, 4);
            lblNavSection.Size = new Size(241, 34);
            lblNavSection.TabIndex = 1;
            lblNavSection.Text = "ĐIỀU HƯỚNG CHÍNH";

            // btnNavDashboard
            btnNavDashboard.BackColor = Color.FromArgb(43, 18, 22);
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.Dock = DockStyle.Top;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavDashboard.ForeColor = Color.FromArgb(245, 245, 247);
            btnNavDashboard.Location = new Point(0, 118);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(18, 0, 0, 0);
            btnNavDashboard.Size = new Size(241, 44);
            btnNavDashboard.TabIndex = 2;
            btnNavDashboard.Text = "Tổng quan giải đấu";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.UseMnemonic = false;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click;

            // btnNavTeamPlayer
            btnNavTeamPlayer.BackColor = Color.FromArgb(18, 18, 24);
            btnNavTeamPlayer.Cursor = Cursors.Hand;
            btnNavTeamPlayer.Dock = DockStyle.Top;
            btnNavTeamPlayer.FlatAppearance.BorderSize = 0;
            btnNavTeamPlayer.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnNavTeamPlayer.FlatStyle = FlatStyle.Flat;
            btnNavTeamPlayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnNavTeamPlayer.ForeColor = Color.FromArgb(156, 163, 175);
            btnNavTeamPlayer.Location = new Point(0, 162);
            btnNavTeamPlayer.Name = "btnNavTeamPlayer";
            btnNavTeamPlayer.Padding = new Padding(18, 0, 0, 0);
            btnNavTeamPlayer.Size = new Size(241, 44);
            btnNavTeamPlayer.TabIndex = 3;
            btnNavTeamPlayer.Text = "Đội tuyển & Tuyển thủ";
            btnNavTeamPlayer.TextAlign = ContentAlignment.MiddleLeft;
            btnNavTeamPlayer.UseMnemonic = false;
            btnNavTeamPlayer.UseVisualStyleBackColor = false;
            btnNavTeamPlayer.Click += btnNavTeamPlayer_Click;

            // btnNavMatch
            btnNavMatch.BackColor = Color.FromArgb(18, 18, 24);
            btnNavMatch.Cursor = Cursors.Hand;
            btnNavMatch.Dock = DockStyle.Top;
            btnNavMatch.FlatAppearance.BorderSize = 0;
            btnNavMatch.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnNavMatch.FlatStyle = FlatStyle.Flat;
            btnNavMatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnNavMatch.ForeColor = Color.FromArgb(156, 163, 175);
            btnNavMatch.Location = new Point(0, 206);
            btnNavMatch.Name = "btnNavMatch";
            btnNavMatch.Padding = new Padding(18, 0, 0, 0);
            btnNavMatch.Size = new Size(241, 44);
            btnNavMatch.TabIndex = 4;
            btnNavMatch.Text = "Lịch thi đấu & Kết quả";
            btnNavMatch.TextAlign = ContentAlignment.MiddleLeft;
            btnNavMatch.UseMnemonic = false;
            btnNavMatch.UseVisualStyleBackColor = false;
            btnNavMatch.Click += btnNavMatch_Click;

            // btnNavRanking
            btnNavRanking.BackColor = Color.FromArgb(18, 18, 24);
            btnNavRanking.Cursor = Cursors.Hand;
            btnNavRanking.Dock = DockStyle.Top;
            btnNavRanking.FlatAppearance.BorderSize = 0;
            btnNavRanking.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnNavRanking.FlatStyle = FlatStyle.Flat;
            btnNavRanking.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnNavRanking.ForeColor = Color.FromArgb(156, 163, 175);
            btnNavRanking.Location = new Point(0, 250);
            btnNavRanking.Name = "btnNavRanking";
            btnNavRanking.Padding = new Padding(18, 0, 0, 0);
            btnNavRanking.Size = new Size(241, 44);
            btnNavRanking.TabIndex = 5;
            btnNavRanking.Text = "Bảng xếp hạng & Thống kê";
            btnNavRanking.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRanking.UseMnemonic = false;
            btnNavRanking.UseVisualStyleBackColor = false;
            btnNavRanking.Click += btnNavRanking_Click;

            // pnlSidebarDivider
            pnlSidebarDivider.BackColor = Color.FromArgb(42, 42, 53);
            pnlSidebarDivider.Dock = DockStyle.Top;
            pnlSidebarDivider.Location = new Point(0, 294);
            pnlSidebarDivider.Name = "pnlSidebarDivider";
            pnlSidebarDivider.Size = new Size(241, 1);
            pnlSidebarDivider.TabIndex = 6;

            // lblToolSection
            lblToolSection.Dock = DockStyle.Top;
            lblToolSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblToolSection.ForeColor = Color.FromArgb(107, 114, 128);
            lblToolSection.Location = new Point(0, 295);
            lblToolSection.Name = "lblToolSection";
            lblToolSection.Padding = new Padding(18, 14, 0, 4);
            lblToolSection.Size = new Size(241, 34);
            lblToolSection.TabIndex = 7;
            lblToolSection.Text = "TIỆN ÍCH & DỮ LIỆU";
            lblToolSection.UseMnemonic = false;

            // btnQuickRefresh
            btnQuickRefresh.BackColor = Color.FromArgb(18, 18, 24);
            btnQuickRefresh.Cursor = Cursors.Hand;
            btnQuickRefresh.Dock = DockStyle.Top;
            btnQuickRefresh.FlatAppearance.BorderSize = 0;
            btnQuickRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnQuickRefresh.FlatStyle = FlatStyle.Flat;
            btnQuickRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnQuickRefresh.ForeColor = Color.FromArgb(156, 163, 175);
            btnQuickRefresh.Location = new Point(0, 329);
            btnQuickRefresh.Name = "btnQuickRefresh";
            btnQuickRefresh.Padding = new Padding(18, 0, 0, 0);
            btnQuickRefresh.Size = new Size(241, 40);
            btnQuickRefresh.TabIndex = 8;
            btnQuickRefresh.Text = "Làm mới dữ liệu";
            btnQuickRefresh.TextAlign = ContentAlignment.MiddleLeft;
            btnQuickRefresh.UseMnemonic = false;
            btnQuickRefresh.UseVisualStyleBackColor = false;
            btnQuickRefresh.Click += btnQuickRefresh_Click;

            // btnSeedSample
            btnSeedSample.BackColor = Color.FromArgb(18, 18, 24);
            btnSeedSample.Cursor = Cursors.Hand;
            btnSeedSample.Dock = DockStyle.Top;
            btnSeedSample.FlatAppearance.BorderSize = 0;
            btnSeedSample.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnSeedSample.FlatStyle = FlatStyle.Flat;
            btnSeedSample.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnSeedSample.ForeColor = Color.FromArgb(156, 163, 175);
            btnSeedSample.Location = new Point(0, 369);
            btnSeedSample.Name = "btnSeedSample";
            btnSeedSample.Padding = new Padding(18, 0, 0, 0);
            btnSeedSample.Size = new Size(241, 40);
            btnSeedSample.TabIndex = 9;
            btnSeedSample.Text = "Nạp lại dữ liệu mẫu";
            btnSeedSample.TextAlign = ContentAlignment.MiddleLeft;
            btnSeedSample.UseMnemonic = false;
            btnSeedSample.UseVisualStyleBackColor = false;
            btnSeedSample.Click += btnSeedSample_Click;

            // btnAbout
            btnAbout.BackColor = Color.FromArgb(18, 18, 24);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.Dock = DockStyle.Top;
            btnAbout.FlatAppearance.BorderSize = 0;
            btnAbout.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 30, 40);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnAbout.ForeColor = Color.FromArgb(156, 163, 175);
            btnAbout.Location = new Point(0, 409);
            btnAbout.Name = "btnAbout";
            btnAbout.Padding = new Padding(18, 0, 0, 0);
            btnAbout.Size = new Size(241, 40);
            btnAbout.TabIndex = 10;
            btnAbout.Text = "Thông tin ứng dụng";
            btnAbout.TextAlign = ContentAlignment.MiddleLeft;
            btnAbout.UseMnemonic = false;
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += btnAbout_Click;

            // pnlSidebarFooter
            pnlSidebarFooter.BackColor = Color.FromArgb(14, 14, 20);
            pnlSidebarFooter.Controls.Add(lblStudentInfo);
            pnlSidebarFooter.Controls.Add(pnlSidebarFooterTopBorder);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(0, 598);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Size = new Size(241, 82);
            pnlSidebarFooter.TabIndex = 11;

            pnlSidebarFooterTopBorder.BackColor = Color.FromArgb(42, 42, 53);
            pnlSidebarFooterTopBorder.Dock = DockStyle.Top;
            pnlSidebarFooterTopBorder.Location = new Point(0, 0);
            pnlSidebarFooterTopBorder.Name = "pnlSidebarFooterTopBorder";
            pnlSidebarFooterTopBorder.Size = new Size(241, 1);
            pnlSidebarFooterTopBorder.TabIndex = 1;

            lblStudentInfo.Dock = DockStyle.Fill;
            lblStudentInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblStudentInfo.ForeColor = Color.FromArgb(156, 163, 175);
            lblStudentInfo.Location = new Point(0, 1);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Padding = new Padding(18, 8, 12, 8);
            lblStudentInfo.Size = new Size(241, 81);
            lblStudentInfo.TabIndex = 0;
            lblStudentInfo.Text = "Mùa giải 2026 • SQLite EF Core\r\nSV: Cao Nguyễn Gia Huy\r\nMSSV: 6551071035";
            lblStudentInfo.TextAlign = ContentAlignment.MiddleLeft;

            // pnlRight
            pnlRight.BackColor = Color.FromArgb(11, 11, 15);
            pnlRight.Controls.Add(pnlContent);
            pnlRight.Controls.Add(statusStripMain);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(242, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(918, 680);
            pnlRight.TabIndex = 1;

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(18, 18, 24);
            pnlHeader.Controls.Add(lblHeaderDate);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(pnlHeaderBorder);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(918, 58);
            pnlHeader.TabIndex = 0;

            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblPageTitle.Location = new Point(18, 16);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(197, 25);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "TỔNG QUAN GIẢI ĐẤU";
            lblPageTitle.UseMnemonic = false;

            lblHeaderDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHeaderDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblHeaderDate.ForeColor = Color.FromArgb(156, 163, 175);
            lblHeaderDate.Location = new Point(638, 18);
            lblHeaderDate.Name = "lblHeaderDate";
            lblHeaderDate.Size = new Size(260, 22);
            lblHeaderDate.TabIndex = 1;
            lblHeaderDate.Text = "Hôm nay";
            lblHeaderDate.TextAlign = ContentAlignment.MiddleRight;

            pnlHeaderBorder.BackColor = Color.FromArgb(42, 42, 53);
            pnlHeaderBorder.Dock = DockStyle.Bottom;
            pnlHeaderBorder.Location = new Point(0, 57);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(918, 1);
            pnlHeaderBorder.TabIndex = 2;

            // statusStripMain
            statusStripMain.BackColor = Color.FromArgb(18, 18, 24);
            statusStripMain.Items.AddRange([lblStatusDot, lblStatusDb, lblStatusSpacer, lblStatusSummary]);
            statusStripMain.Location = new Point(0, 654);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Padding = new Padding(12, 0, 14, 0);
            statusStripMain.Size = new Size(918, 26);
            statusStripMain.SizingGrip = false;
            statusStripMain.TabIndex = 2;

            lblStatusDot.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStatusDot.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatusDot.Margin = new Padding(0, 3, 2, 2);
            lblStatusDot.Name = "lblStatusDot";
            lblStatusDot.Size = new Size(14, 21);
            lblStatusDot.Text = "●";

            lblStatusDb.Font = new Font("Segoe UI", 8.5F);
            lblStatusDb.ForeColor = Color.FromArgb(156, 163, 175);
            lblStatusDb.Margin = new Padding(0, 3, 0, 2);
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(210, 21);
            lblStatusDb.Text = "SQLite (qlesport.db) — Đã kết nối";

            lblStatusSpacer.Name = "lblStatusSpacer";
            lblStatusSpacer.Size = new Size(430, 21);
            lblStatusSpacer.Spring = true;

            lblStatusSummary.Font = new Font("Segoe UI", 8.5F);
            lblStatusSummary.ForeColor = Color.FromArgb(156, 163, 175);
            lblStatusSummary.Name = "lblStatusSummary";
            lblStatusSummary.Size = new Size(240, 21);
            lblStatusSummary.Text = "Đội: 0 | Tuyển thủ: 0 | Trận đấu: 0";

            // pnlContent (Main Canvas #0B0B0F)
            pnlContent.BackColor = Color.FromArgb(11, 11, 15);
            pnlContent.Controls.Add(pnlDashboard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 58);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(16);
            pnlContent.Size = new Size(918, 596);
            pnlContent.TabIndex = 1;

            // pnlDashboard
            pnlDashboard.BackColor = Color.FromArgb(11, 11, 15);
            pnlDashboard.Controls.Add(tlpDashboardBody);
            pnlDashboard.Controls.Add(tlpDashboardBottom);
            pnlDashboard.Controls.Add(tlpStats);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(16, 16);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(886, 564);
            pnlDashboard.TabIndex = 0;

            // tlpStats (4 EsportKpiCard columns)
            tlpStats.BackColor = Color.FromArgb(11, 11, 15);
            tlpStats.ColumnCount = 4;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.Controls.Add(kpiTeams, 0, 0);
            tlpStats.Controls.Add(kpiPlayers, 1, 0);
            tlpStats.Controls.Add(kpiMatches, 2, 0);
            tlpStats.Controls.Add(kpiFinished, 3, 0);
            tlpStats.Dock = DockStyle.Top;
            tlpStats.Location = new Point(0, 0);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.Size = new Size(886, 120);
            tlpStats.TabIndex = 0;

            kpiTeams.Dock = DockStyle.Fill;
            kpiTeams.IconGlyph = "shield";
            kpiTeams.Location = new Point(0, 0);
            kpiTeams.Margin = new Padding(0, 0, 12, 12);
            kpiTeams.Name = "kpiTeams";
            kpiTeams.Size = new Size(209, 108);
            kpiTeams.Subtitle = "0 KHU VỰC THAM GIA";
            kpiTeams.TabIndex = 0;
            kpiTeams.Title = "TỔNG ĐỘI TUYỂN";
            kpiTeams.Value = "0";
            kpiTeams.Click += btnNavTeamPlayer_Click;

            kpiPlayers.Dock = DockStyle.Fill;
            kpiPlayers.IconGlyph = "players";
            kpiPlayers.Location = new Point(221, 0);
            kpiPlayers.Margin = new Padding(0, 0, 12, 12);
            kpiPlayers.Name = "kpiPlayers";
            kpiPlayers.Size = new Size(209, 108);
            kpiPlayers.Subtitle = "TB 0.0 TUYỂN THỦ / ĐỘI";
            kpiPlayers.TabIndex = 1;
            kpiPlayers.Title = "TỔNG TUYỂN THỦ";
            kpiPlayers.Value = "0";
            kpiPlayers.Click += btnNavTeamPlayer_Click;

            kpiMatches.Dock = DockStyle.Fill;
            kpiMatches.IconGlyph = "match";
            kpiMatches.LiveHighlightText = "● 0 ĐANG ĐẤU";
            kpiMatches.Location = new Point(442, 0);
            kpiMatches.Margin = new Padding(0, 0, 12, 12);
            kpiMatches.Name = "kpiMatches";
            kpiMatches.Size = new Size(209, 108);
            kpiMatches.Subtitle = "• 0 SẮP ĐẤU";
            kpiMatches.TabIndex = 2;
            kpiMatches.Title = "TỔNG TRẬN ĐẤU";
            kpiMatches.Value = "0";
            kpiMatches.Click += btnNavMatch_Click;

            kpiFinished.Dock = DockStyle.Fill;
            kpiFinished.IconGlyph = "trophy";
            kpiFinished.Location = new Point(663, 0);
            kpiFinished.Margin = new Padding(0, 0, 0, 12);
            kpiFinished.Name = "kpiFinished";
            kpiFinished.ProgressValue = 0F;
            kpiFinished.ShowProgressBar = true;
            kpiFinished.Size = new Size(223, 108);
            kpiFinished.Subtitle = "0% TIẾN ĐỘ GIẢI ĐẤU";
            kpiFinished.TabIndex = 3;
            kpiFinished.Title = "TRẬN ĐÃ KẾT THÚC";
            kpiFinished.Value = "0";
            kpiFinished.Click += btnNavRanking_Click;

            // tlpDashboardBottom (Bottom Hero Card + Role Chart)
            tlpDashboardBottom.BackColor = Color.FromArgb(11, 11, 15);
            tlpDashboardBottom.ColumnCount = 2;
            tlpDashboardBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpDashboardBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpDashboardBottom.Controls.Add(pnlSpotlight, 0, 0);
            tlpDashboardBottom.Controls.Add(pnlRoleChartCard, 1, 0);
            tlpDashboardBottom.Dock = DockStyle.Bottom;
            tlpDashboardBottom.Location = new Point(0, 404);
            tlpDashboardBottom.Name = "tlpDashboardBottom";
            tlpDashboardBottom.Padding = new Padding(0, 12, 0, 0);
            tlpDashboardBottom.RowCount = 1;
            tlpDashboardBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboardBottom.Size = new Size(886, 160);
            tlpDashboardBottom.TabIndex = 2;

            // pnlSpotlight (Hero Card)
            pnlSpotlight.BackColor = Color.FromArgb(22, 17, 20);
            pnlSpotlight.Controls.Add(btnSpotlightAction);
            pnlSpotlight.Controls.Add(lblSpotlightMeta);
            pnlSpotlight.Controls.Add(lblSpotlightMatchup);
            pnlSpotlight.Controls.Add(lblSpotlightBadge);
            pnlSpotlight.Dock = DockStyle.Fill;
            pnlSpotlight.Location = new Point(0, 12);
            pnlSpotlight.Margin = new Padding(0, 0, 12, 0);
            pnlSpotlight.Name = "pnlSpotlight";
            pnlSpotlight.Padding = new Padding(18, 14, 18, 14);
            pnlSpotlight.Size = new Size(501, 148);
            pnlSpotlight.TabIndex = 0;

            lblSpotlightBadge.AutoSize = true;
            lblSpotlightBadge.BackColor = Color.Transparent;
            lblSpotlightBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSpotlightBadge.ForeColor = Color.FromArgb(255, 42, 59);
            lblSpotlightBadge.Location = new Point(18, 14);
            lblSpotlightBadge.Name = "lblSpotlightBadge";
            lblSpotlightBadge.Size = new Size(165, 15);
            lblSpotlightBadge.TabIndex = 0;
            lblSpotlightBadge.Text = "● ĐANG DIỄN RA TRỰC TIẾP";

            lblSpotlightMatchup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSpotlightMatchup.BackColor = Color.Transparent;
            lblSpotlightMatchup.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblSpotlightMatchup.ForeColor = Color.FromArgb(248, 249, 250);
            lblSpotlightMatchup.Location = new Point(17, 40);
            lblSpotlightMatchup.Name = "lblSpotlightMatchup";
            lblSpotlightMatchup.Size = new Size(466, 36);
            lblSpotlightMatchup.TabIndex = 1;
            lblSpotlightMatchup.Text = "Chưa có lịch thi đấu";

            lblSpotlightMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSpotlightMeta.BackColor = Color.Transparent;
            lblSpotlightMeta.Font = new Font("Segoe UI", 9F);
            lblSpotlightMeta.ForeColor = Color.FromArgb(156, 163, 175);
            lblSpotlightMeta.Location = new Point(18, 82);
            lblSpotlightMeta.Name = "lblSpotlightMeta";
            lblSpotlightMeta.Size = new Size(310, 22);
            lblSpotlightMeta.TabIndex = 2;
            lblSpotlightMeta.Text = "Hãy lập lịch thi đấu ở mục Lịch thi đấu & Kết quả";

            btnSpotlightAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSpotlightAction.BackColor = Color.FromArgb(229, 9, 20);
            btnSpotlightAction.Cursor = Cursors.Hand;
            btnSpotlightAction.FlatAppearance.BorderSize = 0;
            btnSpotlightAction.FlatStyle = FlatStyle.Flat;
            btnSpotlightAction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSpotlightAction.ForeColor = Color.White;
            btnSpotlightAction.Location = new Point(333, 102);
            btnSpotlightAction.Name = "btnSpotlightAction";
            btnSpotlightAction.Size = new Size(150, 32);
            btnSpotlightAction.TabIndex = 3;
            btnSpotlightAction.Text = "Cập nhật tỉ số →";
            btnSpotlightAction.UseVisualStyleBackColor = false;
            btnSpotlightAction.Click += btnNavMatch_Click;

            // pnlRoleChartCard
            pnlRoleChartCard.BackColor = Color.FromArgb(24, 24, 32);
            pnlRoleChartCard.Controls.Add(pnlRoleChart);
            pnlRoleChartCard.Controls.Add(lblRoleChartTitle);
            pnlRoleChartCard.Dock = DockStyle.Fill;
            pnlRoleChartCard.Location = new Point(513, 12);
            pnlRoleChartCard.Margin = new Padding(0);
            pnlRoleChartCard.Name = "pnlRoleChartCard";
            pnlRoleChartCard.Padding = new Padding(16, 12, 16, 10);
            pnlRoleChartCard.Size = new Size(373, 148);
            pnlRoleChartCard.TabIndex = 1;

            lblRoleChartTitle.Dock = DockStyle.Top;
            lblRoleChartTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRoleChartTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblRoleChartTitle.Location = new Point(16, 12);
            lblRoleChartTitle.Name = "lblRoleChartTitle";
            lblRoleChartTitle.Size = new Size(341, 24);
            lblRoleChartTitle.TabIndex = 0;
            lblRoleChartTitle.Text = "PHÂN BỔ TUYỂN THỦ THEO VỊ TRÍ";

            pnlRoleChart.BackColor = Color.FromArgb(24, 24, 32);
            pnlRoleChart.Dock = DockStyle.Fill;
            pnlRoleChart.Location = new Point(16, 36);
            pnlRoleChart.Name = "pnlRoleChart";
            pnlRoleChart.Size = new Size(341, 102);
            pnlRoleChart.TabIndex = 1;
            pnlRoleChart.Paint += pnlRoleChart_Paint;

            // tlpDashboardBody (Middle Fill)
            tlpDashboardBody.BackColor = Color.FromArgb(11, 11, 15);
            tlpDashboardBody.ColumnCount = 2;
            tlpDashboardBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpDashboardBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpDashboardBody.Controls.Add(pnlRecentMatches, 0, 0);
            tlpDashboardBody.Controls.Add(pnlTopTeams, 1, 0);
            tlpDashboardBody.Dock = DockStyle.Fill;
            tlpDashboardBody.Location = new Point(0, 120);
            tlpDashboardBody.Name = "tlpDashboardBody";
            tlpDashboardBody.RowCount = 1;
            tlpDashboardBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboardBody.Size = new Size(886, 284);
            tlpDashboardBody.TabIndex = 1;

            // pnlRecentMatches
            pnlRecentMatches.BackColor = Color.FromArgb(24, 24, 32);
            pnlRecentMatches.Controls.Add(dgvRecentMatches);
            pnlRecentMatches.Controls.Add(pnlRecentHeader);
            pnlRecentMatches.Dock = DockStyle.Fill;
            pnlRecentMatches.Location = new Point(0, 0);
            pnlRecentMatches.Margin = new Padding(0, 0, 12, 0);
            pnlRecentMatches.Name = "pnlRecentMatches";
            pnlRecentMatches.Padding = new Padding(14);
            pnlRecentMatches.Size = new Size(501, 284);
            pnlRecentMatches.TabIndex = 0;

            pnlRecentHeader.BackColor = Color.FromArgb(24, 24, 32);
            pnlRecentHeader.Controls.Add(btnManageMatches);
            pnlRecentHeader.Controls.Add(lblRecentTitle);
            pnlRecentHeader.Dock = DockStyle.Top;
            pnlRecentHeader.Location = new Point(14, 14);
            pnlRecentHeader.Name = "pnlRecentHeader";
            pnlRecentHeader.Size = new Size(473, 38);
            pnlRecentHeader.TabIndex = 0;

            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblRecentTitle.Location = new Point(0, 7);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(219, 19);
            lblRecentTitle.TabIndex = 0;
            lblRecentTitle.Text = "LỊCH THI ĐẤU & KẾT QUẢ GẦN ĐÂY";
            lblRecentTitle.UseMnemonic = false;

            btnManageMatches.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManageMatches.Location = new Point(371, 3);
            btnManageMatches.Name = "btnManageMatches";
            btnManageMatches.Size = new Size(102, 28);
            btnManageMatches.TabIndex = 1;
            btnManageMatches.Text = "Quản lý →";
            btnManageMatches.Click += btnNavMatch_Click;

            dgvRecentMatches.Dock = DockStyle.Fill;
            dgvRecentMatches.Location = new Point(14, 52);
            dgvRecentMatches.Name = "dgvRecentMatches";
            dgvRecentMatches.Size = new Size(473, 218);
            dgvRecentMatches.TabIndex = 1;
            dgvRecentMatches.CellFormatting += dgvRecentMatches_CellFormatting;

            // pnlTopTeams
            pnlTopTeams.BackColor = Color.FromArgb(24, 24, 32);
            pnlTopTeams.Controls.Add(dgvTopTeams);
            pnlTopTeams.Controls.Add(pnlTopTeamsHeader);
            pnlTopTeams.Dock = DockStyle.Fill;
            pnlTopTeams.Location = new Point(513, 0);
            pnlTopTeams.Margin = new Padding(0);
            pnlTopTeams.Name = "pnlTopTeams";
            pnlTopTeams.Padding = new Padding(14);
            pnlTopTeams.Size = new Size(373, 284);
            pnlTopTeams.TabIndex = 1;

            pnlTopTeamsHeader.BackColor = Color.FromArgb(24, 24, 32);
            pnlTopTeamsHeader.Controls.Add(btnViewFullRanking);
            pnlTopTeamsHeader.Controls.Add(lblTopTeamsTitle);
            pnlTopTeamsHeader.Dock = DockStyle.Top;
            pnlTopTeamsHeader.Location = new Point(14, 14);
            pnlTopTeamsHeader.Name = "pnlTopTeamsHeader";
            pnlTopTeamsHeader.Size = new Size(345, 38);
            pnlTopTeamsHeader.TabIndex = 0;

            lblTopTeamsTitle.AutoSize = true;
            lblTopTeamsTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTopTeamsTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblTopTeamsTitle.Location = new Point(0, 7);
            lblTopTeamsTitle.Name = "lblTopTeamsTitle";
            lblTopTeamsTitle.Size = new Size(165, 19);
            lblTopTeamsTitle.TabIndex = 0;
            lblTopTeamsTitle.Text = "BẢNG XẾP HẠNG NHANH";

            btnViewFullRanking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewFullRanking.Location = new Point(243, 3);
            btnViewFullRanking.Name = "btnViewFullRanking";
            btnViewFullRanking.Size = new Size(102, 28);
            btnViewFullRanking.TabIndex = 1;
            btnViewFullRanking.Text = "Chi tiết →";
            btnViewFullRanking.Click += btnNavRanking_Click;

            dgvTopTeams.Dock = DockStyle.Fill;
            dgvTopTeams.Location = new Point(14, 52);
            dgvTopTeams.Name = "dgvTopTeams";
            dgvTopTeams.Size = new Size(345, 218);
            dgvTopTeams.TabIndex = 1;
            dgvTopTeams.CellFormatting += dgvTopTeams_CellFormatting;

            // FrmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 11, 15);
            ClientSize = new Size(1160, 680);
            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            ForeColor = Color.FromArgb(245, 245, 247);
            MinimumSize = new Size(980, 600);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Esport Gaming - Hệ thống Quản lý Giải đấu Esport";
            Load += FrmMain_Load;

            pnlSidebar.ResumeLayout(false);
            pnlSidebarFooter.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).EndInit();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            tlpDashboardBody.ResumeLayout(false);
            pnlTopTeams.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopTeams).EndInit();
            pnlTopTeamsHeader.ResumeLayout(false);
            pnlTopTeamsHeader.PerformLayout();
            pnlRecentMatches.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentMatches).EndInit();
            pnlRecentHeader.ResumeLayout(false);
            pnlRecentHeader.PerformLayout();
            tlpDashboardBottom.ResumeLayout(false);
            pnlRoleChartCard.ResumeLayout(false);
            pnlSpotlight.ResumeLayout(false);
            pnlSpotlight.PerformLayout();
            tlpStats.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar = null!;
        private Panel pnlSidebarRightBorder = null!;
        private Panel pnlBrand = null!;
        private PictureBox picBrandLogo = null!;
        private Panel pnlBrandBottomBorder = null!;
        private Label lblAppLogo = null!;
        private Label lblAppSub = null!;
        private Label lblNavSection = null!;
        private Button btnNavDashboard = null!;
        private Button btnNavTeamPlayer = null!;
        private Button btnNavMatch = null!;
        private Button btnNavRanking = null!;
        private Panel pnlSidebarDivider = null!;
        private Label lblToolSection = null!;
        private Button btnQuickRefresh = null!;
        private Button btnSeedSample = null!;
        private Button btnAbout = null!;
        private Panel pnlSidebarFooter = null!;
        private Panel pnlSidebarFooterTopBorder = null!;
        private Label lblStudentInfo = null!;
        private Panel pnlRight = null!;
        private Panel pnlHeader = null!;
        private Label lblPageTitle = null!;
        private Label lblHeaderDate = null!;
        private Panel pnlHeaderBorder = null!;
        private StatusStrip statusStripMain = null!;
        private ToolStripStatusLabel lblStatusDot = null!;
        private ToolStripStatusLabel lblStatusDb = null!;
        private ToolStripStatusLabel lblStatusSpacer = null!;
        private ToolStripStatusLabel lblStatusSummary = null!;
        private Panel pnlContent = null!;
        private Panel pnlDashboard = null!;
        private TableLayoutPanel tlpStats = null!;
        private EsportKpiCard kpiTeams = null!;
        private EsportKpiCard kpiPlayers = null!;
        private EsportKpiCard kpiMatches = null!;
        private EsportKpiCard kpiFinished = null!;
        private TableLayoutPanel tlpDashboardBody = null!;
        private Panel pnlRecentMatches = null!;
        private Panel pnlRecentHeader = null!;
        private Label lblRecentTitle = null!;
        private Button btnManageMatches = null!;
        private DataGridView dgvRecentMatches = null!;
        private Panel pnlTopTeams = null!;
        private Panel pnlTopTeamsHeader = null!;
        private Label lblTopTeamsTitle = null!;
        private Button btnViewFullRanking = null!;
        private DataGridView dgvTopTeams = null!;
        private TableLayoutPanel tlpDashboardBottom = null!;
        private Panel pnlSpotlight = null!;
        private Label lblSpotlightBadge = null!;
        private Label lblSpotlightMatchup = null!;
        private Label lblSpotlightMeta = null!;
        private Button btnSpotlightAction = null!;
        private Panel pnlRoleChartCard = null!;
        private Label lblRoleChartTitle = null!;
        private Panel pnlRoleChart = null!;
    }
}
