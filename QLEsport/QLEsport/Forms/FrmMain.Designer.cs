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
            btnNavRanking = new Button();
            btnNavMatch = new Button();
            btnNavTeamPlayer = new Button();
            btnNavDashboard = new Button();
            pnlBrand = new Panel();
            lblAppSub = new Label();
            lblAppLogo = new Label();
            pnlRight = new Panel();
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
            tlpStats = new TableLayoutPanel();
            pnlCardFinished = new Panel();
            lblStatFinishedValue = new Label();
            lblStatFinishedTitle = new Label();
            pnlAccentFinished = new Panel();
            pnlCardMatches = new Panel();
            lblStatMatchesValue = new Label();
            lblStatMatchesTitle = new Label();
            pnlAccentMatches = new Panel();
            pnlCardPlayers = new Panel();
            lblStatPlayersValue = new Label();
            lblStatPlayersTitle = new Label();
            pnlAccentPlayers = new Panel();
            pnlCardTeams = new Panel();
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
            pnlContent.SuspendLayout();
            pnlDashboard.SuspendLayout();
            tlpDashboardBody.SuspendLayout();
            pnlTopTeams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopTeams).BeginInit();
            pnlTopTeamsHeader.SuspendLayout();
            pnlRecentMatches.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentMatches).BeginInit();
            pnlRecentHeader.SuspendLayout();
            tlpStats.SuspendLayout();
            pnlCardFinished.SuspendLayout();
            pnlCardMatches.SuspendLayout();
            pnlCardPlayers.SuspendLayout();
            pnlCardTeams.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(btnNavRanking);
            pnlSidebar.Controls.Add(btnNavMatch);
            pnlSidebar.Controls.Add(btnNavTeamPlayer);
            pnlSidebar.Controls.Add(btnNavDashboard);
            pnlSidebar.Controls.Add(pnlSidebarFooter);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 700);
            pnlSidebar.TabIndex = 0;

            // pnlBrand
            pnlBrand.BackColor = Color.FromArgb(15, 23, 42);
            pnlBrand.Controls.Add(lblAppSub);
            pnlBrand.Controls.Add(lblAppLogo);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Padding = new Padding(20, 16, 12, 12);
            pnlBrand.Size = new Size(240, 86);
            pnlBrand.TabIndex = 0;

            // lblAppLogo
            lblAppLogo.AutoSize = true;
            lblAppLogo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblAppLogo.ForeColor = Color.White;
            lblAppLogo.Location = new Point(20, 16);
            lblAppLogo.Name = "lblAppLogo";
            lblAppLogo.Size = new Size(121, 31);
            lblAppLogo.TabIndex = 0;
            lblAppLogo.Text = "Esport Gaming";

            // lblAppSub
            lblAppSub.AutoSize = true;
            lblAppSub.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblAppSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblAppSub.Location = new Point(22, 50);
            lblAppSub.Name = "lblAppSub";
            lblAppSub.Size = new Size(146, 15);
            lblAppSub.TabIndex = 1;
            lblAppSub.Text = "Quản lý Giải đấu Esport";

            // btnNavDashboard
            btnNavDashboard.BackColor = Color.FromArgb(79, 70, 229);
            btnNavDashboard.Cursor = Cursors.Hand;
            btnNavDashboard.Dock = DockStyle.Top;
            btnNavDashboard.FlatAppearance.BorderSize = 0;
            btnNavDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnNavDashboard.FlatStyle = FlatStyle.Flat;
            btnNavDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNavDashboard.ForeColor = Color.White;
            btnNavDashboard.Location = new Point(0, 86);
            btnNavDashboard.Name = "btnNavDashboard";
            btnNavDashboard.Padding = new Padding(18, 0, 0, 0);
            btnNavDashboard.Size = new Size(240, 50);
            btnNavDashboard.TabIndex = 1;
            btnNavDashboard.Text = "Tổng quan giải đấu";
            btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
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
            btnNavTeamPlayer.Location = new Point(0, 136);
            btnNavTeamPlayer.Name = "btnNavTeamPlayer";
            btnNavTeamPlayer.Padding = new Padding(18, 0, 0, 0);
            btnNavTeamPlayer.Size = new Size(240, 50);
            btnNavTeamPlayer.TabIndex = 2;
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
            btnNavMatch.Location = new Point(0, 186);
            btnNavMatch.Name = "btnNavMatch";
            btnNavMatch.Padding = new Padding(18, 0, 0, 0);
            btnNavMatch.Size = new Size(240, 50);
            btnNavMatch.TabIndex = 3;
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
            btnNavRanking.Location = new Point(0, 236);
            btnNavRanking.Name = "btnNavRanking";
            btnNavRanking.Padding = new Padding(18, 0, 0, 0);
            btnNavRanking.Size = new Size(240, 50);
            btnNavRanking.TabIndex = 4;
            btnNavRanking.Text = "Bảng xếp hạng & Thống kê";
            btnNavRanking.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRanking.UseMnemonic = false;
            btnNavRanking.UseVisualStyleBackColor = false;
            btnNavRanking.Click += btnNavRanking_Click;

            // pnlSidebarFooter
            pnlSidebarFooter.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebarFooter.Controls.Add(lblStudentInfo);
            pnlSidebarFooter.Dock = DockStyle.Bottom;
            pnlSidebarFooter.Location = new Point(0, 628);
            pnlSidebarFooter.Name = "pnlSidebarFooter";
            pnlSidebarFooter.Padding = new Padding(18, 12, 12, 12);
            pnlSidebarFooter.Size = new Size(240, 72);
            pnlSidebarFooter.TabIndex = 5;

            // lblStudentInfo
            lblStudentInfo.Dock = DockStyle.Fill;
            lblStudentInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblStudentInfo.ForeColor = Color.FromArgb(148, 163, 184);
            lblStudentInfo.Location = new Point(18, 12);
            lblStudentInfo.Name = "lblStudentInfo";
            lblStudentInfo.Size = new Size(210, 48);
            lblStudentInfo.TabIndex = 0;
            lblStudentInfo.Text = "SV: Cao Nguyễn Gia Huy\r\nMSSV: 6551071035";
            lblStudentInfo.TextAlign = ContentAlignment.MiddleLeft;

            // pnlRight
            pnlRight.Controls.Add(pnlContent);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(240, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(960, 700);
            pnlRight.TabIndex = 1;

            // pnlHeader
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblHeaderDate);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Controls.Add(pnlHeaderBorder);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(960, 64);
            pnlHeader.TabIndex = 0;

            // lblPageTitle
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPageTitle.Location = new Point(22, 18);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(203, 26);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Tổng quan giải đấu";
            lblPageTitle.UseMnemonic = false;

            // lblHeaderDate
            lblHeaderDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblHeaderDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblHeaderDate.ForeColor = Color.FromArgb(100, 116, 139);
            lblHeaderDate.Location = new Point(678, 22);
            lblHeaderDate.Name = "lblHeaderDate";
            lblHeaderDate.Size = new Size(260, 22);
            lblHeaderDate.TabIndex = 1;
            lblHeaderDate.Text = "Hôm nay";
            lblHeaderDate.TextAlign = ContentAlignment.MiddleRight;

            // pnlHeaderBorder
            pnlHeaderBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderBorder.Dock = DockStyle.Bottom;
            pnlHeaderBorder.Location = new Point(0, 63);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(960, 1);
            pnlHeaderBorder.TabIndex = 2;

            // pnlContent
            pnlContent.BackColor = Color.FromArgb(241, 245, 249);
            pnlContent.Controls.Add(pnlDashboard);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 64);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(18);
            pnlContent.Size = new Size(960, 636);
            pnlContent.TabIndex = 1;

            // pnlDashboard
            pnlDashboard.Controls.Add(tlpDashboardBody);
            pnlDashboard.Controls.Add(tlpStats);
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Location = new Point(18, 18);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(924, 600);
            pnlDashboard.TabIndex = 0;

            // tlpStats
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
            tlpStats.Size = new Size(924, 114);
            tlpStats.TabIndex = 0;

            // pnlCardTeams
            pnlCardTeams.BackColor = Color.White;
            pnlCardTeams.Controls.Add(lblStatTeamsValue);
            pnlCardTeams.Controls.Add(lblStatTeamsTitle);
            pnlCardTeams.Controls.Add(pnlAccentTeams);
            pnlCardTeams.Dock = DockStyle.Fill;
            pnlCardTeams.Location = new Point(0, 0);
            pnlCardTeams.Margin = new Padding(0, 0, 12, 14);
            pnlCardTeams.Name = "pnlCardTeams";
            pnlCardTeams.Size = new Size(219, 100);
            pnlCardTeams.TabIndex = 0;

            pnlAccentTeams.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccentTeams.Dock = DockStyle.Left;
            pnlAccentTeams.Location = new Point(0, 0);
            pnlAccentTeams.Name = "pnlAccentTeams";
            pnlAccentTeams.Size = new Size(5, 100);
            pnlAccentTeams.TabIndex = 0;

            lblStatTeamsTitle.AutoSize = true;
            lblStatTeamsTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStatTeamsTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatTeamsTitle.Location = new Point(20, 18);
            lblStatTeamsTitle.Name = "lblStatTeamsTitle";
            lblStatTeamsTitle.Size = new Size(101, 17);
            lblStatTeamsTitle.TabIndex = 1;
            lblStatTeamsTitle.Text = "Tổng đội tuyển";

            lblStatTeamsValue.AutoSize = true;
            lblStatTeamsValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatTeamsValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatTeamsValue.Location = new Point(18, 42);
            lblStatTeamsValue.Name = "lblStatTeamsValue";
            lblStatTeamsValue.Size = new Size(34, 41);
            lblStatTeamsValue.TabIndex = 2;
            lblStatTeamsValue.Text = "0";

            // pnlCardPlayers
            pnlCardPlayers.BackColor = Color.White;
            pnlCardPlayers.Controls.Add(lblStatPlayersValue);
            pnlCardPlayers.Controls.Add(lblStatPlayersTitle);
            pnlCardPlayers.Controls.Add(pnlAccentPlayers);
            pnlCardPlayers.Dock = DockStyle.Fill;
            pnlCardPlayers.Location = new Point(231, 0);
            pnlCardPlayers.Margin = new Padding(0, 0, 12, 14);
            pnlCardPlayers.Name = "pnlCardPlayers";
            pnlCardPlayers.Size = new Size(219, 100);
            pnlCardPlayers.TabIndex = 1;

            pnlAccentPlayers.BackColor = Color.FromArgb(16, 185, 129);
            pnlAccentPlayers.Dock = DockStyle.Left;
            pnlAccentPlayers.Location = new Point(0, 0);
            pnlAccentPlayers.Name = "pnlAccentPlayers";
            pnlAccentPlayers.Size = new Size(5, 100);
            pnlAccentPlayers.TabIndex = 0;

            lblStatPlayersTitle.AutoSize = true;
            lblStatPlayersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStatPlayersTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatPlayersTitle.Location = new Point(20, 18);
            lblStatPlayersTitle.Name = "lblStatPlayersTitle";
            lblStatPlayersTitle.Size = new Size(105, 17);
            lblStatPlayersTitle.TabIndex = 1;
            lblStatPlayersTitle.Text = "Tổng tuyển thủ";

            lblStatPlayersValue.AutoSize = true;
            lblStatPlayersValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatPlayersValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatPlayersValue.Location = new Point(18, 42);
            lblStatPlayersValue.Name = "lblStatPlayersValue";
            lblStatPlayersValue.Size = new Size(34, 41);
            lblStatPlayersValue.TabIndex = 2;
            lblStatPlayersValue.Text = "0";

            // pnlCardMatches
            pnlCardMatches.BackColor = Color.White;
            pnlCardMatches.Controls.Add(lblStatMatchesValue);
            pnlCardMatches.Controls.Add(lblStatMatchesTitle);
            pnlCardMatches.Controls.Add(pnlAccentMatches);
            pnlCardMatches.Dock = DockStyle.Fill;
            pnlCardMatches.Location = new Point(462, 0);
            pnlCardMatches.Margin = new Padding(0, 0, 12, 14);
            pnlCardMatches.Name = "pnlCardMatches";
            pnlCardMatches.Size = new Size(219, 100);
            pnlCardMatches.TabIndex = 2;

            pnlAccentMatches.BackColor = Color.FromArgb(245, 158, 11);
            pnlAccentMatches.Dock = DockStyle.Left;
            pnlAccentMatches.Location = new Point(0, 0);
            pnlAccentMatches.Name = "pnlAccentMatches";
            pnlAccentMatches.Size = new Size(5, 100);
            pnlAccentMatches.TabIndex = 0;

            lblStatMatchesTitle.AutoSize = true;
            lblStatMatchesTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStatMatchesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatMatchesTitle.Location = new Point(20, 18);
            lblStatMatchesTitle.Name = "lblStatMatchesTitle";
            lblStatMatchesTitle.Size = new Size(98, 17);
            lblStatMatchesTitle.TabIndex = 1;
            lblStatMatchesTitle.Text = "Tổng trận đấu";

            lblStatMatchesValue.AutoSize = true;
            lblStatMatchesValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatMatchesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatMatchesValue.Location = new Point(18, 42);
            lblStatMatchesValue.Name = "lblStatMatchesValue";
            lblStatMatchesValue.Size = new Size(34, 41);
            lblStatMatchesValue.TabIndex = 2;
            lblStatMatchesValue.Text = "0";

            // pnlCardFinished
            pnlCardFinished.BackColor = Color.White;
            pnlCardFinished.Controls.Add(lblStatFinishedValue);
            pnlCardFinished.Controls.Add(lblStatFinishedTitle);
            pnlCardFinished.Controls.Add(pnlAccentFinished);
            pnlCardFinished.Dock = DockStyle.Fill;
            pnlCardFinished.Location = new Point(693, 0);
            pnlCardFinished.Margin = new Padding(0, 0, 0, 14);
            pnlCardFinished.Name = "pnlCardFinished";
            pnlCardFinished.Size = new Size(231, 100);
            pnlCardFinished.TabIndex = 3;

            pnlAccentFinished.BackColor = Color.FromArgb(225, 29, 72);
            pnlAccentFinished.Dock = DockStyle.Left;
            pnlAccentFinished.Location = new Point(0, 0);
            pnlAccentFinished.Name = "pnlAccentFinished";
            pnlAccentFinished.Size = new Size(5, 100);
            pnlAccentFinished.TabIndex = 0;

            lblStatFinishedTitle.AutoSize = true;
            lblStatFinishedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblStatFinishedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblStatFinishedTitle.Location = new Point(20, 18);
            lblStatFinishedTitle.Name = "lblStatFinishedTitle";
            lblStatFinishedTitle.Size = new Size(112, 17);
            lblStatFinishedTitle.TabIndex = 1;
            lblStatFinishedTitle.Text = "Trận đã kết thúc";

            lblStatFinishedValue.AutoSize = true;
            lblStatFinishedValue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblStatFinishedValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblStatFinishedValue.Location = new Point(18, 42);
            lblStatFinishedValue.Name = "lblStatFinishedValue";
            lblStatFinishedValue.Size = new Size(34, 41);
            lblStatFinishedValue.TabIndex = 2;
            lblStatFinishedValue.Text = "0";

            // tlpDashboardBody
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
            tlpDashboardBody.Size = new Size(924, 486);
            tlpDashboardBody.TabIndex = 1;

            // pnlRecentMatches
            pnlRecentMatches.BackColor = Color.White;
            pnlRecentMatches.Controls.Add(dgvRecentMatches);
            pnlRecentMatches.Controls.Add(pnlRecentHeader);
            pnlRecentMatches.Dock = DockStyle.Fill;
            pnlRecentMatches.Location = new Point(0, 0);
            pnlRecentMatches.Margin = new Padding(0, 4, 14, 0);
            pnlRecentMatches.Name = "pnlRecentMatches";
            pnlRecentMatches.Padding = new Padding(16);
            pnlRecentMatches.Size = new Size(521, 482);
            pnlRecentMatches.TabIndex = 0;

            pnlRecentHeader.Controls.Add(btnManageMatches);
            pnlRecentHeader.Controls.Add(lblRecentTitle);
            pnlRecentHeader.Dock = DockStyle.Top;
            pnlRecentHeader.Location = new Point(16, 16);
            pnlRecentHeader.Name = "pnlRecentHeader";
            pnlRecentHeader.Size = new Size(489, 40);
            pnlRecentHeader.TabIndex = 0;

            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRecentTitle.Location = new Point(0, 8);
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
            btnManageMatches.Location = new Point(383, 4);
            btnManageMatches.Name = "btnManageMatches";
            btnManageMatches.Size = new Size(106, 30);
            btnManageMatches.TabIndex = 1;
            btnManageMatches.Text = "Quản lý →";
            btnManageMatches.UseVisualStyleBackColor = false;
            btnManageMatches.Click += btnNavMatch_Click;

            dgvRecentMatches.Dock = DockStyle.Fill;
            dgvRecentMatches.Location = new Point(16, 56);
            dgvRecentMatches.Name = "dgvRecentMatches";
            dgvRecentMatches.Size = new Size(489, 410);
            dgvRecentMatches.TabIndex = 1;

            // pnlTopTeams
            pnlTopTeams.BackColor = Color.White;
            pnlTopTeams.Controls.Add(dgvTopTeams);
            pnlTopTeams.Controls.Add(pnlTopTeamsHeader);
            pnlTopTeams.Dock = DockStyle.Fill;
            pnlTopTeams.Location = new Point(535, 0);
            pnlTopTeams.Margin = new Padding(0, 4, 0, 0);
            pnlTopTeams.Name = "pnlTopTeams";
            pnlTopTeams.Padding = new Padding(16);
            pnlTopTeams.Size = new Size(389, 482);
            pnlTopTeams.TabIndex = 1;

            pnlTopTeamsHeader.Controls.Add(btnViewFullRanking);
            pnlTopTeamsHeader.Controls.Add(lblTopTeamsTitle);
            pnlTopTeamsHeader.Dock = DockStyle.Top;
            pnlTopTeamsHeader.Location = new Point(16, 16);
            pnlTopTeamsHeader.Name = "pnlTopTeamsHeader";
            pnlTopTeamsHeader.Size = new Size(357, 40);
            pnlTopTeamsHeader.TabIndex = 0;

            lblTopTeamsTitle.AutoSize = true;
            lblTopTeamsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTopTeamsTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTopTeamsTitle.Location = new Point(0, 8);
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
            btnViewFullRanking.Location = new Point(251, 4);
            btnViewFullRanking.Name = "btnViewFullRanking";
            btnViewFullRanking.Size = new Size(106, 30);
            btnViewFullRanking.TabIndex = 1;
            btnViewFullRanking.Text = "Chi tiết →";
            btnViewFullRanking.UseVisualStyleBackColor = false;
            btnViewFullRanking.Click += btnNavRanking_Click;

            dgvTopTeams.Dock = DockStyle.Fill;
            dgvTopTeams.Location = new Point(16, 56);
            dgvTopTeams.Name = "dgvTopTeams";
            dgvTopTeams.Size = new Size(357, 410);
            dgvTopTeams.TabIndex = 1;

            // FrmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            MinimumSize = new Size(1040, 640);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Esport Gaming - Hệ thống Quản lý Giải đấu Esport";
            Load += FrmMain_Load;

            pnlSidebar.ResumeLayout(false);
            pnlSidebarFooter.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlRight.ResumeLayout(false);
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
        private Button btnNavDashboard = null!;
        private Button btnNavTeamPlayer = null!;
        private Button btnNavMatch = null!;
        private Button btnNavRanking = null!;
        private Panel pnlSidebarFooter = null!;
        private Label lblStudentInfo = null!;
        private Panel pnlRight = null!;
        private Panel pnlHeader = null!;
        private Label lblPageTitle = null!;
        private Label lblHeaderDate = null!;
        private Panel pnlHeaderBorder = null!;
        private Panel pnlContent = null!;
        private Panel pnlDashboard = null!;
        private TableLayoutPanel tlpStats = null!;
        private Panel pnlCardTeams = null!;
        private Panel pnlAccentTeams = null!;
        private Label lblStatTeamsTitle = null!;
        private Label lblStatTeamsValue = null!;
        private Panel pnlCardPlayers = null!;
        private Panel pnlAccentPlayers = null!;
        private Label lblStatPlayersTitle = null!;
        private Label lblStatPlayersValue = null!;
        private Panel pnlCardMatches = null!;
        private Panel pnlAccentMatches = null!;
        private Label lblStatMatchesTitle = null!;
        private Label lblStatMatchesValue = null!;
        private Panel pnlCardFinished = null!;
        private Panel pnlAccentFinished = null!;
        private Label lblStatFinishedTitle = null!;
        private Label lblStatFinishedValue = null!;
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
    }
}
