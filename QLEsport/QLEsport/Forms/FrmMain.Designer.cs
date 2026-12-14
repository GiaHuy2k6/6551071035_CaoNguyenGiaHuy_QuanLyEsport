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
            pnlSidebarFooter = new Panel();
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
            lblAppSub = new Label();
            lblAppLogo = new Label();
            pnlRight = new Panel();
            statusStripMain = new StatusStrip();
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
            pnlCardFinished = new Panel();
            lblStatFinishedSub = new Label();
            lblStatFinishedValue = new Label();
            lblStatFinishedTitle = new Label();
            pnlAccentFinished = new Panel();
            pnlCardMatches = new Panel();
            lblStatMatchesSub = new Label();
            lblStatMatchesValue = new Label();
            lblStatMatchesTitle = new Label();
            pnlAccentMatches = new Panel();
            pnlCardPlayers = new Panel();
            lblStatPlayersSub = new Label();
            lblStatPlayersValue = new Label();
            lblStatPlayersTitle = new Label();
            pnlAccentPlayers = new Panel();
            pnlCardTeams = new Panel();
            lblStatTeamsSub = new Label();
            lblStatTeamsValue = new Label();
            lblStatTeamsTitle = new Label();
            pnlAccentTeams = new Panel();
            pnlHeader = new Panel();
            lblHeaderDate = new Label();
            lblPageTitle = new Label();
            pnlHeaderBorder = new Panel();

            pnlSidebar.SuspendLayout();
            pnlSidebarFooter.SuspendLayout();
            pnlBrand.SuspendLayout();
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
            pnlCardFinished.SuspendLayout();
            pnlCardMatches.SuspendLayout();
            pnlCardPlayers.SuspendLayout();
            pnlCardTeams.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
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
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(242, 740);
            pnlSidebar.TabIndex = 0;

            // pnlBrand
            pnlBrand.BackColor = Color.FromArgb(15, 23, 42);
            pnlBrand.Controls.Add(lblAppSub);
            pnlBrand.Controls.Add(lblAppLogo);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Padding = new Padding(18, 16, 12, 12);
            pnlBrand.Size = new Size(242, 82);
            pnlBrand.TabIndex = 0;

            lblAppLogo.AutoSize = true;
            lblAppLogo.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblAppLogo.ForeColor = Color.White;
            lblAppLogo.Location = new Point(18, 14);
            lblAppLogo.Name = "lblAppLogo";
            lblAppLogo.Size = new Size(165, 30);
            lblAppLogo.TabIndex = 0;
            lblAppLogo.Text = "Esport Gaming";

            lblAppSub.AutoSize = true;
            lblAppSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblAppSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblAppSub.Location = new Point(20, 48);
            lblAppSub.Name = "lblAppSub";
            lblAppSub.Size = new Size(146, 15);
            lblAppSub.TabIndex = 1;
            lblAppSub.Text = "Quản lý Giải đấu Esport";

            // lblNavSection
            lblNavSection.Dock = DockStyle.Top;
            lblNavSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblNavSection.ForeColor = Color.FromArgb(100, 116, 139);
            lblNavSection.Location = new Point(0, 82);
            lblNavSection.Name = "lblNavSection";
            lblNavSection.Padding = new Padding(20, 14, 0, 4);
            lblNavSection.Size = new Size(242, 34);
            lblNavSection.TabIndex = 1;
            lblNavSection.Text = "ĐIỀU HƯỚNG CHÍNH";

            // btnNavDashboard
            btnNavDashboard.BackColor = Color.FromArgb(79, 70, 229);
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.Dock = DockStyle.Top;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.Location = new Point(0, 116);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(18, 0, 0, 0);
            btnNavDashboard.Size = new Size(242, 46);
            btnNavDashboard.TabIndex = 2;
            btnNavDashboard.Text = "Tổng quan giải đấu";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNavDashboard.UseMnemonic = false;
            btnNavDashboard.UseVisualStyleBackColor = false;
            btnNavDashboard.Click += btnNavDashboard_Click;

            // btnNavTeamPlayer
            btnNavTeamPlayer.BackColor = Color.FromArgb(30, 41, 59);
            btnNavTeamPlayer.Cursor = Cursors.Hand;
            btnNavTeamPlayer.Dock = DockStyle.Top;
            btnNavTeamPlayer.FlatAppearance.BorderSize = 0;
            btnNavTeamPlayer.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnNavTeamPlayer.FlatStyle = FlatStyle.Flat;
            btnNavTeamPlayer.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnNavTeamPlayer.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavTeamPlayer.Location = new Point(0, 162);
            btnNavTeamPlayer.Name = "btnNavTeamPlayer";
            btnNavTeamPlayer.Padding = new Padding(18, 0, 0, 0);
            btnNavTeamPlayer.Size = new Size(242, 46);
            btnNavTeamPlayer.TabIndex = 3;
            btnNavTeamPlayer.Text = "Đội tuyển & Tuyển thủ";
            btnNavTeamPlayer.TextAlign = ContentAlignment.MiddleLeft;
            btnNavTeamPlayer.UseMnemonic = false;
            btnNavTeamPlayer.UseVisualStyleBackColor = false;
            btnNavTeamPlayer.Click += btnNavTeamPlayer_Click;

            // btnNavMatch
            btnNavMatch.BackColor = Color.FromArgb(30, 41, 59);
            btnNavMatch.Cursor = Cursors.Hand;
            btnNavMatch.Dock = DockStyle.Top;
            btnNavMatch.FlatAppearance.BorderSize = 0;
            btnNavMatch.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnNavMatch.FlatStyle = FlatStyle.Flat;
            btnNavMatch.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnNavMatch.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavMatch.Location = new Point(0, 208);
            btnNavMatch.Name = "btnNavMatch";
            btnNavMatch.Padding = new Padding(18, 0, 0, 0);
            btnNavMatch.Size = new Size(242, 46);
            btnNavMatch.TabIndex = 4;
            btnNavMatch.Text = "Lịch thi đấu & Kết quả";
            btnNavMatch.TextAlign = ContentAlignment.MiddleLeft;
            btnNavMatch.UseMnemonic = false;
            btnNavMatch.UseVisualStyleBackColor = false;
            btnNavMatch.Click += btnNavMatch_Click;

            // btnNavRanking
            btnNavRanking.BackColor = Color.FromArgb(30, 41, 59);
            btnNavRanking.Cursor = Cursors.Hand;
            btnNavRanking.Dock = DockStyle.Top;
            btnNavRanking.FlatAppearance.BorderSize = 0;
            btnNavRanking.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnNavRanking.FlatStyle = FlatStyle.Flat;
            btnNavRanking.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnNavRanking.ForeColor = Color.FromArgb(203, 213, 225);
            btnNavRanking.Location = new Point(0, 254);
            btnNavRanking.Name = "btnNavRanking";
            btnNavRanking.Padding = new Padding(18, 0, 0, 0);
            btnNavRanking.Size = new Size(242, 46);
            btnNavRanking.TabIndex = 5;
            btnNavRanking.Text = "Bảng xếp hạng & Thống kê";
            btnNavRanking.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRanking.UseMnemonic = false;
            btnNavRanking.UseVisualStyleBackColor = false;
            btnNavRanking.Click += btnNavRanking_Click;

            // pnlSidebarDivider
            pnlSidebarDivider.BackColor = Color.FromArgb(51, 65, 85);
            pnlSidebarDivider.Dock = DockStyle.Top;
            pnlSidebarDivider.Location = new Point(0, 300);
            pnlSidebarDivider.Name = "pnlSidebarDivider";
            pnlSidebarDivider.Size = new Size(242, 1);
            pnlSidebarDivider.TabIndex = 6;

            // lblToolSection
            lblToolSection.Dock = DockStyle.Top;
            lblToolSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblToolSection.ForeColor = Color.FromArgb(100, 116, 139);
            lblToolSection.Location = new Point(0, 301);
            lblToolSection.Name = "lblToolSection";
            lblToolSection.Padding = new Padding(20, 16, 0, 4);
            lblToolSection.Size = new Size(242, 36);
            lblToolSection.TabIndex = 7;
            lblToolSection.Text = "TIỆN ÍCH & DỮ LIỆU";
            lblToolSection.UseMnemonic = false;

            // btnQuickRefresh
            btnQuickRefresh.BackColor = Color.FromArgb(30, 41, 59);
            btnQuickRefresh.Cursor = Cursors.Hand;
            btnQuickRefresh.Dock = DockStyle.Top;
            btnQuickRefresh.FlatAppearance.BorderSize = 0;
            btnQuickRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnQuickRefresh.FlatStyle = FlatStyle.Flat;
            btnQuickRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnQuickRefresh.ForeColor = Color.FromArgb(148, 163, 184);
            btnQuickRefresh.Location = new Point(0, 337);
            btnQuickRefresh.Name = "btnQuickRefresh";
            btnQuickRefresh.Padding = new Padding(18, 0, 0, 0);
            btnQuickRefresh.Size = new Size(242, 42);
            btnQuickRefresh.TabIndex = 8;
            btnQuickRefresh.Text = "Làm mới dữ liệu";
            btnQuickRefresh.TextAlign = ContentAlignment.MiddleLeft;
            btnQuickRefresh.UseMnemonic = false;
            btnQuickRefresh.UseVisualStyleBackColor = false;
            btnQuickRefresh.Click += btnQuickRefresh_Click;

            // btnSeedSample
            btnSeedSample.BackColor = Color.FromArgb(30, 41, 59);
            btnSeedSample.Cursor = Cursors.Hand;
            btnSeedSample.Dock = DockStyle.Top;
            btnSeedSample.FlatAppearance.BorderSize = 0;
            btnSeedSample.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnSeedSample.FlatStyle = FlatStyle.Flat;
            btnSeedSample.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnSeedSample.ForeColor = Color.FromArgb(148, 163, 184);
            btnSeedSample.Location = new Point(0, 379);
            btnSeedSample.Name = "btnSeedSample";
            btnSeedSample.Padding = new Padding(18, 0, 0, 0);
            btnSeedSample.Size = new Size(242, 42);
            btnSeedSample.TabIndex = 9;
            btnSeedSample.Text = "Nạp lại dữ liệu mẫu";
            btnSeedSample.TextAlign = ContentAlignment.MiddleLeft;
            btnSeedSample.UseMnemonic = false;
            btnSeedSample.UseVisualStyleBackColor = false;
            btnSeedSample.Click += btnSeedSample_Click;

            // btnAbout
            btnAbout.BackColor = Color.FromArgb(30, 41, 59);
            btnAbout.Cursor = Cursors.Hand;
            btnAbout.Dock = DockStyle.Top;
            btnAbout.FlatAppearance.BorderSize = 0;
            btnAbout.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btnAbout.ForeColor = Color.FromArgb(148, 163, 184);
            btnAbout.Location = new Point(0, 421);
            btnAbout.Name = "btnAbout";
            btnAbout.Padding = new Padding(18, 0, 0, 0);
            btnAbout.Size = new Size(242, 42);
            btnAbout.TabIndex = 10;
            btnAbout.Text = "Thông tin ứng dụng";
            btnAbout.TextAlign = ContentAlignment.MiddleLeft;
            btnAbout.UseMnemonic = false;
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += btnAbout_Click;

            // pnlSidebarFooter
            pnlSidebarFooter.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebarFooter.Controls.Add(lblStudentInfo);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(0, 656);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Padding = new Padding(18, 10, 12, 10);
            pnlSidebarFooter.Size = new Size(242, 84);
            pnlSidebarFooter.TabIndex = 11;

            lblStudentInfo.Dock = DockStyle.Fill;
            lblStudentInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblStudentInfo.ForeColor = Color.FromArgb(148, 163, 184);
            lblStudentInfo.Location = new Point(18, 10);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(212, 64);
            lblStudentInfo.TabIndex = 0;
            lblStudentInfo.Text = "Mùa giải 2026 • SQLite EF Core\r\nSV: Cao Nguyễn Gia Huy\r\nMSSV: 6551071035";
            lblStudentInfo.TextAlign = ContentAlignment.MiddleLeft;

            // pnlRight
            pnlRight.Controls.Add(pnlContent);
            pnlRight.Controls.Add(statusStripMain);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(242, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1038, 740);
            pnlRight.TabIndex = 1;

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHeaderDate);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(pnlHeaderBorder);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1038, 60);
            pnlHeader.TabIndex = 0;

            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location = new Point(20, 17);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(197, 25);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Tổng quan giải đấu";
            lblPageTitle.UseMnemonic = false;

            lblHeaderDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHeaderDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblHeaderDate.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderDate.Location = new Point(756, 20);
            lblHeaderDate.Name = "lblHeaderDate";
            lblHeaderDate.Size = new Size(260, 22);
            lblHeaderDate.TabIndex = 1;
            lblHeaderDate.Text = "Hôm nay";
            lblHeaderDate.TextAlign = ContentAlignment.MiddleRight;

            pnlHeaderBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderBorder.Dock = DockStyle.Bottom;
            pnlHeaderBorder.Location = new Point(0, 59);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(1038, 1);
            pnlHeaderBorder.TabIndex = 2;

            // statusStripMain
            statusStripMain.BackColor = Color.White;
            statusStripMain.Items.AddRange([lblStatusDb, lblStatusSpacer, lblStatusSummary]);
            statusStripMain.Location = new Point(0, 714);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Padding = new Padding(12, 0, 14, 0);
            statusStripMain.Size = new Size(1038, 26);
            statusStripMain.SizingGrip = false;
            statusStripMain.TabIndex = 2;

            lblStatusDb.Font = new Font("Segoe UI", 8.5F);
            lblStatusDb.ForeColor = Color.FromArgb(22, 163, 74);
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(220, 21);
            lblStatusDb.Text = "● SQLite (qlesport.db) — Đã kết nối";

            lblStatusSpacer.Name = "lblStatusSpacer";
            lblStatusSpacer.Size = new Size(550, 21);
            lblStatusSpacer.Spring = true;

            lblStatusSummary.Font = new Font("Segoe UI", 8.5F);
            lblStatusSummary.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatusSummary.Name = "lblStatusSummary";
            lblStatusSummary.Size = new Size(240, 21);
            lblStatusSummary.Text = "Đội: 0 | Tuyển thủ: 0 | Trận đấu: 0";

            // pnlContent
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Controls.Add(pnlDashboard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(16);
            pnlContent.Size = new Size(1038, 654);
            pnlContent.TabIndex = 1;

            // pnlDashboard
            pnlDashboard.Controls.Add(tlpDashboardBody);
            pnlDashboard.Controls.Add(tlpDashboardBottom);
            pnlDashboard.Controls.Add(tlpStats);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(16, 16);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(1006, 622);
            pnlDashboard.TabIndex = 0;

            // tlpStats (Top)
            tlpStats.ColumnCount = 4;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpStats.Controls.Add(pnlCardTeams, 0, 0);
            tlpStats.Controls.Add(pnlCardPlayers, 1, 0);
            tlpStats.Controls.Add(pnlCardMatches, 2, 0);
            tlpStats.Controls.Add(pnlCardFinished, 3, 0);
            tlpStats.Dock = DockStyle.Top;
            tlpStats.Location = new Point(0, 0);
            tlpStats.Name = "tlpStats";
            tlpStats.RowCount = 1;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.Size = new Size(1006, 114);
            tlpStats.TabIndex = 0;

            // pnlCardTeams
            pnlCardTeams.BackColor = Color.White;
            pnlCardTeams.Controls.Add(lblStatTeamsSub);
            pnlCardTeams.Controls.Add(lblStatTeamsValue);
            pnlCardTeams.Controls.Add(lblStatTeamsTitle);
            pnlCardTeams.Controls.Add(pnlAccentTeams);
            pnlCardTeams.Dock = DockStyle.Fill;
            pnlCardTeams.Location = new Point(0, 0);
            pnlCardTeams.Margin = new Padding(0, 0, 12, 12);
            pnlCardTeams.Name = "pnlCardTeams";
            pnlCardTeams.Size = new Size(239, 102);
            pnlCardTeams.TabIndex = 0;

            pnlAccentTeams.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccentTeams.Dock = DockStyle.Left;
            pnlAccentTeams.Location = new Point(0, 0);
            pnlAccentTeams.Name = "pnlAccentTeams";
            pnlAccentTeams.Size = new Size(5, 102);
            pnlAccentTeams.TabIndex = 0;

            lblStatTeamsTitle.AutoSize = true;
            lblStatTeamsTitle.Font = new Font("Segoe UI", 9.5F);
            lblStatTeamsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatTeamsTitle.Location = new Point(18, 12);
            lblStatTeamsTitle.Name = "lblStatTeamsTitle";
            lblStatTeamsTitle.Size = new Size(101, 17);
            lblStatTeamsTitle.TabIndex = 1;
            lblStatTeamsTitle.Text = "Tổng đội tuyển";

            lblStatTeamsValue.AutoSize = true;
            lblStatTeamsValue.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblStatTeamsValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatTeamsValue.Location = new Point(16, 32);
            lblStatTeamsValue.Name = "lblStatTeamsValue";
            lblStatTeamsValue.Size = new Size(34, 40);
            lblStatTeamsValue.TabIndex = 2;
            lblStatTeamsValue.Text = "0";

            lblStatTeamsSub.AutoSize = true;
            lblStatTeamsSub.Font = new Font("Segoe UI", 8.5F);
            lblStatTeamsSub.ForeColor = Color.FromArgb(79, 70, 229);
            lblStatTeamsSub.Location = new Point(18, 76);
            lblStatTeamsSub.Name = "lblStatTeamsSub";
            lblStatTeamsSub.Size = new Size(80, 15);
            lblStatTeamsSub.TabIndex = 3;
            lblStatTeamsSub.Text = "0 khu vực";

            // pnlCardPlayers
            pnlCardPlayers.BackColor = Color.White;
            pnlCardPlayers.Controls.Add(lblStatPlayersSub);
            pnlCardPlayers.Controls.Add(lblStatPlayersValue);
            pnlCardPlayers.Controls.Add(lblStatPlayersTitle);
            pnlCardPlayers.Controls.Add(pnlAccentPlayers);
            pnlCardPlayers.Dock = DockStyle.Fill;
            pnlCardPlayers.Location = new Point(251, 0);
            pnlCardPlayers.Margin = new Padding(0, 0, 12, 12);
            pnlCardPlayers.Name = "pnlCardPlayers";
            pnlCardPlayers.Size = new Size(239, 102);
            pnlCardPlayers.TabIndex = 1;

            pnlAccentPlayers.BackColor = Color.FromArgb(16, 185, 129);
            pnlAccentPlayers.Dock = DockStyle.Left;
            pnlAccentPlayers.Location = new Point(0, 0);
            pnlAccentPlayers.Name = "pnlAccentPlayers";
            pnlAccentPlayers.Size = new Size(5, 102);
            pnlAccentPlayers.TabIndex = 0;

            lblStatPlayersTitle.AutoSize = true;
            lblStatPlayersTitle.Font = new Font("Segoe UI", 9.5F);
            lblStatPlayersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatPlayersTitle.Location = new Point(18, 12);
            lblStatPlayersTitle.Name = "lblStatPlayersTitle";
            lblStatPlayersTitle.Size = new Size(105, 17);
            lblStatPlayersTitle.TabIndex = 1;
            lblStatPlayersTitle.Text = "Tổng tuyển thủ";

            lblStatPlayersValue.AutoSize = true;
            lblStatPlayersValue.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblStatPlayersValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatPlayersValue.Location = new Point(16, 32);
            lblStatPlayersValue.Name = "lblStatPlayersValue";
            lblStatPlayersValue.Size = new Size(34, 40);
            lblStatPlayersValue.TabIndex = 2;
            lblStatPlayersValue.Text = "0";

            lblStatPlayersSub.AutoSize = true;
            lblStatPlayersSub.Font = new Font("Segoe UI", 8.5F);
            lblStatPlayersSub.ForeColor = Color.FromArgb(16, 185, 129);
            lblStatPlayersSub.Location = new Point(18, 76);
            lblStatPlayersSub.Name = "lblStatPlayersSub";
            lblStatPlayersSub.Size = new Size(92, 15);
            lblStatPlayersSub.TabIndex = 3;
            lblStatPlayersSub.Text = "TB 0 người/đội";

            // pnlCardMatches
            pnlCardMatches.BackColor = Color.White;
            pnlCardMatches.Controls.Add(lblStatMatchesSub);
            pnlCardMatches.Controls.Add(lblStatMatchesValue);
            pnlCardMatches.Controls.Add(lblStatMatchesTitle);
            pnlCardMatches.Controls.Add(pnlAccentMatches);
            pnlCardMatches.Dock = DockStyle.Fill;
            pnlCardMatches.Location = new Point(502, 0);
            pnlCardMatches.Margin = new Padding(0, 0, 12, 12);
            pnlCardMatches.Name = "pnlCardMatches";
            pnlCardMatches.Size = new Size(239, 102);
            pnlCardMatches.TabIndex = 2;

            pnlAccentMatches.BackColor = Color.FromArgb(245, 158, 11);
            pnlAccentMatches.Dock = DockStyle.Left;
            pnlAccentMatches.Location = new Point(0, 0);
            pnlAccentMatches.Name = "pnlAccentMatches";
            pnlAccentMatches.Size = new Size(5, 102);
            pnlAccentMatches.TabIndex = 0;

            lblStatMatchesTitle.AutoSize = true;
            lblStatMatchesTitle.Font = new Font("Segoe UI", 9.5F);
            lblStatMatchesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatMatchesTitle.Location = new Point(18, 12);
            lblStatMatchesTitle.Name = "lblStatMatchesTitle";
            lblStatMatchesTitle.Size = new Size(98, 17);
            lblStatMatchesTitle.TabIndex = 1;
            lblStatMatchesTitle.Text = "Tổng trận đấu";

            lblStatMatchesValue.AutoSize = true;
            lblStatMatchesValue.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblStatMatchesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatMatchesValue.Location = new Point(16, 32);
            lblStatMatchesValue.Name = "lblStatMatchesValue";
            lblStatMatchesValue.Size = new Size(34, 40);
            lblStatMatchesValue.TabIndex = 2;
            lblStatMatchesValue.Text = "0";

            lblStatMatchesSub.AutoSize = true;
            lblStatMatchesSub.Font = new Font("Segoe UI", 8.5F);
            lblStatMatchesSub.ForeColor = Color.FromArgb(217, 119, 6);
            lblStatMatchesSub.Location = new Point(18, 76);
            lblStatMatchesSub.Name = "lblStatMatchesSub";
            lblStatMatchesSub.Size = new Size(110, 15);
            lblStatMatchesSub.TabIndex = 3;
            lblStatMatchesSub.Text = "0 đang đấu • 0 sắp đấu";

            // pnlCardFinished
            pnlCardFinished.BackColor = Color.White;
            pnlCardFinished.Controls.Add(lblStatFinishedSub);
            pnlCardFinished.Controls.Add(lblStatFinishedValue);
            pnlCardFinished.Controls.Add(lblStatFinishedTitle);
            pnlCardFinished.Controls.Add(pnlAccentFinished);
            pnlCardFinished.Dock = DockStyle.Fill;
            pnlCardFinished.Location = new Point(753, 0);
            pnlCardFinished.Margin = new Padding(0, 0, 0, 12);
            pnlCardFinished.Name = "pnlCardFinished";
            pnlCardFinished.Size = new Size(253, 102);
            pnlCardFinished.TabIndex = 3;

            pnlAccentFinished.BackColor = Color.FromArgb(225, 29, 72);
            pnlAccentFinished.Dock = DockStyle.Left;
            pnlAccentFinished.Location = new Point(0, 0);
            pnlAccentFinished.Name = "pnlAccentFinished";
            pnlAccentFinished.Size = new Size(5, 102);
            pnlAccentFinished.TabIndex = 0;

            lblStatFinishedTitle.AutoSize = true;
            lblStatFinishedTitle.Font = new Font("Segoe UI", 9.5F);
            lblStatFinishedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatFinishedTitle.Location = new Point(18, 12);
            lblStatFinishedTitle.Name = "lblStatFinishedTitle";
            lblStatFinishedTitle.Size = new Size(112, 17);
            lblStatFinishedTitle.TabIndex = 1;
            lblStatFinishedTitle.Text = "Trận đã kết thúc";

            lblStatFinishedValue.AutoSize = true;
            lblStatFinishedValue.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblStatFinishedValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatFinishedValue.Location = new Point(16, 32);
            lblStatFinishedValue.Name = "lblStatFinishedValue";
            lblStatFinishedValue.Size = new Size(34, 40);
            lblStatFinishedValue.TabIndex = 2;
            lblStatFinishedValue.Text = "0";

            lblStatFinishedSub.AutoSize = true;
            lblStatFinishedSub.Font = new Font("Segoe UI", 8.5F);
            lblStatFinishedSub.ForeColor = Color.FromArgb(225, 29, 72);
            lblStatFinishedSub.Location = new Point(18, 76);
            lblStatFinishedSub.Name = "lblStatFinishedSub";
            lblStatFinishedSub.Size = new Size(100, 15);
            lblStatFinishedSub.TabIndex = 3;
            lblStatFinishedSub.Text = "0% tiến độ giải";

            // tlpDashboardBottom (Bottom)
            tlpDashboardBottom.ColumnCount = 2;
            tlpDashboardBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpDashboardBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpDashboardBottom.Controls.Add(pnlSpotlight, 0, 0);
            tlpDashboardBottom.Controls.Add(pnlRoleChartCard, 1, 0);
            tlpDashboardBottom.Dock = DockStyle.Bottom;
            tlpDashboardBottom.Location = new Point(0, 456);
            tlpDashboardBottom.Name = "tlpDashboardBottom";
            tlpDashboardBottom.Padding = new Padding(0, 12, 0, 0);
            tlpDashboardBottom.RowCount = 1;
            tlpDashboardBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboardBottom.Size = new Size(1006, 166);
            tlpDashboardBottom.TabIndex = 2;

            // pnlSpotlight
            pnlSpotlight.BackColor = Color.FromArgb(15, 23, 42);
            pnlSpotlight.Controls.Add(btnSpotlightAction);
            pnlSpotlight.Controls.Add(lblSpotlightMeta);
            pnlSpotlight.Controls.Add(lblSpotlightMatchup);
            pnlSpotlight.Controls.Add(lblSpotlightBadge);
            pnlSpotlight.Dock = DockStyle.Fill;
            pnlSpotlight.Location = new Point(0, 12);
            pnlSpotlight.Margin = new Padding(0, 0, 12, 0);
            pnlSpotlight.Name = "pnlSpotlight";
            pnlSpotlight.Padding = new Padding(18, 14, 18, 14);
            pnlSpotlight.Size = new Size(571, 154);
            pnlSpotlight.TabIndex = 0;

            lblSpotlightBadge.AutoSize = true;
            lblSpotlightBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSpotlightBadge.ForeColor = Color.FromArgb(250, 204, 21);
            lblSpotlightBadge.Location = new Point(18, 14);
            lblSpotlightBadge.Name = "lblSpotlightBadge";
            lblSpotlightBadge.Size = new Size(165, 15);
            lblSpotlightBadge.TabIndex = 0;
            lblSpotlightBadge.Text = "TRẬN ĐẤU TIÊU ĐIỂM";

            lblSpotlightMatchup.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSpotlightMatchup.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblSpotlightMatchup.ForeColor = Color.White;
            lblSpotlightMatchup.Location = new Point(18, 42);
            lblSpotlightMatchup.Name = "lblSpotlightMatchup";
            lblSpotlightMatchup.Size = new Size(535, 36);
            lblSpotlightMatchup.TabIndex = 1;
            lblSpotlightMatchup.Text = "Chưa có lịch thi đấu";

            lblSpotlightMeta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSpotlightMeta.Font = new Font("Segoe UI", 9.5F);
            lblSpotlightMeta.ForeColor = Color.FromArgb(148, 163, 184);
            lblSpotlightMeta.Location = new Point(18, 84);
            lblSpotlightMeta.Name = "lblSpotlightMeta";
            lblSpotlightMeta.Size = new Size(370, 22);
            lblSpotlightMeta.TabIndex = 2;
            lblSpotlightMeta.Text = "Hãy lập lịch thi đấu ở mục Lịch thi đấu & Kết quả";

            btnSpotlightAction.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSpotlightAction.BackColor = Color.FromArgb(79, 70, 229);
            btnSpotlightAction.Cursor = Cursors.Hand;
            btnSpotlightAction.FlatAppearance.BorderSize = 0;
            btnSpotlightAction.FlatStyle = FlatStyle.Flat;
            btnSpotlightAction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSpotlightAction.ForeColor = Color.White;
            btnSpotlightAction.Location = new Point(401, 108);
            btnSpotlightAction.Name = "btnSpotlightAction";
            btnSpotlightAction.Size = new Size(152, 32);
            btnSpotlightAction.TabIndex = 3;
            btnSpotlightAction.Text = "Cập nhật tỉ số →";
            btnSpotlightAction.UseVisualStyleBackColor = false;
            btnSpotlightAction.Click += btnNavMatch_Click;

            // pnlRoleChartCard
            pnlRoleChartCard.BackColor = Color.White;
            pnlRoleChartCard.Controls.Add(pnlRoleChart);
            pnlRoleChartCard.Controls.Add(lblRoleChartTitle);
            pnlRoleChartCard.Dock = DockStyle.Fill;
            pnlRoleChartCard.Location = new Point(583, 12);
            pnlRoleChartCard.Margin = new Padding(0);
            pnlRoleChartCard.Name = "pnlRoleChartCard";
            pnlRoleChartCard.Padding = new Padding(16, 12, 16, 10);
            pnlRoleChartCard.Size = new Size(423, 154);
            pnlRoleChartCard.TabIndex = 1;

            lblRoleChartTitle.Dock = DockStyle.Top;
            lblRoleChartTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRoleChartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRoleChartTitle.Location = new Point(16, 12);
            lblRoleChartTitle.Name = "lblRoleChartTitle";
            lblRoleChartTitle.Size = new Size(391, 24);
            lblRoleChartTitle.TabIndex = 0;
            lblRoleChartTitle.Text = "Phân bổ tuyển thủ theo vị trí";

            pnlRoleChart.BackColor = Color.White;
            pnlRoleChart.Dock = DockStyle.Fill;
            pnlRoleChart.Location = new Point(16, 36);
            pnlRoleChart.Name = "pnlRoleChart";
            pnlRoleChart.Size = new Size(391, 108);
            pnlRoleChart.TabIndex = 1;
            pnlRoleChart.Paint += pnlRoleChart_Paint;

            // tlpDashboardBody (Fill)
            tlpDashboardBody.ColumnCount = 2;
            tlpDashboardBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpDashboardBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpDashboardBody.Controls.Add(pnlRecentMatches, 0, 0);
            tlpDashboardBody.Controls.Add(pnlTopTeams, 1, 0);
            tlpDashboardBody.Dock = DockStyle.Fill;
            tlpDashboardBody.Location = new Point(0, 114);
            tlpDashboardBody.Name = "tlpDashboardBody";
            tlpDashboardBody.RowCount = 1;
            tlpDashboardBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDashboardBody.Size = new Size(1006, 342);
            tlpDashboardBody.TabIndex = 1;

            // pnlRecentMatches
            pnlRecentMatches.BackColor = Color.White;
            pnlRecentMatches.Controls.Add(dgvRecentMatches);
            pnlRecentMatches.Controls.Add(pnlRecentHeader);
            pnlRecentMatches.Dock = DockStyle.Fill;
            pnlRecentMatches.Location = new Point(0, 0);
            pnlRecentMatches.Margin = new Padding(0, 0, 12, 0);
            pnlRecentMatches.Name = "pnlRecentMatches";
            pnlRecentMatches.Padding = new Padding(14);
            pnlRecentMatches.Size = new Size(571, 342);
            pnlRecentMatches.TabIndex = 0;

            pnlRecentHeader.Controls.Add(btnManageMatches);
            pnlRecentHeader.Controls.Add(lblRecentTitle);
            pnlRecentHeader.Dock = DockStyle.Top;
            pnlRecentHeader.Location = new Point(14, 14);
            pnlRecentHeader.Name = "pnlRecentHeader";
            pnlRecentHeader.Size = new Size(543, 38);
            pnlRecentHeader.TabIndex = 0;

            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecentTitle.Location = new Point(0, 6);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(219, 20);
            lblRecentTitle.TabIndex = 0;
            lblRecentTitle.Text = "Lịch thi đấu & Kết quả gần đây";
            lblRecentTitle.UseMnemonic = false;

            btnManageMatches.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManageMatches.BackColor = Color.FromArgb(238, 242, 255);
            btnManageMatches.Cursor = Cursors.Hand;
            btnManageMatches.FlatAppearance.BorderSize = 0;
            btnManageMatches.FlatStyle = FlatStyle.Flat;
            btnManageMatches.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnManageMatches.ForeColor = Color.FromArgb(79, 70, 229);
            btnManageMatches.Location = new Point(439, 3);
            btnManageMatches.Name = "btnManageMatches";
            btnManageMatches.Size = new Size(104, 28);
            btnManageMatches.TabIndex = 1;
            btnManageMatches.Text = "Quản lý →";
            btnManageMatches.UseVisualStyleBackColor = false;
            btnManageMatches.Click += btnNavMatch_Click;

            dgvRecentMatches.Dock = DockStyle.Fill;
            dgvRecentMatches.Location = new Point(14, 52);
            dgvRecentMatches.Name = "dgvRecentMatches";
            dgvRecentMatches.Size = new Size(543, 276);
            dgvRecentMatches.TabIndex = 1;
            dgvRecentMatches.CellFormatting += dgvRecentMatches_CellFormatting;

            // pnlTopTeams
            pnlTopTeams.BackColor = Color.White;
            pnlTopTeams.Controls.Add(dgvTopTeams);
            pnlTopTeams.Controls.Add(pnlTopTeamsHeader);
            pnlTopTeams.Dock = DockStyle.Fill;
            pnlTopTeams.Location = new Point(583, 0);
            pnlTopTeams.Margin = new Padding(0);
            pnlTopTeams.Name = "pnlTopTeams";
            pnlTopTeams.Padding = new Padding(14);
            pnlTopTeams.Size = new Size(423, 342);
            pnlTopTeams.TabIndex = 1;

            pnlTopTeamsHeader.Controls.Add(btnViewFullRanking);
            pnlTopTeamsHeader.Controls.Add(lblTopTeamsTitle);
            pnlTopTeamsHeader.Dock = DockStyle.Top;
            pnlTopTeamsHeader.Location = new Point(14, 14);
            pnlTopTeamsHeader.Name = "pnlTopTeamsHeader";
            pnlTopTeamsHeader.Size = new Size(395, 38);
            pnlTopTeamsHeader.TabIndex = 0;

            lblTopTeamsTitle.AutoSize = true;
            lblTopTeamsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTopTeamsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTopTeamsTitle.Location = new Point(0, 6);
            lblTopTeamsTitle.Name = "lblTopTeamsTitle";
            lblTopTeamsTitle.Size = new Size(165, 20);
            lblTopTeamsTitle.TabIndex = 0;
            lblTopTeamsTitle.Text = "Bảng xếp hạng nhanh";

            btnViewFullRanking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewFullRanking.BackColor = Color.FromArgb(238, 242, 255);
            btnViewFullRanking.Cursor = Cursors.Hand;
            btnViewFullRanking.FlatAppearance.BorderSize = 0;
            btnViewFullRanking.FlatStyle = FlatStyle.Flat;
            btnViewFullRanking.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewFullRanking.ForeColor = Color.FromArgb(79, 70, 229);
            btnViewFullRanking.Location = new Point(291, 3);
            btnViewFullRanking.Name = "btnViewFullRanking";
            btnViewFullRanking.Size = new Size(104, 28);
            btnViewFullRanking.TabIndex = 1;
            btnViewFullRanking.Text = "Chi tiết →";
            btnViewFullRanking.UseVisualStyleBackColor = false;
            btnViewFullRanking.Click += btnNavRanking_Click;

            dgvTopTeams.Dock = DockStyle.Fill;
            dgvTopTeams.Location = new Point(14, 52);
            dgvTopTeams.Name = "dgvTopTeams";
            dgvTopTeams.Size = new Size(395, 276);
            dgvTopTeams.TabIndex = 1;

            // FrmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 680);
            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            MinimumSize = new Size(980, 600);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Esport Gaming - Hệ thống Quản lý Giải đấu Esport";
            Load += FrmMain_Load;

            pnlSidebar.ResumeLayout(false);
            pnlSidebarFooter.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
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
            pnlCardFinished.ResumeLayout(false);
            pnlCardFinished.PerformLayout();
            pnlCardMatches.ResumeLayout(false);
            pnlCardMatches.PerformLayout();
            pnlCardPlayers.ResumeLayout(false);
            pnlCardPlayers.PerformLayout();
            pnlCardTeams.ResumeLayout(false);
            pnlCardTeams.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar = null!;
        private Panel pnlBrand = null!;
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
        private Label lblStudentInfo = null!;
        private Panel pnlRight = null!;
        private Panel pnlHeader = null!;
        private Label lblPageTitle = null!;
        private Label lblHeaderDate = null!;
        private Panel pnlHeaderBorder = null!;
        private StatusStrip statusStripMain = null!;
        private ToolStripStatusLabel lblStatusDb = null!;
        private ToolStripStatusLabel lblStatusSpacer = null!;
        private ToolStripStatusLabel lblStatusSummary = null!;
        private Panel pnlContent = null!;
        private Panel pnlDashboard = null!;
        private TableLayoutPanel tlpStats = null!;
        private Panel pnlCardTeams = null!;
        private Panel pnlAccentTeams = null!;
        private Label lblStatTeamsTitle = null!;
        private Label lblStatTeamsValue = null!;
        private Label lblStatTeamsSub = null!;
        private Panel pnlCardPlayers = null!;
        private Panel pnlAccentPlayers = null!;
        private Label lblStatPlayersTitle = null!;
        private Label lblStatPlayersValue = null!;
        private Label lblStatPlayersSub = null!;
        private Panel pnlCardMatches = null!;
        private Panel pnlAccentMatches = null!;
        private Label lblStatMatchesTitle = null!;
        private Label lblStatMatchesValue = null!;
        private Label lblStatMatchesSub = null!;
        private Panel pnlCardFinished = null!;
        private Panel pnlAccentFinished = null!;
        private Label lblStatFinishedTitle = null!;
        private Label lblStatFinishedValue = null!;
        private Label lblStatFinishedSub = null!;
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
