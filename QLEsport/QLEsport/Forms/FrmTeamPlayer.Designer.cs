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
            tabMain = new TabControl();
            tabTeams = new TabPage();
            pnlTeamList = new Panel();
            dgvTeams = new DataGridView();
            pnlTeamSearch = new Panel();
            btnResetTeamSearch = new Button();
            txtSearchTeam = new TextBox();
            lblTeamListTitle = new Label();
            pnlTeamSpacer = new Panel();
            pnlTeamForm = new Panel();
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
            pnlPlayerSearch = new Panel();
            btnResetPlayerSearch = new Button();
            cboFilterTeam = new ComboBox();
            txtSearchPlayer = new TextBox();
            lblPlayerListTitle = new Label();
            pnlPlayerSpacer = new Panel();
            pnlPlayerForm = new Panel();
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
            pnlTeamSearch.SuspendLayout();
            pnlTeamForm.SuspendLayout();
            tlpTeamButtons.SuspendLayout();
            tabPlayers.SuspendLayout();
            pnlPlayerList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPlayers).BeginInit();
            pnlPlayerSearch.SuspendLayout();
            pnlPlayerForm.SuspendLayout();
            tlpPlayerButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPlayerAge).BeginInit();
            SuspendLayout();

            // tabMain
            tabMain.Controls.Add(tabTeams);
            tabMain.Controls.Add(tabPlayers);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            tabMain.ItemSize = new Size(170, 36);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(960, 620);
            tabMain.TabIndex = 0;

            // ==================== TAB TEAMS ====================
            tabTeams.BackColor = Color.FromArgb(241, 245, 249);
            tabTeams.Controls.Add(pnlTeamList);
            tabTeams.Controls.Add(pnlTeamSpacer);
            tabTeams.Controls.Add(pnlTeamForm);
            tabTeams.Location = new Point(4, 40);
            tabTeams.Name = "tabTeams";
            tabTeams.Padding = new Padding(4, 10, 4, 4);
            tabTeams.Size = new Size(952, 576);
            tabTeams.TabIndex = 0;
            tabTeams.Text = "Quản lý Đội tuyển";

            // pnlTeamForm (Right)
            pnlTeamForm.AutoScroll = true;
            pnlTeamForm.BackColor = Color.White;
            pnlTeamForm.Controls.Add(tlpTeamButtons);
            pnlTeamForm.Controls.Add(txtTeamCoach);
            pnlTeamForm.Controls.Add(lblTeamCoach);
            pnlTeamForm.Controls.Add(cboTeamRegion);
            pnlTeamForm.Controls.Add(lblTeamRegion);
            pnlTeamForm.Controls.Add(txtTeamTag);
            pnlTeamForm.Controls.Add(lblTeamTag);
            pnlTeamForm.Controls.Add(txtTeamName);
            pnlTeamForm.Controls.Add(lblTeamName);
            pnlTeamForm.Controls.Add(lblTeamFormTitle);
            pnlTeamForm.Dock = DockStyle.Right;
            pnlTeamForm.Location = new Point(638, 10);
            pnlTeamForm.Name = "pnlTeamForm";
            pnlTeamForm.Padding = new Padding(18);
            pnlTeamForm.Size = new Size(310, 562);
            pnlTeamForm.TabIndex = 2;

            lblTeamFormTitle.AutoSize = true;
            lblTeamFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTeamFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTeamFormTitle.Location = new Point(18, 18);
            lblTeamFormTitle.Name = "lblTeamFormTitle";
            lblTeamFormTitle.Size = new Size(156, 21);
            lblTeamFormTitle.TabIndex = 0;
            lblTeamFormTitle.Text = "Thông tin Đội tuyển";

            lblTeamName.AutoSize = true;
            lblTeamName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTeamName.ForeColor = Color.FromArgb(51, 65, 85);
            lblTeamName.Location = new Point(18, 58);
            lblTeamName.Name = "lblTeamName";
            lblTeamName.Size = new Size(106, 17);
            lblTeamName.TabIndex = 1;
            lblTeamName.Text = "Tên đội tuyển (*)";

            txtTeamName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTeamName.BorderStyle = BorderStyle.FixedSingle;
            txtTeamName.Font = new Font("Segoe UI", 10F);
            txtTeamName.Location = new Point(18, 80);
            txtTeamName.Name = "txtTeamName";
            txtTeamName.PlaceholderText = "VD: GAM Esports";
            txtTeamName.Size = new Size(274, 25);
            txtTeamName.TabIndex = 2;

            lblTeamTag.AutoSize = true;
            lblTeamTag.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTeamTag.ForeColor = Color.FromArgb(51, 65, 85);
            lblTeamTag.Location = new Point(18, 120);
            lblTeamTag.Name = "lblTeamTag";
            lblTeamTag.Size = new Size(110, 17);
            lblTeamTag.TabIndex = 3;
            lblTeamTag.Text = "Tên viết tắt (Tag)";

            txtTeamTag.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTeamTag.BorderStyle = BorderStyle.FixedSingle;
            txtTeamTag.Font = new Font("Segoe UI", 10F);
            txtTeamTag.Location = new Point(18, 142);
            txtTeamTag.Name = "txtTeamTag";
            txtTeamTag.PlaceholderText = "VD: GAM";
            txtTeamTag.Size = new Size(274, 25);
            txtTeamTag.TabIndex = 4;

            lblTeamRegion.AutoSize = true;
            lblTeamRegion.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTeamRegion.ForeColor = Color.FromArgb(51, 65, 85);
            lblTeamRegion.Location = new Point(18, 182);
            lblTeamRegion.Name = "lblTeamRegion";
            lblTeamRegion.Size = new Size(58, 17);
            lblTeamRegion.TabIndex = 5;
            lblTeamRegion.Text = "Khu vực";

            cboTeamRegion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTeamRegion.Font = new Font("Segoe UI", 10F);
            cboTeamRegion.FormattingEnabled = true;
            cboTeamRegion.Items.AddRange(["VCS", "LCK", "LPL", "LEC", "LCS", "SEA", "Global"]);
            cboTeamRegion.Location = new Point(18, 204);
            cboTeamRegion.Name = "cboTeamRegion";
            cboTeamRegion.Size = new Size(274, 25);
            cboTeamRegion.TabIndex = 6;

            lblTeamCoach.AutoSize = true;
            lblTeamCoach.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTeamCoach.ForeColor = Color.FromArgb(51, 65, 85);
            lblTeamCoach.Location = new Point(18, 244);
            lblTeamCoach.Name = "lblTeamCoach";
            lblTeamCoach.Size = new Size(99, 17);
            lblTeamCoach.TabIndex = 7;
            lblTeamCoach.Text = "Huấn luyện viên";

            txtTeamCoach.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTeamCoach.BorderStyle = BorderStyle.FixedSingle;
            txtTeamCoach.Font = new Font("Segoe UI", 10F);
            txtTeamCoach.Location = new Point(18, 266);
            txtTeamCoach.Name = "txtTeamCoach";
            txtTeamCoach.PlaceholderText = "VD: Archie";
            txtTeamCoach.Size = new Size(274, 25);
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
            tlpTeamButtons.Location = new Point(18, 316);
            tlpTeamButtons.Name = "tlpTeamButtons";
            tlpTeamButtons.RowCount = 2;
            tlpTeamButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTeamButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTeamButtons.Size = new Size(274, 92);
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

            // pnlTeamSpacer
            pnlTeamSpacer.BackColor = Color.FromArgb(241, 245, 249);
            pnlTeamSpacer.Dock = DockStyle.Right;
            pnlTeamSpacer.Location = new Point(624, 10);
            pnlTeamSpacer.Name = "pnlTeamSpacer";
            pnlTeamSpacer.Size = new Size(14, 562);
            pnlTeamSpacer.TabIndex = 1;

            // pnlTeamList (Left)
            pnlTeamList.BackColor = Color.White;
            pnlTeamList.Controls.Add(dgvTeams);
            pnlTeamList.Controls.Add(pnlTeamSearch);
            pnlTeamList.Dock = DockStyle.Fill;
            pnlTeamList.Location = new Point(4, 10);
            pnlTeamList.Name = "pnlTeamList";
            pnlTeamList.Padding = new Padding(16);
            pnlTeamList.Size = new Size(620, 562);
            pnlTeamList.TabIndex = 0;

            pnlTeamSearch.Controls.Add(btnResetTeamSearch);
            pnlTeamSearch.Controls.Add(txtSearchTeam);
            pnlTeamSearch.Controls.Add(lblTeamListTitle);
            pnlTeamSearch.Dock = DockStyle.Top;
            pnlTeamSearch.Location = new Point(16, 16);
            pnlTeamSearch.Name = "pnlTeamSearch";
            pnlTeamSearch.Size = new Size(588, 76);
            pnlTeamSearch.TabIndex = 0;

            lblTeamListTitle.AutoSize = true;
            lblTeamListTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTeamListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTeamListTitle.Location = new Point(0, 2);
            lblTeamListTitle.Name = "lblTeamListTitle";
            lblTeamListTitle.Size = new Size(158, 21);
            lblTeamListTitle.TabIndex = 0;
            lblTeamListTitle.Text = "Danh sách Đội tuyển";

            txtSearchTeam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchTeam.BorderStyle = BorderStyle.FixedSingle;
            txtSearchTeam.Font = new Font("Segoe UI", 10F);
            txtSearchTeam.Location = new Point(0, 34);
            txtSearchTeam.Name = "txtSearchTeam";
            txtSearchTeam.PlaceholderText = "Tìm theo tên đội, tag hoặc khu vực...";
            txtSearchTeam.Size = new Size(494, 25);
            txtSearchTeam.TabIndex = 1;
            txtSearchTeam.TextChanged += txtSearchTeam_TextChanged;

            btnResetTeamSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetTeamSearch.BackColor = Color.FromArgb(241, 245, 249);
            btnResetTeamSearch.Cursor = Cursors.Hand;
            btnResetTeamSearch.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetTeamSearch.FlatStyle = FlatStyle.Flat;
            btnResetTeamSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            btnResetTeamSearch.ForeColor = Color.FromArgb(51, 65, 85);
            btnResetTeamSearch.Location = new Point(502, 33);
            btnResetTeamSearch.Name = "btnResetTeamSearch";
            btnResetTeamSearch.Size = new Size(86, 27);
            btnResetTeamSearch.TabIndex = 2;
            btnResetTeamSearch.Text = "Xóa lọc";
            btnResetTeamSearch.UseVisualStyleBackColor = false;
            btnResetTeamSearch.Click += btnResetTeamSearch_Click;

            dgvTeams.Dock = DockStyle.Fill;
            dgvTeams.Location = new Point(16, 92);
            dgvTeams.Name = "dgvTeams";
            dgvTeams.Size = new Size(588, 454);
            dgvTeams.TabIndex = 1;
            dgvTeams.CellClick += dgvTeams_CellClick;

            // ==================== TAB PLAYERS ====================
            tabPlayers.BackColor = Color.FromArgb(241, 245, 249);
            tabPlayers.Controls.Add(pnlPlayerList);
            tabPlayers.Controls.Add(pnlPlayerSpacer);
            tabPlayers.Controls.Add(pnlPlayerForm);
            tabPlayers.Location = new Point(4, 40);
            tabPlayers.Name = "tabPlayers";
            tabPlayers.Padding = new Padding(4, 10, 4, 4);
            tabPlayers.Size = new Size(952, 576);
            tabPlayers.TabIndex = 1;
            tabPlayers.Text = "Quản lý Tuyển thủ";

            // pnlPlayerForm (Right)
            pnlPlayerForm.AutoScroll = true;
            pnlPlayerForm.BackColor = Color.White;
            pnlPlayerForm.Controls.Add(tlpPlayerButtons);
            pnlPlayerForm.Controls.Add(cboPlayerTeam);
            pnlPlayerForm.Controls.Add(lblPlayerTeam);
            pnlPlayerForm.Controls.Add(numPlayerAge);
            pnlPlayerForm.Controls.Add(lblPlayerAge);
            pnlPlayerForm.Controls.Add(cboPlayerRole);
            pnlPlayerForm.Controls.Add(lblPlayerRole);
            pnlPlayerForm.Controls.Add(txtPlayerFullName);
            pnlPlayerForm.Controls.Add(lblPlayerFullName);
            pnlPlayerForm.Controls.Add(txtPlayerIgn);
            pnlPlayerForm.Controls.Add(lblPlayerIgn);
            pnlPlayerForm.Controls.Add(lblPlayerFormTitle);
            pnlPlayerForm.Dock = DockStyle.Right;
            pnlPlayerForm.Location = new Point(638, 10);
            pnlPlayerForm.Name = "pnlPlayerForm";
            pnlPlayerForm.Padding = new Padding(18);
            pnlPlayerForm.Size = new Size(310, 562);
            pnlPlayerForm.TabIndex = 2;

            lblPlayerFormTitle.AutoSize = true;
            lblPlayerFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblPlayerFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPlayerFormTitle.Location = new Point(18, 18);
            lblPlayerFormTitle.Name = "lblPlayerFormTitle";
            lblPlayerFormTitle.Size = new Size(161, 21);
            lblPlayerFormTitle.TabIndex = 0;
            lblPlayerFormTitle.Text = "Thông tin Tuyển thủ";

            lblPlayerIgn.AutoSize = true;
            lblPlayerIgn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPlayerIgn.ForeColor = Color.FromArgb(51, 65, 85);
            lblPlayerIgn.Location = new Point(18, 56);
            lblPlayerIgn.Name = "lblPlayerIgn";
            lblPlayerIgn.Size = new Size(141, 17);
            lblPlayerIgn.TabIndex = 1;
            lblPlayerIgn.Text = "Tên thi đấu / IGN (*)";

            txtPlayerIgn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPlayerIgn.BorderStyle = BorderStyle.FixedSingle;
            txtPlayerIgn.Font = new Font("Segoe UI", 10F);
            txtPlayerIgn.Location = new Point(18, 78);
            txtPlayerIgn.Name = "txtPlayerIgn";
            txtPlayerIgn.PlaceholderText = "VD: Levi, Faker...";
            txtPlayerIgn.Size = new Size(274, 25);
            txtPlayerIgn.TabIndex = 2;

            lblPlayerFullName.AutoSize = true;
            lblPlayerFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPlayerFullName.ForeColor = Color.FromArgb(51, 65, 85);
            lblPlayerFullName.Location = new Point(18, 116);
            lblPlayerFullName.Name = "lblPlayerFullName";
            lblPlayerFullName.Size = new Size(65, 17);
            lblPlayerFullName.TabIndex = 3;
            lblPlayerFullName.Text = "Họ và tên";

            txtPlayerFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPlayerFullName.BorderStyle = BorderStyle.FixedSingle;
            txtPlayerFullName.Font = new Font("Segoe UI", 10F);
            txtPlayerFullName.Location = new Point(18, 138);
            txtPlayerFullName.Name = "txtPlayerFullName";
            txtPlayerFullName.PlaceholderText = "VD: Đỗ Duy Khánh";
            txtPlayerFullName.Size = new Size(274, 25);
            txtPlayerFullName.TabIndex = 4;

            lblPlayerRole.AutoSize = true;
            lblPlayerRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPlayerRole.ForeColor = Color.FromArgb(51, 65, 85);
            lblPlayerRole.Location = new Point(18, 176);
            lblPlayerRole.Name = "lblPlayerRole";
            lblPlayerRole.Size = new Size(88, 17);
            lblPlayerRole.TabIndex = 5;
            lblPlayerRole.Text = "Vị trí thi đấu";

            cboPlayerRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboPlayerRole.Font = new Font("Segoe UI", 10F);
            cboPlayerRole.FormattingEnabled = true;
            cboPlayerRole.Items.AddRange(["Top", "Jungle", "Mid", "ADC", "Support", "Duelist", "Initiator", "Controller", "Sentinel", "Flex", "Dự bị"]);
            cboPlayerRole.Location = new Point(18, 198);
            cboPlayerRole.Name = "cboPlayerRole";
            cboPlayerRole.Size = new Size(274, 25);
            cboPlayerRole.TabIndex = 6;

            lblPlayerAge.AutoSize = true;
            lblPlayerAge.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPlayerAge.ForeColor = Color.FromArgb(51, 65, 85);
            lblPlayerAge.Location = new Point(18, 236);
            lblPlayerAge.Name = "lblPlayerAge";
            lblPlayerAge.Size = new Size(34, 17);
            lblPlayerAge.TabIndex = 7;
            lblPlayerAge.Text = "Tuổi";

            numPlayerAge.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numPlayerAge.BorderStyle = BorderStyle.FixedSingle;
            numPlayerAge.Font = new Font("Segoe UI", 10F);
            numPlayerAge.Location = new Point(18, 258);
            numPlayerAge.Maximum = new decimal([60, 0, 0, 0]);
            numPlayerAge.Minimum = new decimal([14, 0, 0, 0]);
            numPlayerAge.Name = "numPlayerAge";
            numPlayerAge.Size = new Size(274, 25);
            numPlayerAge.TabIndex = 8;
            numPlayerAge.Value = new decimal([20, 0, 0, 0]);

            lblPlayerTeam.AutoSize = true;
            lblPlayerTeam.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblPlayerTeam.ForeColor = Color.FromArgb(51, 65, 85);
            lblPlayerTeam.Location = new Point(18, 296);
            lblPlayerTeam.Name = "lblPlayerTeam";
            lblPlayerTeam.Size = new Size(85, 17);
            lblPlayerTeam.TabIndex = 9;
            lblPlayerTeam.Text = "Đội chủ quản";

            cboPlayerTeam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboPlayerTeam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPlayerTeam.Font = new Font("Segoe UI", 10F);
            cboPlayerTeam.FormattingEnabled = true;
            cboPlayerTeam.Location = new Point(18, 318);
            cboPlayerTeam.Name = "cboPlayerTeam";
            cboPlayerTeam.Size = new Size(274, 25);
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
            tlpPlayerButtons.Location = new Point(18, 366);
            tlpPlayerButtons.Name = "tlpPlayerButtons";
            tlpPlayerButtons.RowCount = 2;
            tlpPlayerButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpPlayerButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpPlayerButtons.Size = new Size(274, 92);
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

            // pnlPlayerSpacer
            pnlPlayerSpacer.BackColor = Color.FromArgb(241, 245, 249);
            pnlPlayerSpacer.Dock = DockStyle.Right;
            pnlPlayerSpacer.Location = new Point(624, 10);
            pnlPlayerSpacer.Name = "pnlPlayerSpacer";
            pnlPlayerSpacer.Size = new Size(14, 562);
            pnlPlayerSpacer.TabIndex = 1;

            // pnlPlayerList (Left)
            pnlPlayerList.BackColor = Color.White;
            pnlPlayerList.Controls.Add(dgvPlayers);
            pnlPlayerList.Controls.Add(pnlPlayerSearch);
            pnlPlayerList.Dock = DockStyle.Fill;
            pnlPlayerList.Location = new Point(4, 10);
            pnlPlayerList.Name = "pnlPlayerList";
            pnlPlayerList.Padding = new Padding(16);
            pnlPlayerList.Size = new Size(620, 562);
            pnlPlayerList.TabIndex = 0;

            pnlPlayerSearch.Controls.Add(btnResetPlayerSearch);
            pnlPlayerSearch.Controls.Add(cboFilterTeam);
            pnlPlayerSearch.Controls.Add(txtSearchPlayer);
            pnlPlayerSearch.Controls.Add(lblPlayerListTitle);
            pnlPlayerSearch.Dock = DockStyle.Top;
            pnlPlayerSearch.Location = new Point(16, 16);
            pnlPlayerSearch.Name = "pnlPlayerSearch";
            pnlPlayerSearch.Size = new Size(588, 76);
            pnlPlayerSearch.TabIndex = 0;

            lblPlayerListTitle.AutoSize = true;
            lblPlayerListTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblPlayerListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPlayerListTitle.Location = new Point(0, 2);
            lblPlayerListTitle.Name = "lblPlayerListTitle";
            lblPlayerListTitle.Size = new Size(161, 21);
            lblPlayerListTitle.TabIndex = 0;
            lblPlayerListTitle.Text = "Danh sách Tuyển thủ";

            txtSearchPlayer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchPlayer.BorderStyle = BorderStyle.FixedSingle;
            txtSearchPlayer.Font = new Font("Segoe UI", 10F);
            txtSearchPlayer.Location = new Point(0, 34);
            txtSearchPlayer.Name = "txtSearchPlayer";
            txtSearchPlayer.PlaceholderText = "Tìm theo IGN, họ tên hoặc vị trí...";
            txtSearchPlayer.Size = new Size(310, 25);
            txtSearchPlayer.TabIndex = 1;
            txtSearchPlayer.TextChanged += txtSearchPlayer_TextChanged;

            cboFilterTeam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterTeam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterTeam.Font = new Font("Segoe UI", 9.5F);
            cboFilterTeam.FormattingEnabled = true;
            cboFilterTeam.Location = new Point(318, 34);
            cboFilterTeam.Name = "cboFilterTeam";
            cboFilterTeam.Size = new Size(176, 24);
            cboFilterTeam.TabIndex = 2;
            cboFilterTeam.SelectedIndexChanged += cboFilterTeam_SelectedIndexChanged;

            btnResetPlayerSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetPlayerSearch.BackColor = Color.FromArgb(241, 245, 249);
            btnResetPlayerSearch.Cursor = Cursors.Hand;
            btnResetPlayerSearch.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetPlayerSearch.FlatStyle = FlatStyle.Flat;
            btnResetPlayerSearch.Font = new Font("Segoe UI", 9F);
            btnResetPlayerSearch.ForeColor = Color.FromArgb(51, 65, 85);
            btnResetPlayerSearch.Location = new Point(502, 33);
            btnResetPlayerSearch.Name = "btnResetPlayerSearch";
            btnResetPlayerSearch.Size = new Size(86, 27);
            btnResetPlayerSearch.TabIndex = 3;
            btnResetPlayerSearch.Text = "Xóa lọc";
            btnResetPlayerSearch.UseVisualStyleBackColor = false;
            btnResetPlayerSearch.Click += btnResetPlayerSearch_Click;

            dgvPlayers.Dock = DockStyle.Fill;
            dgvPlayers.Location = new Point(16, 92);
            dgvPlayers.Name = "dgvPlayers";
            dgvPlayers.Size = new Size(588, 454);
            dgvPlayers.TabIndex = 1;
            dgvPlayers.CellClick += dgvPlayers_CellClick;

            // FrmTeamPlayer
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(960, 620);
            Controls.Add(tabMain);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            Name = "FrmTeamPlayer";
            Text = "Quản lý Đội tuyển & Tuyển thủ";
            Load += FrmTeamPlayer_Load;

            tabMain.ResumeLayout(false);
            tabTeams.ResumeLayout(false);
            pnlTeamList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTeams).EndInit();
            pnlTeamSearch.ResumeLayout(false);
            pnlTeamSearch.PerformLayout();
            pnlTeamForm.ResumeLayout(false);
            pnlTeamForm.PerformLayout();
            tlpTeamButtons.ResumeLayout(false);
            tabPlayers.ResumeLayout(false);
            pnlPlayerList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPlayers).EndInit();
            pnlPlayerSearch.ResumeLayout(false);
            pnlPlayerSearch.PerformLayout();
            pnlPlayerForm.ResumeLayout(false);
            pnlPlayerForm.PerformLayout();
            tlpPlayerButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numPlayerAge).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain = null!;
        private TabPage tabTeams = null!;
        private Panel pnlTeamList = null!;
        private Panel pnlTeamSearch = null!;
        private Label lblTeamListTitle = null!;
        private TextBox txtSearchTeam = null!;
        private Button btnResetTeamSearch = null!;
        private DataGridView dgvTeams = null!;
        private Panel pnlTeamSpacer = null!;
        private Panel pnlTeamForm = null!;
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

        private TabPage tabPlayers = null!;
        private Panel pnlPlayerList = null!;
        private Panel pnlPlayerSearch = null!;
        private Label lblPlayerListTitle = null!;
        private TextBox txtSearchPlayer = null!;
        private ComboBox cboFilterTeam = null!;
        private Button btnResetPlayerSearch = null!;
        private DataGridView dgvPlayers = null!;
        private Panel pnlPlayerSpacer = null!;
        private Panel pnlPlayerForm = null!;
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
    }
}
