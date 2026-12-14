namespace QLEsport.Forms
{
    partial class FrmTeamPlayer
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
            tabMain = new EsportTabControl();
            tabTeams = new TabPage();
            pnlTeamList = new Panel();
            dgvTeams = new DataGridView();
            pnlTeamFooter = new Panel();
            lblTeamSummary = new Label();
            pnlTeamSearch = new Panel();
            btnExportTeams = new Button();
            btnResetTeamSearch = new Button();
            cboFilterTeamRegion = new ComboBox();
            txtSearchTeam = new TextBox();
            lblTeamListTitle = new Label();
            pnlTeamSpacer = new Panel();
            pnlTeamForm = new Panel();
            pnlTeamRoster = new Panel();
            dgvTeamRoster = new DataGridView();
            lblTeamRosterTitle = new Label();
            pnlTeamRosterDivider = new Panel();
            pnlTeamInputs = new Panel();
            tlpTeamButtons = new TableLayoutPanel();
            btnClearTeam = new Button();
            btnDeleteTeam = new Button();
            btnUpdateTeam = new Button();
            btnAddTeam = new Button();
            txtTeamCoach = new TextBox();
            lblTeamCoach = new Label();
            cboTeamRegion = new ComboBox();
            lblTeamRegion = new Label();
            txtTeamTag = new TextBox();
            lblTeamTag = new Label();
            txtTeamName = new TextBox();
            lblTeamName = new Label();
            lblTeamFormTitle = new Label();
            tabPlayers = new TabPage();
            pnlPlayerList = new Panel();
            dgvPlayers = new DataGridView();
            pnlPlayerFooter = new Panel();
            lblPlayerSummary = new Label();
            pnlPlayerSearch = new Panel();
            btnExportPlayers = new Button();
            btnResetPlayerSearch = new Button();
            cboFilterRole = new ComboBox();
            cboFilterTeam = new ComboBox();
            txtSearchPlayer = new TextBox();
            lblPlayerListTitle = new Label();
            pnlPlayerSpacer = new Panel();
            pnlPlayerForm = new Panel();
            pnlPlayerCardWrap = new Panel();
            pnlPlayerCard = new Panel();
            lblCardExtra = new Label();
            lblCardTeam = new Label();
            lblCardRoleAge = new Label();
            lblCardIgn = new Label();
            lblCardBadge = new Label();
            pnlPlayerInputs = new Panel();
            tlpPlayerButtons = new TableLayoutPanel();
            btnClearPlayer = new Button();
            btnDeletePlayer = new Button();
            btnUpdatePlayer = new Button();
            btnAddPlayer = new Button();
            cboPlayerTeam = new ComboBox();
            lblPlayerTeam = new Label();
            numPlayerAge = new NumericUpDown();
            lblPlayerAge = new Label();
            cboPlayerRole = new ComboBox();
            lblPlayerRole = new Label();
            txtPlayerFullName = new TextBox();
            lblPlayerFullName = new Label();
            txtPlayerIgn = new TextBox();
            lblPlayerIgn = new Label();
            lblPlayerFormTitle = new Label();

            tabMain.SuspendLayout();
            tabTeams.SuspendLayout();
            pnlTeamList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeams).BeginInit();
            pnlTeamFooter.SuspendLayout();
            pnlTeamSearch.SuspendLayout();
            pnlTeamForm.SuspendLayout();
            pnlTeamRoster.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeamRoster).BeginInit();
            pnlTeamInputs.SuspendLayout();
            tlpTeamButtons.SuspendLayout();
            tabPlayers.SuspendLayout();
            pnlPlayerList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlayers).BeginInit();
            pnlPlayerFooter.SuspendLayout();
            pnlPlayerSearch.SuspendLayout();
            pnlPlayerForm.SuspendLayout();
            pnlPlayerCardWrap.SuspendLayout();
            pnlPlayerCard.SuspendLayout();
            pnlPlayerInputs.SuspendLayout();
            tlpPlayerButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPlayerAge).BeginInit();
            SuspendLayout();

            // tabMain
            tabMain.BackColor = Color.FromArgb(11, 11, 15);
            tabMain.Controls.Add(tabTeams);
            tabMain.Controls.Add(tabPlayers);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 9.5F);
            tabMain.ItemSize = new Size(195, 38);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1006, 622);
            tabMain.TabIndex = 0;

            // ==================== TAB TEAMS ====================
            tabTeams.BackColor = Color.FromArgb(11, 11, 15);
            tabTeams.Controls.Add(pnlTeamList);
            tabTeams.Controls.Add(pnlTeamSpacer);
            tabTeams.Controls.Add(pnlTeamForm);
            tabTeams.Location = new Point(4, 42);
            tabTeams.Name = "tabTeams";
            tabTeams.Padding = new Padding(0, 10, 0, 0);
            tabTeams.Size = new Size(998, 576);
            tabTeams.TabIndex = 0;
            tabTeams.Text = "Quản lý Đội tuyển";

            // pnlTeamForm (Right)
            pnlTeamForm.BackColor = Color.FromArgb(24, 24, 32);
            pnlTeamForm.Padding = new Padding(1);
            pnlTeamForm.Controls.Add(pnlTeamRoster);
            pnlTeamForm.Controls.Add(pnlTeamInputs);
            pnlTeamForm.Dock = DockStyle.Right;
            pnlTeamForm.Location = new Point(661, 8);
            pnlTeamForm.Name = "pnlTeamForm";
            pnlTeamForm.Size = new Size(335, 570);
            pnlTeamForm.TabIndex = 2;

            // pnlTeamInputs (Top of right panel)
            pnlTeamInputs.BackColor = Color.FromArgb(24, 24, 32);
            pnlTeamInputs.Controls.Add(tlpTeamButtons);
            pnlTeamInputs.Controls.Add(txtTeamCoach);
            pnlTeamInputs.Controls.Add(lblTeamCoach);
            pnlTeamInputs.Controls.Add(cboTeamRegion);
            pnlTeamInputs.Controls.Add(lblTeamRegion);
            pnlTeamInputs.Controls.Add(txtTeamTag);
            pnlTeamInputs.Controls.Add(lblTeamTag);
            pnlTeamInputs.Controls.Add(txtTeamName);
            pnlTeamInputs.Controls.Add(lblTeamName);
            pnlTeamInputs.Controls.Add(lblTeamFormTitle);
            pnlTeamInputs.Dock = DockStyle.Top;
            pnlTeamInputs.Location = new Point(0, 0);
            pnlTeamInputs.Name = "pnlTeamInputs";
            pnlTeamInputs.Size = new Size(335, 360);
            pnlTeamInputs.TabIndex = 0;

            lblTeamFormTitle.AutoSize = true;
            lblTeamFormTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTeamFormTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblTeamFormTitle.Location = new Point(16, 14);
            lblTeamFormTitle.Name = "lblTeamFormTitle";
            lblTeamFormTitle.Size = new Size(155, 20);
            lblTeamFormTitle.TabIndex = 0;
            lblTeamFormTitle.Text = "THÔNG TIN ĐỘI TUYỂN";

            lblTeamName.AutoSize = true;
            lblTeamName.Font = new Font("Segoe UI", 9F);
            lblTeamName.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamName.Location = new Point(16, 44);
            lblTeamName.Name = "lblTeamName";
            lblTeamName.Size = new Size(100, 15);
            lblTeamName.TabIndex = 1;
            lblTeamName.Text = "Tên đội tuyển (*)";

            txtTeamName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTeamName.BorderStyle = BorderStyle.FixedSingle;
            txtTeamName.Font = new Font("Segoe UI", 9.5F);
            txtTeamName.Location = new Point(16, 62);
            txtTeamName.Name = "txtTeamName";
            txtTeamName.PlaceholderText = "VD: GAM Esports";
            txtTeamName.Size = new Size(303, 24);
            txtTeamName.TabIndex = 2;

            lblTeamTag.AutoSize = true;
            lblTeamTag.Font = new Font("Segoe UI", 9F);
            lblTeamTag.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamTag.Location = new Point(16, 94);
            lblTeamTag.Name = "lblTeamTag";
            lblTeamTag.Size = new Size(103, 15);
            lblTeamTag.TabIndex = 3;
            lblTeamTag.Text = "Tên viết tắt (Tag)";

            txtTeamTag.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTeamTag.BorderStyle = BorderStyle.FixedSingle;
            txtTeamTag.Font = new Font("Segoe UI", 9.5F);
            txtTeamTag.Location = new Point(16, 112);
            txtTeamTag.Name = "txtTeamTag";
            txtTeamTag.PlaceholderText = "VD: GAM";
            txtTeamTag.Size = new Size(303, 24);
            txtTeamTag.TabIndex = 4;

            lblTeamRegion.AutoSize = true;
            lblTeamRegion.Font = new Font("Segoe UI", 9F);
            lblTeamRegion.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamRegion.Location = new Point(16, 144);
            lblTeamRegion.Name = "lblTeamRegion";
            lblTeamRegion.Size = new Size(52, 15);
            lblTeamRegion.TabIndex = 5;
            lblTeamRegion.Text = "Khu vực";

            cboTeamRegion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTeamRegion.Font = new Font("Segoe UI", 9.5F);
            cboTeamRegion.FormattingEnabled = true;
            cboTeamRegion.Items.AddRange(["VCS", "LCK", "LPL", "LEC", "LCS", "SEA", "Global"]);
            cboTeamRegion.Location = new Point(16, 162);
            cboTeamRegion.Name = "cboTeamRegion";
            cboTeamRegion.Size = new Size(303, 24);
            cboTeamRegion.TabIndex = 6;

            lblTeamCoach.AutoSize = true;
            lblTeamCoach.Font = new Font("Segoe UI", 9F);
            lblTeamCoach.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamCoach.Location = new Point(16, 194);
            lblTeamCoach.Name = "lblTeamCoach";
            lblTeamCoach.Size = new Size(92, 15);
            lblTeamCoach.TabIndex = 7;
            lblTeamCoach.Text = "Huấn luyện viên";

            txtTeamCoach.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTeamCoach.BorderStyle = BorderStyle.FixedSingle;
            txtTeamCoach.Font = new Font("Segoe UI", 9.5F);
            txtTeamCoach.Location = new Point(16, 212);
            txtTeamCoach.Name = "txtTeamCoach";
            txtTeamCoach.PlaceholderText = "VD: Archie";
            txtTeamCoach.Size = new Size(303, 24);
            txtTeamCoach.TabIndex = 8;

            // tlpTeamButtons
            tlpTeamButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpTeamButtons.ColumnCount = 2;
            tlpTeamButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTeamButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTeamButtons.Controls.Add(btnAddTeam, 0, 0);
            tlpTeamButtons.Controls.Add(btnUpdateTeam, 1, 0);
            tlpTeamButtons.Controls.Add(btnDeleteTeam, 0, 1);
            tlpTeamButtons.Controls.Add(btnClearTeam, 1, 1);
            tlpTeamButtons.Location = new Point(16, 250);
            tlpTeamButtons.Name = "tlpTeamButtons";
            tlpTeamButtons.RowCount = 2;
            tlpTeamButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTeamButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTeamButtons.Size = new Size(303, 94);
            tlpTeamButtons.TabIndex = 9;

            btnAddTeam.BackColor = Color.FromArgb(37, 99, 235);
            btnAddTeam.Cursor = Cursors.Hand;
            btnAddTeam.Dock = DockStyle.Fill;
            btnAddTeam.FlatAppearance.BorderSize = 0;
            btnAddTeam.FlatStyle = FlatStyle.Flat;
            btnAddTeam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddTeam.ForeColor = Color.White;
            btnAddTeam.Margin = new Padding(0, 0, 5, 6);
            btnAddTeam.Name = "btnAddTeam";
            btnAddTeam.TabIndex = 0;
            btnAddTeam.Text = "Thêm đội";
            btnAddTeam.UseVisualStyleBackColor = false;
            btnAddTeam.Click += btnAddTeam_Click;

            btnUpdateTeam.BackColor = Color.FromArgb(22, 163, 74);
            btnUpdateTeam.Cursor = Cursors.Hand;
            btnUpdateTeam.Dock = DockStyle.Fill;
            btnUpdateTeam.FlatAppearance.BorderSize = 0;
            btnUpdateTeam.FlatStyle = FlatStyle.Flat;
            btnUpdateTeam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdateTeam.ForeColor = Color.White;
            btnUpdateTeam.Margin = new Padding(5, 0, 0, 6);
            btnUpdateTeam.Name = "btnUpdateTeam";
            btnUpdateTeam.TabIndex = 1;
            btnUpdateTeam.Text = "Cập nhật";
            btnUpdateTeam.UseVisualStyleBackColor = false;
            btnUpdateTeam.Click += btnUpdateTeam_Click;

            btnDeleteTeam.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteTeam.Cursor = Cursors.Hand;
            btnDeleteTeam.Dock = DockStyle.Fill;
            btnDeleteTeam.FlatAppearance.BorderSize = 0;
            btnDeleteTeam.FlatStyle = FlatStyle.Flat;
            btnDeleteTeam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteTeam.ForeColor = Color.White;
            btnDeleteTeam.Margin = new Padding(0, 4, 5, 0);
            btnDeleteTeam.Name = "btnDeleteTeam";
            btnDeleteTeam.TabIndex = 2;
            btnDeleteTeam.Text = "Xóa đội";
            btnDeleteTeam.UseVisualStyleBackColor = false;
            btnDeleteTeam.Click += btnDeleteTeam_Click;

            btnClearTeam.BackColor = Color.FromArgb(100, 116, 139);
            btnClearTeam.Cursor = Cursors.Hand;
            btnClearTeam.Dock = DockStyle.Fill;
            btnClearTeam.FlatAppearance.BorderSize = 0;
            btnClearTeam.FlatStyle = FlatStyle.Flat;
            btnClearTeam.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearTeam.ForeColor = Color.White;
            btnClearTeam.Margin = new Padding(5, 4, 0, 0);
            btnClearTeam.Name = "btnClearTeam";
            btnClearTeam.TabIndex = 3;
            btnClearTeam.Text = "Làm mới";
            btnClearTeam.UseVisualStyleBackColor = false;
            btnClearTeam.Click += btnClearTeam_Click;

            // pnlTeamRoster (Fill remaining bottom height)
            pnlTeamRoster.BackColor = Color.FromArgb(24, 24, 32);
            pnlTeamRoster.Controls.Add(dgvTeamRoster);
            pnlTeamRoster.Controls.Add(lblTeamRosterTitle);
            pnlTeamRoster.Controls.Add(pnlTeamRosterDivider);
            pnlTeamRoster.Dock = DockStyle.Fill;
            pnlTeamRoster.Location = new Point(0, 360);
            pnlTeamRoster.Name = "pnlTeamRoster";
            pnlTeamRoster.Padding = new Padding(16, 4, 16, 14);
            pnlTeamRoster.Size = new Size(335, 210);
            pnlTeamRoster.TabIndex = 1;

            pnlTeamRosterDivider.BackColor = Color.FromArgb(42, 42, 53);
            pnlTeamRosterDivider.Dock = DockStyle.Top;
            pnlTeamRosterDivider.Location = new Point(16, 4);
            pnlTeamRosterDivider.Name = "pnlTeamRosterDivider";
            pnlTeamRosterDivider.Size = new Size(303, 1);
            pnlTeamRosterDivider.TabIndex = 0;

            lblTeamRosterTitle.Dock = DockStyle.Top;
            lblTeamRosterTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTeamRosterTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblTeamRosterTitle.Location = new Point(16, 5);
            lblTeamRosterTitle.Name = "lblTeamRosterTitle";
            lblTeamRosterTitle.Padding = new Padding(0, 8, 0, 6);
            lblTeamRosterTitle.Size = new Size(303, 32);
            lblTeamRosterTitle.TabIndex = 1;
            lblTeamRosterTitle.Text = "ĐỘI HÌNH HIỆN TẠI";

            dgvTeamRoster.Dock = DockStyle.Fill;
            dgvTeamRoster.Location = new Point(16, 37);
            dgvTeamRoster.Name = "dgvTeamRoster";
            dgvTeamRoster.Size = new Size(303, 159);
            dgvTeamRoster.TabIndex = 2;

            // pnlTeamSpacer
            pnlTeamSpacer.BackColor = Color.FromArgb(11, 11, 15);
            pnlTeamSpacer.Dock = DockStyle.Right;
            pnlTeamSpacer.Location = new Point(649, 8);
            pnlTeamSpacer.Name = "pnlTeamSpacer";
            pnlTeamSpacer.Size = new Size(12, 570);
            pnlTeamSpacer.TabIndex = 1;

            // pnlTeamList (Left)
            pnlTeamList.BackColor = Color.FromArgb(24, 24, 32);
            pnlTeamList.Controls.Add(dgvTeams);
            pnlTeamList.Controls.Add(pnlTeamFooter);
            pnlTeamList.Controls.Add(pnlTeamSearch);
            pnlTeamList.Dock = DockStyle.Fill;
            pnlTeamList.Location = new Point(2, 8);
            pnlTeamList.Name = "pnlTeamList";
            pnlTeamList.Padding = new Padding(14);
            pnlTeamList.Size = new Size(647, 570);
            pnlTeamList.TabIndex = 0;

            pnlTeamSearch.BackColor = Color.FromArgb(24, 24, 32);
            pnlTeamSearch.Controls.Add(btnExportTeams);
            pnlTeamSearch.Controls.Add(btnResetTeamSearch);
            pnlTeamSearch.Controls.Add(cboFilterTeamRegion);
            pnlTeamSearch.Controls.Add(txtSearchTeam);
            pnlTeamSearch.Controls.Add(lblTeamListTitle);
            pnlTeamSearch.Dock = DockStyle.Top;
            pnlTeamSearch.Location = new Point(14, 14);
            pnlTeamSearch.Name = "pnlTeamSearch";
            pnlTeamSearch.Size = new Size(619, 74);
            pnlTeamSearch.TabIndex = 0;

            lblTeamListTitle.AutoSize = true;
            lblTeamListTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTeamListTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblTeamListTitle.Location = new Point(0, 2);
            lblTeamListTitle.Name = "lblTeamListTitle";
            lblTeamListTitle.Size = new Size(165, 20);
            lblTeamListTitle.TabIndex = 0;
            lblTeamListTitle.Text = "DANH SÁCH ĐỘI TUYỂN";

            btnExportTeams.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportTeams.BackColor = Color.FromArgb(238, 242, 255);
            btnExportTeams.Cursor = Cursors.Hand;
            btnExportTeams.FlatAppearance.BorderSize = 0;
            btnExportTeams.FlatStyle = FlatStyle.Flat;
            btnExportTeams.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportTeams.ForeColor = Color.FromArgb(79, 70, 229);
            btnExportTeams.Location = new Point(525, 0);
            btnExportTeams.Name = "btnExportTeams";
            btnExportTeams.Size = new Size(94, 26);
            btnExportTeams.TabIndex = 4;
            btnExportTeams.Text = "Xuất CSV";
            btnExportTeams.UseVisualStyleBackColor = false;
            btnExportTeams.Click += btnExportTeams_Click;

            txtSearchTeam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchTeam.BorderStyle = BorderStyle.FixedSingle;
            txtSearchTeam.Font = new Font("Segoe UI", 9.5F);
            txtSearchTeam.Location = new Point(0, 34);
            txtSearchTeam.Name = "txtSearchTeam";
            txtSearchTeam.PlaceholderText = "Tìm theo tên đội, tag hoặc HLV...";
            txtSearchTeam.Size = new Size(375, 24);
            txtSearchTeam.TabIndex = 1;
            txtSearchTeam.TextChanged += txtSearchTeam_TextChanged;

            cboFilterTeamRegion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterTeamRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterTeamRegion.Font = new Font("Segoe UI", 9.5F);
            cboFilterTeamRegion.FormattingEnabled = true;
            cboFilterTeamRegion.Location = new Point(383, 34);
            cboFilterTeamRegion.Name = "cboFilterTeamRegion";
            cboFilterTeamRegion.Size = new Size(148, 24);
            cboFilterTeamRegion.TabIndex = 2;
            cboFilterTeamRegion.SelectedIndexChanged += cboFilterTeamRegion_SelectedIndexChanged;

            btnResetTeamSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetTeamSearch.BackColor = Color.FromArgb(241, 245, 249);
            btnResetTeamSearch.Cursor = Cursors.Hand;
            btnResetTeamSearch.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetTeamSearch.FlatStyle = FlatStyle.Flat;
            btnResetTeamSearch.Font = new Font("Segoe UI", 9F);
            btnResetTeamSearch.ForeColor = Color.FromArgb(51, 65, 85);
            btnResetTeamSearch.Location = new Point(539, 33);
            btnResetTeamSearch.Name = "btnResetTeamSearch";
            btnResetTeamSearch.Size = new Size(80, 26);
            btnResetTeamSearch.TabIndex = 3;
            btnResetTeamSearch.Text = "Xóa lọc";
            btnResetTeamSearch.UseVisualStyleBackColor = false;
            btnResetTeamSearch.Click += btnResetTeamSearch_Click;

            pnlTeamFooter.BackColor = Color.FromArgb(18, 18, 24);
            pnlTeamFooter.Controls.Add(lblTeamSummary);
            pnlTeamFooter.Dock = DockStyle.Bottom;
            pnlTeamFooter.Location = new Point(14, 524);
            pnlTeamFooter.Name = "pnlTeamFooter";
            pnlTeamFooter.Padding = new Padding(10, 0, 10, 0);
            pnlTeamFooter.Size = new Size(619, 32);
            pnlTeamFooter.TabIndex = 2;

            lblTeamSummary.Dock = DockStyle.Fill;
            lblTeamSummary.Font = new Font("Segoe UI", 8.5F);
            lblTeamSummary.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamSummary.Location = new Point(10, 0);
            lblTeamSummary.Name = "lblTeamSummary";
            lblTeamSummary.Size = new Size(599, 32);
            lblTeamSummary.TabIndex = 0;
            lblTeamSummary.Text = "Hiển thị 0 đội tuyển";
            lblTeamSummary.TextAlign = ContentAlignment.MiddleLeft;

            dgvTeams.Dock = DockStyle.Fill;
            dgvTeams.Location = new Point(14, 88);
            dgvTeams.Name = "dgvTeams";
            dgvTeams.Size = new Size(619, 436);
            dgvTeams.TabIndex = 1;
            dgvTeams.CellClick += dgvTeams_CellClick;

            // ==================== TAB PLAYERS ====================
            tabPlayers.BackColor = Color.FromArgb(11, 11, 15);
            tabPlayers.Controls.Add(pnlPlayerList);
            tabPlayers.Controls.Add(pnlPlayerSpacer);
            tabPlayers.Controls.Add(pnlPlayerForm);
            tabPlayers.Location = new Point(4, 42);
            tabPlayers.Name = "tabPlayers";
            tabPlayers.Padding = new Padding(0, 10, 0, 0);
            tabPlayers.Size = new Size(998, 576);
            tabPlayers.TabIndex = 1;
            tabPlayers.Text = "Quản lý Tuyển thủ";

            // pnlPlayerForm (Right)
            pnlPlayerForm.BackColor = Color.FromArgb(24, 24, 32);
            pnlPlayerForm.Padding = new Padding(1);
            pnlPlayerForm.Controls.Add(pnlPlayerCardWrap);
            pnlPlayerForm.Controls.Add(pnlPlayerInputs);
            pnlPlayerForm.Dock = DockStyle.Right;
            pnlPlayerForm.Location = new Point(661, 8);
            pnlPlayerForm.Name = "pnlPlayerForm";
            pnlPlayerForm.Size = new Size(335, 570);
            pnlPlayerForm.TabIndex = 2;

            // pnlPlayerInputs (Top)
            pnlPlayerInputs.BackColor = Color.FromArgb(24, 24, 32);
            pnlPlayerInputs.Controls.Add(tlpPlayerButtons);
            pnlPlayerInputs.Controls.Add(cboPlayerTeam);
            pnlPlayerInputs.Controls.Add(lblPlayerTeam);
            pnlPlayerInputs.Controls.Add(numPlayerAge);
            pnlPlayerInputs.Controls.Add(lblPlayerAge);
            pnlPlayerInputs.Controls.Add(cboPlayerRole);
            pnlPlayerInputs.Controls.Add(lblPlayerRole);
            pnlPlayerInputs.Controls.Add(txtPlayerFullName);
            pnlPlayerInputs.Controls.Add(lblPlayerFullName);
            pnlPlayerInputs.Controls.Add(txtPlayerIgn);
            pnlPlayerInputs.Controls.Add(lblPlayerIgn);
            pnlPlayerInputs.Controls.Add(lblPlayerFormTitle);
            pnlPlayerInputs.Dock = DockStyle.Top;
            pnlPlayerInputs.Location = new Point(0, 0);
            pnlPlayerInputs.Name = "pnlPlayerInputs";
            pnlPlayerInputs.Size = new Size(335, 404);
            pnlPlayerInputs.TabIndex = 0;

            lblPlayerFormTitle.AutoSize = true;
            lblPlayerFormTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPlayerFormTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblPlayerFormTitle.Location = new Point(16, 14);
            lblPlayerFormTitle.Name = "lblPlayerFormTitle";
            lblPlayerFormTitle.Size = new Size(165, 20);
            lblPlayerFormTitle.TabIndex = 0;
            lblPlayerFormTitle.Text = "THÔNG TIN TUYỂN THỦ";

            lblPlayerIgn.AutoSize = true;
            lblPlayerIgn.Font = new Font("Segoe UI", 9F);
            lblPlayerIgn.ForeColor = Color.FromArgb(156, 163, 175);
            lblPlayerIgn.Location = new Point(16, 44);
            lblPlayerIgn.Name = "lblPlayerIgn";
            lblPlayerIgn.Size = new Size(131, 15);
            lblPlayerIgn.TabIndex = 1;
            lblPlayerIgn.Text = "Tên thi đấu / IGN (*)";

            txtPlayerIgn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPlayerIgn.BorderStyle = BorderStyle.FixedSingle;
            txtPlayerIgn.Font = new Font("Segoe UI", 9.5F);
            txtPlayerIgn.Location = new Point(16, 62);
            txtPlayerIgn.Name = "txtPlayerIgn";
            txtPlayerIgn.PlaceholderText = "VD: Levi, Faker...";
            txtPlayerIgn.Size = new Size(303, 24);
            txtPlayerIgn.TabIndex = 2;

            lblPlayerFullName.AutoSize = true;
            lblPlayerFullName.Font = new Font("Segoe UI", 9F);
            lblPlayerFullName.ForeColor = Color.FromArgb(156, 163, 175);
            lblPlayerFullName.Location = new Point(16, 94);
            lblPlayerFullName.Name = "lblPlayerFullName";
            lblPlayerFullName.Size = new Size(60, 15);
            lblPlayerFullName.TabIndex = 3;
            lblPlayerFullName.Text = "Họ và tên";

            txtPlayerFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPlayerFullName.BorderStyle = BorderStyle.FixedSingle;
            txtPlayerFullName.Font = new Font("Segoe UI", 9.5F);
            txtPlayerFullName.Location = new Point(16, 112);
            txtPlayerFullName.Name = "txtPlayerFullName";
            txtPlayerFullName.PlaceholderText = "VD: Đỗ Duy Khánh";
            txtPlayerFullName.Size = new Size(303, 24);
            txtPlayerFullName.TabIndex = 4;

            lblPlayerRole.AutoSize = true;
            lblPlayerRole.Font = new Font("Segoe UI", 9F);
            lblPlayerRole.ForeColor = Color.FromArgb(156, 163, 175);
            lblPlayerRole.Location = new Point(16, 144);
            lblPlayerRole.Name = "lblPlayerRole";
            lblPlayerRole.Size = new Size(80, 15);
            lblPlayerRole.TabIndex = 5;
            lblPlayerRole.Text = "Vị trí thi đấu";

            cboPlayerRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboPlayerRole.Font = new Font("Segoe UI", 9.5F);
            cboPlayerRole.FormattingEnabled = true;
            cboPlayerRole.Items.AddRange(["Top", "Jungle", "Mid", "ADC", "Support", "Duelist", "Initiator", "Controller", "Sentinel", "Flex", "Dự bị"]);
            cboPlayerRole.Location = new Point(16, 162);
            cboPlayerRole.Name = "cboPlayerRole";
            cboPlayerRole.Size = new Size(192, 24);
            cboPlayerRole.TabIndex = 6;

            lblPlayerAge.AutoSize = true;
            lblPlayerAge.Font = new Font("Segoe UI", 9F);
            lblPlayerAge.ForeColor = Color.FromArgb(156, 163, 175);
            lblPlayerAge.Location = new Point(218, 144);
            lblPlayerAge.Name = "lblPlayerAge";
            lblPlayerAge.Size = new Size(31, 15);
            lblPlayerAge.TabIndex = 7;
            lblPlayerAge.Text = "Tuổi";

            numPlayerAge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numPlayerAge.BorderStyle = BorderStyle.FixedSingle;
            numPlayerAge.Font = new Font("Segoe UI", 9.5F);
            numPlayerAge.Location = new Point(218, 162);
            numPlayerAge.Maximum = new decimal([60, 0, 0, 0]);
            numPlayerAge.Minimum = new decimal([14, 0, 0, 0]);
            numPlayerAge.Name = "numPlayerAge";
            numPlayerAge.Size = new Size(101, 24);
            numPlayerAge.TabIndex = 8;
            numPlayerAge.Value = new decimal([20, 0, 0, 0]);

            lblPlayerTeam.AutoSize = true;
            lblPlayerTeam.Font = new Font("Segoe UI", 9F);
            lblPlayerTeam.ForeColor = Color.FromArgb(156, 163, 175);
            lblPlayerTeam.Location = new Point(16, 194);
            lblPlayerTeam.Name = "lblPlayerTeam";
            lblPlayerTeam.Size = new Size(79, 15);
            lblPlayerTeam.TabIndex = 9;
            lblPlayerTeam.Text = "Đội chủ quản";

            cboPlayerTeam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboPlayerTeam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPlayerTeam.Font = new Font("Segoe UI", 9.5F);
            cboPlayerTeam.FormattingEnabled = true;
            cboPlayerTeam.Location = new Point(16, 212);
            cboPlayerTeam.Name = "cboPlayerTeam";
            cboPlayerTeam.Size = new Size(303, 24);
            cboPlayerTeam.TabIndex = 10;

            // tlpPlayerButtons
            tlpPlayerButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpPlayerButtons.ColumnCount = 2;
            tlpPlayerButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpPlayerButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpPlayerButtons.Controls.Add(btnAddPlayer, 0, 0);
            tlpPlayerButtons.Controls.Add(btnUpdatePlayer, 1, 0);
            tlpPlayerButtons.Controls.Add(btnDeletePlayer, 0, 1);
            tlpPlayerButtons.Controls.Add(btnClearPlayer, 1, 1);
            tlpPlayerButtons.Location = new Point(16, 250);
            tlpPlayerButtons.Name = "tlpPlayerButtons";
            tlpPlayerButtons.RowCount = 2;
            tlpPlayerButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpPlayerButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpPlayerButtons.Size = new Size(303, 94);
            tlpPlayerButtons.TabIndex = 11;

            btnAddPlayer.BackColor = Color.FromArgb(37, 99, 235);
            btnAddPlayer.Cursor = Cursors.Hand;
            btnAddPlayer.Dock = DockStyle.Fill;
            btnAddPlayer.FlatAppearance.BorderSize = 0;
            btnAddPlayer.FlatStyle = FlatStyle.Flat;
            btnAddPlayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddPlayer.ForeColor = Color.White;
            btnAddPlayer.Margin = new Padding(0, 0, 5, 6);
            btnAddPlayer.Name = "btnAddPlayer";
            btnAddPlayer.TabIndex = 0;
            btnAddPlayer.Text = "Thêm tuyển thủ";
            btnAddPlayer.UseVisualStyleBackColor = false;
            btnAddPlayer.Click += btnAddPlayer_Click;

            btnUpdatePlayer.BackColor = Color.FromArgb(22, 163, 74);
            btnUpdatePlayer.Cursor = Cursors.Hand;
            btnUpdatePlayer.Dock = DockStyle.Fill;
            btnUpdatePlayer.FlatAppearance.BorderSize = 0;
            btnUpdatePlayer.FlatStyle = FlatStyle.Flat;
            btnUpdatePlayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdatePlayer.ForeColor = Color.White;
            btnUpdatePlayer.Margin = new Padding(5, 0, 0, 6);
            btnUpdatePlayer.Name = "btnUpdatePlayer";
            btnUpdatePlayer.TabIndex = 1;
            btnUpdatePlayer.Text = "Cập nhật";
            btnUpdatePlayer.UseVisualStyleBackColor = false;
            btnUpdatePlayer.Click += btnUpdatePlayer_Click;

            btnDeletePlayer.BackColor = Color.FromArgb(220, 38, 38);
            btnDeletePlayer.Cursor = Cursors.Hand;
            btnDeletePlayer.Dock = DockStyle.Fill;
            btnDeletePlayer.FlatAppearance.BorderSize = 0;
            btnDeletePlayer.FlatStyle = FlatStyle.Flat;
            btnDeletePlayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeletePlayer.ForeColor = Color.White;
            btnDeletePlayer.Margin = new Padding(0, 4, 5, 0);
            btnDeletePlayer.Name = "btnDeletePlayer";
            btnDeletePlayer.TabIndex = 2;
            btnDeletePlayer.Text = "Xóa";
            btnDeletePlayer.UseVisualStyleBackColor = false;
            btnDeletePlayer.Click += btnDeletePlayer_Click;

            btnClearPlayer.BackColor = Color.FromArgb(100, 116, 139);
            btnClearPlayer.Cursor = Cursors.Hand;
            btnClearPlayer.Dock = DockStyle.Fill;
            btnClearPlayer.FlatAppearance.BorderSize = 0;
            btnClearPlayer.FlatStyle = FlatStyle.Flat;
            btnClearPlayer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearPlayer.ForeColor = Color.White;
            btnClearPlayer.Margin = new Padding(5, 4, 0, 0);
            btnClearPlayer.Name = "btnClearPlayer";
            btnClearPlayer.TabIndex = 3;
            btnClearPlayer.Text = "Làm mới";
            btnClearPlayer.UseVisualStyleBackColor = false;
            btnClearPlayer.Click += btnClearPlayer_Click;

            // pnlPlayerCardWrap (Fill remaining bottom height)
            pnlPlayerCardWrap.BackColor = Color.FromArgb(24, 24, 32);
            pnlPlayerCardWrap.Controls.Add(pnlPlayerCard);
            pnlPlayerCardWrap.Dock = DockStyle.Fill;
            pnlPlayerCardWrap.Location = new Point(0, 360);
            pnlPlayerCardWrap.Name = "pnlPlayerCardWrap";
            pnlPlayerCardWrap.Padding = new Padding(16, 0, 16, 14);
            pnlPlayerCardWrap.Size = new Size(335, 210);
            pnlPlayerCardWrap.TabIndex = 1;

            // Adjust pnlPlayerInputs height so card fills nicely right below buttons
            pnlPlayerInputs.Size = new Size(335, 360);

            pnlPlayerCard.BackColor = Color.FromArgb(22, 17, 20);
            pnlPlayerCard.Controls.Add(lblCardExtra);
            pnlPlayerCard.Controls.Add(lblCardTeam);
            pnlPlayerCard.Controls.Add(lblCardRoleAge);
            pnlPlayerCard.Controls.Add(lblCardIgn);
            pnlPlayerCard.Controls.Add(lblCardBadge);
            pnlPlayerCard.Dock = DockStyle.Fill;
            pnlPlayerCard.Location = new Point(16, 0);
            pnlPlayerCard.Name = "pnlPlayerCard";
            pnlPlayerCard.Padding = new Padding(16, 14, 16, 14);
            pnlPlayerCard.Size = new Size(303, 196);
            pnlPlayerCard.TabIndex = 0;

            lblCardBadge.AutoSize = true;
            lblCardBadge.BackColor = Color.Transparent;
            lblCardBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCardBadge.ForeColor = Color.FromArgb(255, 42, 59);
            lblCardBadge.Location = new Point(16, 14);
            lblCardBadge.Name = "lblCardBadge";
            lblCardBadge.Size = new Size(125, 13);
            lblCardBadge.TabIndex = 0;
            lblCardBadge.Text = "// HỒ SƠ TUYỂN THỦ";

            lblCardIgn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCardIgn.BackColor = Color.Transparent;
            lblCardIgn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCardIgn.ForeColor = Color.FromArgb(248, 249, 250);
            lblCardIgn.Location = new Point(15, 34);
            lblCardIgn.Name = "lblCardIgn";
            lblCardIgn.Size = new Size(272, 32);
            lblCardIgn.TabIndex = 1;
            lblCardIgn.Text = "Chọn tuyển thủ";

            lblCardRoleAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCardRoleAge.BackColor = Color.Transparent;
            lblCardRoleAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCardRoleAge.ForeColor = Color.FromArgb(16, 185, 129);
            lblCardRoleAge.Location = new Point(16, 70);
            lblCardRoleAge.Name = "lblCardRoleAge";
            lblCardRoleAge.Size = new Size(271, 20);
            lblCardRoleAge.TabIndex = 2;
            lblCardRoleAge.Text = "Vị trí: —  •  Tuổi: —";

            lblCardTeam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCardTeam.BackColor = Color.Transparent;
            lblCardTeam.Font = new Font("Segoe UI", 9F);
            lblCardTeam.ForeColor = Color.FromArgb(245, 245, 247);
            lblCardTeam.Location = new Point(16, 96);
            lblCardTeam.Name = "lblCardTeam";
            lblCardTeam.Size = new Size(271, 20);
            lblCardTeam.TabIndex = 3;
            lblCardTeam.Text = "Đội chủ quản: —";

            lblCardExtra.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblCardExtra.BackColor = Color.Transparent;
            lblCardExtra.Font = new Font("Segoe UI", 8.5F);
            lblCardExtra.ForeColor = Color.FromArgb(156, 163, 175);
            lblCardExtra.Location = new Point(16, 122);
            lblCardExtra.Name = "lblCardExtra";
            lblCardExtra.Size = new Size(271, 58);
            lblCardExtra.TabIndex = 4;
            lblCardExtra.Text = "Nhấp vào một dòng trong bảng bên trái để xem thông tin chi tiết và đồng đội.";

            // pnlPlayerSpacer
            pnlPlayerSpacer.BackColor = Color.FromArgb(11, 11, 15);
            pnlPlayerSpacer.Dock = DockStyle.Right;
            pnlPlayerSpacer.Location = new Point(649, 8);
            pnlPlayerSpacer.Name = "pnlPlayerSpacer";
            pnlPlayerSpacer.Size = new Size(12, 570);
            pnlPlayerSpacer.TabIndex = 1;

            // pnlPlayerList (Left)
            pnlPlayerList.BackColor = Color.FromArgb(24, 24, 32);
            pnlPlayerList.Controls.Add(dgvPlayers);
            pnlPlayerList.Controls.Add(pnlPlayerFooter);
            pnlPlayerList.Controls.Add(pnlPlayerSearch);
            pnlPlayerList.Dock = DockStyle.Fill;
            pnlPlayerList.Location = new Point(2, 8);
            pnlPlayerList.Name = "pnlPlayerList";
            pnlPlayerList.Padding = new Padding(14);
            pnlPlayerList.Size = new Size(647, 570);
            pnlPlayerList.TabIndex = 0;

            pnlPlayerSearch.BackColor = Color.FromArgb(24, 24, 32);
            pnlPlayerSearch.Controls.Add(btnExportPlayers);
            pnlPlayerSearch.Controls.Add(btnResetPlayerSearch);
            pnlPlayerSearch.Controls.Add(cboFilterRole);
            pnlPlayerSearch.Controls.Add(cboFilterTeam);
            pnlPlayerSearch.Controls.Add(txtSearchPlayer);
            pnlPlayerSearch.Controls.Add(lblPlayerListTitle);
            pnlPlayerSearch.Dock = DockStyle.Top;
            pnlPlayerSearch.Location = new Point(14, 14);
            pnlPlayerSearch.Name = "pnlPlayerSearch";
            pnlPlayerSearch.Size = new Size(619, 74);
            pnlPlayerSearch.TabIndex = 0;

            lblPlayerListTitle.AutoSize = true;
            lblPlayerListTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPlayerListTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblPlayerListTitle.Location = new Point(0, 2);
            lblPlayerListTitle.Name = "lblPlayerListTitle";
            lblPlayerListTitle.Size = new Size(165, 20);
            lblPlayerListTitle.TabIndex = 0;
            lblPlayerListTitle.Text = "DANH SÁCH TUYỂN THỦ";

            btnExportPlayers.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportPlayers.BackColor = Color.FromArgb(238, 242, 255);
            btnExportPlayers.Cursor = Cursors.Hand;
            btnExportPlayers.FlatAppearance.BorderSize = 0;
            btnExportPlayers.FlatStyle = FlatStyle.Flat;
            btnExportPlayers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportPlayers.ForeColor = Color.FromArgb(79, 70, 229);
            btnExportPlayers.Location = new Point(525, 0);
            btnExportPlayers.Name = "btnExportPlayers";
            btnExportPlayers.Size = new Size(94, 26);
            btnExportPlayers.TabIndex = 5;
            btnExportPlayers.Text = "Xuất CSV";
            btnExportPlayers.UseVisualStyleBackColor = false;
            btnExportPlayers.Click += btnExportPlayers_Click;

            txtSearchPlayer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchPlayer.BorderStyle = BorderStyle.FixedSingle;
            txtSearchPlayer.Font = new Font("Segoe UI", 9.5F);
            txtSearchPlayer.Location = new Point(0, 34);
            txtSearchPlayer.Name = "txtSearchPlayer";
            txtSearchPlayer.PlaceholderText = "Tìm theo IGN hoặc họ tên...";
            txtSearchPlayer.Size = new Size(240, 24);
            txtSearchPlayer.TabIndex = 1;
            txtSearchPlayer.TextChanged += txtSearchPlayer_TextChanged;

            cboFilterTeam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterTeam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterTeam.Font = new Font("Segoe UI", 9.5F);
            cboFilterTeam.FormattingEnabled = true;
            cboFilterTeam.Location = new Point(248, 34);
            cboFilterTeam.Name = "cboFilterTeam";
            cboFilterTeam.Size = new Size(154, 24);
            cboFilterTeam.TabIndex = 2;
            cboFilterTeam.SelectedIndexChanged += cboFilterTeam_SelectedIndexChanged;

            cboFilterRole.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterRole.Font = new Font("Segoe UI", 9.5F);
            cboFilterRole.FormattingEnabled = true;
            cboFilterRole.Location = new Point(409, 34);
            cboFilterRole.Name = "cboFilterRole";
            cboFilterRole.Size = new Size(122, 24);
            cboFilterRole.TabIndex = 3;
            cboFilterRole.SelectedIndexChanged += cboFilterRole_SelectedIndexChanged;

            btnResetPlayerSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetPlayerSearch.BackColor = Color.FromArgb(241, 245, 249);
            btnResetPlayerSearch.Cursor = Cursors.Hand;
            btnResetPlayerSearch.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetPlayerSearch.FlatStyle = FlatStyle.Flat;
            btnResetPlayerSearch.Font = new Font("Segoe UI", 9F);
            btnResetPlayerSearch.ForeColor = Color.FromArgb(51, 65, 85);
            btnResetPlayerSearch.Location = new Point(539, 33);
            btnResetPlayerSearch.Name = "btnResetPlayerSearch";
            btnResetPlayerSearch.Size = new Size(80, 26);
            btnResetPlayerSearch.TabIndex = 4;
            btnResetPlayerSearch.Text = "Xóa lọc";
            btnResetPlayerSearch.UseVisualStyleBackColor = false;
            btnResetPlayerSearch.Click += btnResetPlayerSearch_Click;

            pnlPlayerFooter.BackColor = Color.FromArgb(18, 18, 24);
            pnlPlayerFooter.Controls.Add(lblPlayerSummary);
            pnlPlayerFooter.Dock = DockStyle.Bottom;
            pnlPlayerFooter.Location = new Point(14, 524);
            pnlPlayerFooter.Name = "pnlPlayerFooter";
            pnlPlayerFooter.Padding = new Padding(10, 0, 10, 0);
            pnlPlayerFooter.Size = new Size(619, 32);
            pnlPlayerFooter.TabIndex = 2;

            lblPlayerSummary.Dock = DockStyle.Fill;
            lblPlayerSummary.Font = new Font("Segoe UI", 8.5F);
            lblPlayerSummary.ForeColor = Color.FromArgb(156, 163, 175);
            lblPlayerSummary.Location = new Point(10, 0);
            lblPlayerSummary.Name = "lblPlayerSummary";
            lblPlayerSummary.Size = new Size(599, 32);
            lblPlayerSummary.TabIndex = 0;
            lblPlayerSummary.Text = "Hiển thị 0 tuyển thủ";
            lblPlayerSummary.TextAlign = ContentAlignment.MiddleLeft;

            dgvPlayers.Dock = DockStyle.Fill;
            dgvPlayers.Location = new Point(14, 88);
            dgvPlayers.Name = "dgvPlayers";
            dgvPlayers.Size = new Size(619, 436);
            dgvPlayers.TabIndex = 1;
            dgvPlayers.CellClick += dgvPlayers_CellClick;

            // FrmTeamPlayer
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 11, 15);
            ClientSize = new Size(1006, 622);
            Controls.Add(tabMain);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(245, 245, 247);
            Name = "FrmTeamPlayer";
            Text = "Quản lý Đội tuyển & Tuyển thủ";
            Load += FrmTeamPlayer_Load;

            tabMain.ResumeLayout(false);
            tabTeams.ResumeLayout(false);
            pnlTeamList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTeams).EndInit();
            pnlTeamFooter.ResumeLayout(false);
            pnlTeamSearch.ResumeLayout(false);
            pnlTeamSearch.PerformLayout();
            pnlTeamForm.ResumeLayout(false);
            pnlTeamRoster.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTeamRoster).EndInit();
            pnlTeamInputs.ResumeLayout(false);
            pnlTeamInputs.PerformLayout();
            tlpTeamButtons.ResumeLayout(false);
            tabPlayers.ResumeLayout(false);
            pnlPlayerList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlayers).EndInit();
            pnlPlayerFooter.ResumeLayout(false);
            pnlPlayerSearch.ResumeLayout(false);
            pnlPlayerSearch.PerformLayout();
            pnlPlayerForm.ResumeLayout(false);
            pnlPlayerCardWrap.ResumeLayout(false);
            pnlPlayerCard.ResumeLayout(false);
            pnlPlayerCard.PerformLayout();
            pnlPlayerInputs.ResumeLayout(false);
            pnlPlayerInputs.PerformLayout();
            tlpPlayerButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numPlayerAge).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private EsportTabControl tabMain = null!;
        private TabPage tabTeams = null!;
        private Panel pnlTeamList = null!;
        private Panel pnlTeamSearch = null!;
        private Label lblTeamListTitle = null!;
        private TextBox txtSearchTeam = null!;
        private ComboBox cboFilterTeamRegion = null!;
        private Button btnResetTeamSearch = null!;
        private Button btnExportTeams = null!;
        private DataGridView dgvTeams = null!;
        private Panel pnlTeamFooter = null!;
        private Label lblTeamSummary = null!;
        private Panel pnlTeamSpacer = null!;
        private Panel pnlTeamForm = null!;
        private Panel pnlTeamInputs = null!;
        private Label lblTeamFormTitle = null!;
        private Label lblTeamName = null!;
        private TextBox txtTeamName = null!;
        private Label lblTeamTag = null!;
        private TextBox txtTeamTag = null!;
        private Label lblTeamRegion = null!;
        private ComboBox cboTeamRegion = null!;
        private Label lblTeamCoach = null!;
        private TextBox txtTeamCoach = null!;
        private TableLayoutPanel tlpTeamButtons = null!;
        private Button btnAddTeam = null!;
        private Button btnUpdateTeam = null!;
        private Button btnDeleteTeam = null!;
        private Button btnClearTeam = null!;
        private Panel pnlTeamRoster = null!;
        private Panel pnlTeamRosterDivider = null!;
        private Label lblTeamRosterTitle = null!;
        private DataGridView dgvTeamRoster = null!;

        private TabPage tabPlayers = null!;
        private Panel pnlPlayerList = null!;
        private Panel pnlPlayerSearch = null!;
        private Label lblPlayerListTitle = null!;
        private TextBox txtSearchPlayer = null!;
        private ComboBox cboFilterTeam = null!;
        private ComboBox cboFilterRole = null!;
        private Button btnResetPlayerSearch = null!;
        private Button btnExportPlayers = null!;
        private DataGridView dgvPlayers = null!;
        private Panel pnlPlayerFooter = null!;
        private Label lblPlayerSummary = null!;
        private Panel pnlPlayerSpacer = null!;
        private Panel pnlPlayerForm = null!;
        private Panel pnlPlayerInputs = null!;
        private Label lblPlayerFormTitle = null!;
        private Label lblPlayerIgn = null!;
        private TextBox txtPlayerIgn = null!;
        private Label lblPlayerFullName = null!;
        private TextBox txtPlayerFullName = null!;
        private Label lblPlayerRole = null!;
        private ComboBox cboPlayerRole = null!;
        private Label lblPlayerAge = null!;
        private NumericUpDown numPlayerAge = null!;
        private Label lblPlayerTeam = null!;
        private ComboBox cboPlayerTeam = null!;
        private TableLayoutPanel tlpPlayerButtons = null!;
        private Button btnAddPlayer = null!;
        private Button btnUpdatePlayer = null!;
        private Button btnDeletePlayer = null!;
        private Button btnClearPlayer = null!;
        private Panel pnlPlayerCardWrap = null!;
        private Panel pnlPlayerCard = null!;
        private Label lblCardBadge = null!;
        private Label lblCardIgn = null!;
        private Label lblCardRoleAge = null!;
        private Label lblCardTeam = null!;
        private Label lblCardExtra = null!;
    }
}
