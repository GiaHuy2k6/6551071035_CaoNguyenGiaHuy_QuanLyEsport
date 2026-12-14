namespace QLEsport.Forms
{
    partial class FrmMatch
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
            pnlMatchList = new Panel();
            dgvMatches = new DataGridView();
            pnlMatchFooter = new Panel();
            lblMatchSummary = new Label();
            pnlMatchFilter = new Panel();
            btnExportMatches = new Button();
            btnResetMatchFilter = new Button();
            cboFilterFormat = new ComboBox();
            cboFilterStatus = new ComboBox();
            txtSearchMatch = new TextBox();
            lblMatchListTitle = new Label();
            pnlMatchSpacer = new Panel();
            pnlMatchForm = new Panel();
            pnlMatchInputs = new Panel();
            tlpMatchButtons = new TableLayoutPanel();
            btnClearMatch = new Button();
            btnDeleteMatch = new Button();
            btnUpdateMatch = new Button();
            btnAddMatch = new Button();
            tlpQuickScore = new TableLayoutPanel();
            btnFinishQuick = new Button();
            btnPlusB = new Button();
            btnPlusA = new Button();
            pnlScoreBox = new Panel();
            numScoreB = new NumericUpDown();
            lblScoreSep = new Label();
            numScoreA = new NumericUpDown();
            lblScoreTitle = new Label();
            cboStatus = new ComboBox();
            lblStatus = new Label();
            cboFormat = new ComboBox();
            lblFormat = new Label();
            dtpMatchDate = new DateTimePicker();
            lblMatchDate = new Label();
            btnSwapTeams = new Button();
            cboTeamB = new ComboBox();
            lblTeamB = new Label();
            cboTeamA = new ComboBox();
            lblTeamA = new Label();
            lblMatchFormTitle = new Label();
            pnlMatchPreview = new Panel();
            lblPreviewInfo = new Label();
            lblPreviewScore = new Label();
            lblPreviewBadge = new Label();

            pnlMatchList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatches).BeginInit();
            pnlMatchFooter.SuspendLayout();
            pnlMatchFilter.SuspendLayout();
            pnlMatchForm.SuspendLayout();
            pnlMatchInputs.SuspendLayout();
            tlpMatchButtons.SuspendLayout();
            tlpQuickScore.SuspendLayout();
            pnlScoreBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numScoreB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numScoreA).BeginInit();
            pnlMatchPreview.SuspendLayout();
            SuspendLayout();

            // pnlMatchForm (Right)
            pnlMatchForm.BackColor = Color.FromArgb(24, 24, 32);
            pnlMatchForm.Controls.Add(pnlMatchInputs);
            pnlMatchForm.Controls.Add(pnlMatchPreview);
            pnlMatchForm.Dock = DockStyle.Right;
            pnlMatchForm.Location = new Point(661, 0);
            pnlMatchForm.Name = "pnlMatchForm";
            pnlMatchForm.Padding = new Padding(1);
            pnlMatchForm.Size = new Size(345, 622);
            pnlMatchForm.TabIndex = 2;

            // pnlMatchPreview (Dark Esport Scoreboard Banner at Top)
            pnlMatchPreview.BackColor = Color.FromArgb(22, 17, 20);
            pnlMatchPreview.Controls.Add(lblPreviewInfo);
            pnlMatchPreview.Controls.Add(lblPreviewScore);
            pnlMatchPreview.Controls.Add(lblPreviewBadge);
            pnlMatchPreview.Dock = DockStyle.Top;
            pnlMatchPreview.Location = new Point(1, 1);
            pnlMatchPreview.Name = "pnlMatchPreview";
            pnlMatchPreview.Padding = new Padding(14, 12, 14, 12);
            pnlMatchPreview.Size = new Size(343, 114);
            pnlMatchPreview.TabIndex = 0;

            lblPreviewBadge.BackColor = Color.Transparent;
            lblPreviewBadge.Dock = DockStyle.Top;
            lblPreviewBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPreviewBadge.ForeColor = Color.FromArgb(255, 42, 59);
            lblPreviewBadge.Location = new Point(14, 12);
            lblPreviewBadge.Name = "lblPreviewBadge";
            lblPreviewBadge.Size = new Size(315, 18);
            lblPreviewBadge.TabIndex = 0;
            lblPreviewBadge.Text = "BẢNG TỈ SỐ TRỰC QUAN  •  BO3";
            lblPreviewBadge.TextAlign = ContentAlignment.MiddleCenter;

            lblPreviewScore.BackColor = Color.Transparent;
            lblPreviewScore.Dock = DockStyle.Fill;
            lblPreviewScore.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblPreviewScore.ForeColor = Color.FromArgb(248, 249, 250);
            lblPreviewScore.Location = new Point(14, 30);
            lblPreviewScore.Name = "lblPreviewScore";
            lblPreviewScore.Size = new Size(315, 50);
            lblPreviewScore.TabIndex = 1;
            lblPreviewScore.Text = "TEAM A  0 : 0  TEAM B";
            lblPreviewScore.TextAlign = ContentAlignment.MiddleCenter;

            lblPreviewInfo.BackColor = Color.Transparent;
            lblPreviewInfo.Dock = DockStyle.Bottom;
            lblPreviewInfo.Font = new Font("Segoe UI", 8.5F);
            lblPreviewInfo.ForeColor = Color.FromArgb(156, 163, 175);
            lblPreviewInfo.Location = new Point(14, 80);
            lblPreviewInfo.Name = "lblPreviewInfo";
            lblPreviewInfo.Size = new Size(315, 22);
            lblPreviewInfo.TabIndex = 2;
            lblPreviewInfo.Text = "Chưa đấu";
            lblPreviewInfo.TextAlign = ContentAlignment.MiddleCenter;

            // pnlMatchInputs (Fill remaining space)
            pnlMatchInputs.AutoScroll = true;
            pnlMatchInputs.BackColor = Color.FromArgb(24, 24, 32);
            pnlMatchInputs.Controls.Add(tlpMatchButtons);
            pnlMatchInputs.Controls.Add(tlpQuickScore);
            pnlMatchInputs.Controls.Add(pnlScoreBox);
            pnlMatchInputs.Controls.Add(cboStatus);
            pnlMatchInputs.Controls.Add(lblStatus);
            pnlMatchInputs.Controls.Add(cboFormat);
            pnlMatchInputs.Controls.Add(lblFormat);
            pnlMatchInputs.Controls.Add(dtpMatchDate);
            pnlMatchInputs.Controls.Add(lblMatchDate);
            pnlMatchInputs.Controls.Add(btnSwapTeams);
            pnlMatchInputs.Controls.Add(cboTeamB);
            pnlMatchInputs.Controls.Add(lblTeamB);
            pnlMatchInputs.Controls.Add(cboTeamA);
            pnlMatchInputs.Controls.Add(lblTeamA);
            pnlMatchInputs.Controls.Add(lblMatchFormTitle);
            pnlMatchInputs.Dock = DockStyle.Fill;
            pnlMatchInputs.Location = new Point(0, 114);
            pnlMatchInputs.Name = "pnlMatchInputs";
            pnlMatchInputs.Size = new Size(345, 508);
            pnlMatchInputs.TabIndex = 1;

            lblMatchFormTitle.AutoSize = true;
            lblMatchFormTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMatchFormTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblMatchFormTitle.Location = new Point(16, 12);
            lblMatchFormTitle.Name = "lblMatchFormTitle";
            lblMatchFormTitle.Size = new Size(141, 19);
            lblMatchFormTitle.TabIndex = 0;
            lblMatchFormTitle.Text = "THÔNG TIN TRẬN ĐẤU";

            lblTeamA.AutoSize = true;
            lblTeamA.Font = new Font("Segoe UI", 9F);
            lblTeamA.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamA.Location = new Point(16, 38);
            lblTeamA.Name = "lblTeamA";
            lblTeamA.Size = new Size(58, 15);
            lblTeamA.TabIndex = 1;
            lblTeamA.Text = "Đội A (*)";

            cboTeamA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTeamA.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTeamA.Font = new Font("Segoe UI", 9.5F);
            cboTeamA.FormattingEnabled = true;
            cboTeamA.Location = new Point(16, 56);
            cboTeamA.Name = "cboTeamA";
            cboTeamA.Size = new Size(256, 24);
            cboTeamA.TabIndex = 2;
            cboTeamA.SelectedIndexChanged += MatchInput_Changed;

            btnSwapTeams.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSwapTeams.BackColor = Color.FromArgb(238, 242, 255);
            btnSwapTeams.Cursor = Cursors.Hand;
            btnSwapTeams.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnSwapTeams.FlatStyle = FlatStyle.Flat;
            btnSwapTeams.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSwapTeams.ForeColor = Color.FromArgb(79, 70, 229);
            btnSwapTeams.Location = new Point(280, 68);
            btnSwapTeams.Name = "btnSwapTeams";
            btnSwapTeams.Size = new Size(49, 44);
            btnSwapTeams.TabIndex = 5;
            btnSwapTeams.Text = "⇅";
            btnSwapTeams.UseVisualStyleBackColor = false;
            btnSwapTeams.Click += btnSwapTeams_Click;

            lblTeamB.AutoSize = true;
            lblTeamB.Font = new Font("Segoe UI", 9F);
            lblTeamB.ForeColor = Color.FromArgb(156, 163, 175);
            lblTeamB.Location = new Point(16, 86);
            lblTeamB.Name = "lblTeamB";
            lblTeamB.Size = new Size(57, 15);
            lblTeamB.TabIndex = 3;
            lblTeamB.Text = "Đội B (*)";

            cboTeamB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTeamB.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTeamB.Font = new Font("Segoe UI", 9.5F);
            cboTeamB.FormattingEnabled = true;
            cboTeamB.Location = new Point(16, 104);
            cboTeamB.Name = "cboTeamB";
            cboTeamB.Size = new Size(256, 24);
            cboTeamB.TabIndex = 4;
            cboTeamB.SelectedIndexChanged += MatchInput_Changed;

            lblMatchDate.AutoSize = true;
            lblMatchDate.Font = new Font("Segoe UI", 9F);
            lblMatchDate.ForeColor = Color.FromArgb(156, 163, 175);
            lblMatchDate.Location = new Point(16, 136);
            lblMatchDate.Name = "lblMatchDate";
            lblMatchDate.Size = new Size(99, 15);
            lblMatchDate.TabIndex = 6;
            lblMatchDate.Text = "Thời gian thi đấu";

            dtpMatchDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpMatchDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpMatchDate.Font = new Font("Segoe UI", 9.5F);
            dtpMatchDate.Format = DateTimePickerFormat.Custom;
            dtpMatchDate.Location = new Point(16, 154);
            dtpMatchDate.Name = "dtpMatchDate";
            dtpMatchDate.Size = new Size(313, 24);
            dtpMatchDate.TabIndex = 7;
            dtpMatchDate.ValueChanged += MatchInput_Changed;

            lblFormat.AutoSize = true;
            lblFormat.Font = new Font("Segoe UI", 9F);
            lblFormat.ForeColor = Color.FromArgb(156, 163, 175);
            lblFormat.Location = new Point(16, 186);
            lblFormat.Name = "lblFormat";
            lblFormat.Size = new Size(56, 15);
            lblFormat.TabIndex = 8;
            lblFormat.Text = "Thể thức";

            cboFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormat.Font = new Font("Segoe UI", 9.5F);
            cboFormat.FormattingEnabled = true;
            cboFormat.Items.AddRange(["BO1", "BO3", "BO5"]);
            cboFormat.Location = new Point(16, 204);
            cboFormat.Name = "cboFormat";
            cboFormat.Size = new Size(124, 24);
            cboFormat.TabIndex = 9;
            cboFormat.SelectedIndexChanged += MatchInput_Changed;

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(156, 163, 175);
            lblStatus.Location = new Point(150, 186);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 15);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "Trạng thái";

            cboStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 9.5F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(["Chưa đấu", "Đang đấu", "Đã kết thúc"]);
            cboStatus.Location = new Point(150, 204);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(179, 24);
            cboStatus.TabIndex = 11;
            cboStatus.SelectedIndexChanged += MatchInput_Changed;

            // pnlScoreBox
            pnlScoreBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlScoreBox.BackColor = Color.FromArgb(18, 18, 24);
            pnlScoreBox.BorderStyle = BorderStyle.None;
            pnlScoreBox.Controls.Add(numScoreB);
            pnlScoreBox.Controls.Add(lblScoreSep);
            pnlScoreBox.Controls.Add(numScoreA);
            pnlScoreBox.Controls.Add(lblScoreTitle);
            pnlScoreBox.Location = new Point(16, 240);
            pnlScoreBox.Name = "pnlScoreBox";
            pnlScoreBox.Size = new Size(313, 76);
            pnlScoreBox.TabIndex = 12;

            lblScoreTitle.AutoSize = true;
            lblScoreTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblScoreTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblScoreTitle.Location = new Point(92, 8);
            lblScoreTitle.Name = "lblScoreTitle";
            lblScoreTitle.Size = new Size(125, 15);
            lblScoreTitle.TabIndex = 0;
            lblScoreTitle.Text = "TỈ SỐ (ĐỘI A  :  ĐỘI B)";

            numScoreA.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numScoreA.Location = new Point(44, 32);
            numScoreA.Maximum = new decimal([10, 0, 0, 0]);
            numScoreA.Name = "numScoreA";
            numScoreA.Size = new Size(88, 29);
            numScoreA.TabIndex = 1;
            numScoreA.TextAlign = HorizontalAlignment.Center;
            numScoreA.ValueChanged += MatchInput_Changed;

            lblScoreSep.AutoSize = true;
            lblScoreSep.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblScoreSep.ForeColor = Color.FromArgb(229, 9, 20);
            lblScoreSep.Location = new Point(147, 32);
            lblScoreSep.Name = "lblScoreSep";
            lblScoreSep.Size = new Size(17, 25);
            lblScoreSep.TabIndex = 2;
            lblScoreSep.Text = ":";

            numScoreB.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numScoreB.Location = new Point(179, 32);
            numScoreB.Maximum = new decimal([10, 0, 0, 0]);
            numScoreB.Name = "numScoreB";
            numScoreB.Size = new Size(88, 29);
            numScoreB.TabIndex = 3;
            numScoreB.TextAlign = HorizontalAlignment.Center;
            numScoreB.ValueChanged += MatchInput_Changed;

            // tlpQuickScore (Quick +1 A / +1 B / Finish buttons)
            tlpQuickScore.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpQuickScore.ColumnCount = 3;
            tlpQuickScore.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpQuickScore.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpQuickScore.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpQuickScore.Controls.Add(btnPlusA, 0, 0);
            tlpQuickScore.Controls.Add(btnPlusB, 1, 0);
            tlpQuickScore.Controls.Add(btnFinishQuick, 2, 0);
            tlpQuickScore.Location = new Point(16, 326);
            tlpQuickScore.Name = "tlpQuickScore";
            tlpQuickScore.RowCount = 1;
            tlpQuickScore.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpQuickScore.Size = new Size(313, 36);
            tlpQuickScore.TabIndex = 13;

            btnPlusA.BackColor = Color.FromArgb(238, 242, 255);
            btnPlusA.Cursor = Cursors.Hand;
            btnPlusA.Dock = DockStyle.Fill;
            btnPlusA.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnPlusA.FlatStyle = FlatStyle.Flat;
            btnPlusA.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPlusA.ForeColor = Color.FromArgb(79, 70, 229);
            btnPlusA.Margin = new Padding(0, 0, 4, 0);
            btnPlusA.Name = "btnPlusA";
            btnPlusA.TabIndex = 0;
            btnPlusA.Text = "+1 Đội A";
            btnPlusA.UseVisualStyleBackColor = false;
            btnPlusA.Click += btnPlusA_Click;

            btnPlusB.BackColor = Color.FromArgb(238, 242, 255);
            btnPlusB.Cursor = Cursors.Hand;
            btnPlusB.Dock = DockStyle.Fill;
            btnPlusB.FlatAppearance.BorderColor = Color.FromArgb(199, 210, 254);
            btnPlusB.FlatStyle = FlatStyle.Flat;
            btnPlusB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPlusB.ForeColor = Color.FromArgb(79, 70, 229);
            btnPlusB.Margin = new Padding(2, 0, 4, 0);
            btnPlusB.Name = "btnPlusB";
            btnPlusB.TabIndex = 1;
            btnPlusB.Text = "+1 Đội B";
            btnPlusB.UseVisualStyleBackColor = false;
            btnPlusB.Click += btnPlusB_Click;

            btnFinishQuick.BackColor = Color.FromArgb(245, 158, 11);
            btnFinishQuick.Cursor = Cursors.Hand;
            btnFinishQuick.Dock = DockStyle.Fill;
            btnFinishQuick.FlatAppearance.BorderSize = 0;
            btnFinishQuick.FlatStyle = FlatStyle.Flat;
            btnFinishQuick.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFinishQuick.ForeColor = Color.White;
            btnFinishQuick.Margin = new Padding(2, 0, 0, 0);
            btnFinishQuick.Name = "btnFinishQuick";
            btnFinishQuick.TabIndex = 2;
            btnFinishQuick.Text = "Chốt kết quả";
            btnFinishQuick.UseVisualStyleBackColor = false;
            btnFinishQuick.Click += btnFinishQuick_Click;

            // tlpMatchButtons
            tlpMatchButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpMatchButtons.ColumnCount = 2;
            tlpMatchButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMatchButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMatchButtons.Controls.Add(btnAddMatch, 0, 0);
            tlpMatchButtons.Controls.Add(btnUpdateMatch, 1, 0);
            tlpMatchButtons.Controls.Add(btnDeleteMatch, 0, 1);
            tlpMatchButtons.Controls.Add(btnClearMatch, 1, 1);
            tlpMatchButtons.Location = new Point(16, 374);
            tlpMatchButtons.Name = "tlpMatchButtons";
            tlpMatchButtons.RowCount = 2;
            tlpMatchButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMatchButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMatchButtons.Size = new Size(313, 94);
            tlpMatchButtons.TabIndex = 14;

            btnAddMatch.BackColor = Color.FromArgb(37, 99, 235);
            btnAddMatch.Cursor = Cursors.Hand;
            btnAddMatch.Dock = DockStyle.Fill;
            btnAddMatch.FlatAppearance.BorderSize = 0;
            btnAddMatch.FlatStyle = FlatStyle.Flat;
            btnAddMatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddMatch.ForeColor = Color.White;
            btnAddMatch.Margin = new Padding(0, 0, 5, 6);
            btnAddMatch.Name = "btnAddMatch";
            btnAddMatch.TabIndex = 0;
            btnAddMatch.Text = "Lập lịch đấu";
            btnAddMatch.UseVisualStyleBackColor = false;
            btnAddMatch.Click += btnAddMatch_Click;

            btnUpdateMatch.BackColor = Color.FromArgb(22, 163, 74);
            btnUpdateMatch.Cursor = Cursors.Hand;
            btnUpdateMatch.Dock = DockStyle.Fill;
            btnUpdateMatch.FlatAppearance.BorderSize = 0;
            btnUpdateMatch.FlatStyle = FlatStyle.Flat;
            btnUpdateMatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdateMatch.ForeColor = Color.White;
            btnUpdateMatch.Margin = new Padding(5, 0, 0, 6);
            btnUpdateMatch.Name = "btnUpdateMatch";
            btnUpdateMatch.TabIndex = 1;
            btnUpdateMatch.Text = "Cập nhật";
            btnUpdateMatch.UseVisualStyleBackColor = false;
            btnUpdateMatch.Click += btnUpdateMatch_Click;

            btnDeleteMatch.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteMatch.Cursor = Cursors.Hand;
            btnDeleteMatch.Dock = DockStyle.Fill;
            btnDeleteMatch.FlatAppearance.BorderSize = 0;
            btnDeleteMatch.FlatStyle = FlatStyle.Flat;
            btnDeleteMatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeleteMatch.ForeColor = Color.White;
            btnDeleteMatch.Margin = new Padding(0, 4, 5, 0);
            btnDeleteMatch.Name = "btnDeleteMatch";
            btnDeleteMatch.TabIndex = 2;
            btnDeleteMatch.Text = "Xóa trận";
            btnDeleteMatch.UseVisualStyleBackColor = false;
            btnDeleteMatch.Click += btnDeleteMatch_Click;

            btnClearMatch.BackColor = Color.FromArgb(100, 116, 139);
            btnClearMatch.Cursor = Cursors.Hand;
            btnClearMatch.Dock = DockStyle.Fill;
            btnClearMatch.FlatAppearance.BorderSize = 0;
            btnClearMatch.FlatStyle = FlatStyle.Flat;
            btnClearMatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClearMatch.ForeColor = Color.White;
            btnClearMatch.Margin = new Padding(5, 4, 0, 0);
            btnClearMatch.Name = "btnClearMatch";
            btnClearMatch.TabIndex = 3;
            btnClearMatch.Text = "Làm mới";
            btnClearMatch.UseVisualStyleBackColor = false;
            btnClearMatch.Click += btnClearMatch_Click;

            // pnlMatchSpacer
            pnlMatchSpacer.BackColor = Color.FromArgb(11, 11, 15);
            pnlMatchSpacer.Dock = DockStyle.Right;
            pnlMatchSpacer.Location = new Point(649, 0);
            pnlMatchSpacer.Name = "pnlMatchSpacer";
            pnlMatchSpacer.Size = new Size(12, 622);
            pnlMatchSpacer.TabIndex = 1;

            // pnlMatchList (Left)
            pnlMatchList.BackColor = Color.FromArgb(24, 24, 32);
            pnlMatchList.Controls.Add(dgvMatches);
            pnlMatchList.Controls.Add(pnlMatchFooter);
            pnlMatchList.Controls.Add(pnlMatchFilter);
            pnlMatchList.Dock = DockStyle.Fill;
            pnlMatchList.Location = new Point(0, 0);
            pnlMatchList.Name = "pnlMatchList";
            pnlMatchList.Padding = new Padding(14);
            pnlMatchList.Size = new Size(649, 622);
            pnlMatchList.TabIndex = 0;

            pnlMatchFilter.BackColor = Color.FromArgb(24, 24, 32);
            pnlMatchFilter.Controls.Add(btnExportMatches);
            pnlMatchFilter.Controls.Add(btnResetMatchFilter);
            pnlMatchFilter.Controls.Add(cboFilterFormat);
            pnlMatchFilter.Controls.Add(cboFilterStatus);
            pnlMatchFilter.Controls.Add(txtSearchMatch);
            pnlMatchFilter.Controls.Add(lblMatchListTitle);
            pnlMatchFilter.Dock = DockStyle.Top;
            pnlMatchFilter.Location = new Point(14, 14);
            pnlMatchFilter.Name = "pnlMatchFilter";
            pnlMatchFilter.Size = new Size(621, 74);
            pnlMatchFilter.TabIndex = 0;

            lblMatchListTitle.AutoSize = true;
            lblMatchListTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblMatchListTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblMatchListTitle.Location = new Point(0, 2);
            lblMatchListTitle.Name = "lblMatchListTitle";
            lblMatchListTitle.Size = new Size(216, 20);
            lblMatchListTitle.TabIndex = 0;
            lblMatchListTitle.Text = "DANH SÁCH LỊCH THI ĐẤU & KẾT QUẢ";
            lblMatchListTitle.UseMnemonic = false;

            btnExportMatches.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportMatches.BackColor = Color.FromArgb(238, 242, 255);
            btnExportMatches.Cursor = Cursors.Hand;
            btnExportMatches.FlatAppearance.BorderSize = 0;
            btnExportMatches.FlatStyle = FlatStyle.Flat;
            btnExportMatches.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportMatches.ForeColor = Color.FromArgb(79, 70, 229);
            btnExportMatches.Location = new Point(527, 0);
            btnExportMatches.Name = "btnExportMatches";
            btnExportMatches.Size = new Size(94, 26);
            btnExportMatches.TabIndex = 5;
            btnExportMatches.Text = "Xuất CSV";
            btnExportMatches.UseVisualStyleBackColor = false;
            btnExportMatches.Click += btnExportMatches_Click;

            txtSearchMatch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchMatch.BorderStyle = BorderStyle.FixedSingle;
            txtSearchMatch.Font = new Font("Segoe UI", 9.5F);
            txtSearchMatch.Location = new Point(0, 34);
            txtSearchMatch.Name = "txtSearchMatch";
            txtSearchMatch.PlaceholderText = "Tìm theo tên đội hoặc tag...";
            txtSearchMatch.Size = new Size(266, 24);
            txtSearchMatch.TabIndex = 1;
            txtSearchMatch.TextChanged += txtSearchMatch_TextChanged;

            cboFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.Font = new Font("Segoe UI", 9.5F);
            cboFilterStatus.FormattingEnabled = true;
            cboFilterStatus.Items.AddRange(["-- Trạng thái --", "Chưa đấu", "Đang đấu", "Đã kết thúc"]);
            cboFilterStatus.Location = new Point(274, 34);
            cboFilterStatus.Name = "cboFilterStatus";
            cboFilterStatus.Size = new Size(140, 24);
            cboFilterStatus.TabIndex = 2;
            cboFilterStatus.SelectedIndexChanged += cboFilterStatus_SelectedIndexChanged;

            cboFilterFormat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterFormat.Font = new Font("Segoe UI", 9.5F);
            cboFilterFormat.FormattingEnabled = true;
            cboFilterFormat.Items.AddRange(["-- Thể thức --", "BO1", "BO3", "BO5"]);
            cboFilterFormat.Location = new Point(422, 34);
            cboFilterFormat.Name = "cboFilterFormat";
            cboFilterFormat.Size = new Size(112, 24);
            cboFilterFormat.TabIndex = 3;
            cboFilterFormat.SelectedIndexChanged += cboFilterFormat_SelectedIndexChanged;

            btnResetMatchFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetMatchFilter.BackColor = Color.FromArgb(241, 245, 249);
            btnResetMatchFilter.Cursor = Cursors.Hand;
            btnResetMatchFilter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetMatchFilter.FlatStyle = FlatStyle.Flat;
            btnResetMatchFilter.Font = new Font("Segoe UI", 9F);
            btnResetMatchFilter.ForeColor = Color.FromArgb(51, 65, 85);
            btnResetMatchFilter.Location = new Point(541, 33);
            btnResetMatchFilter.Name = "btnResetMatchFilter";
            btnResetMatchFilter.Size = new Size(80, 26);
            btnResetMatchFilter.TabIndex = 4;
            btnResetMatchFilter.Text = "Xóa lọc";
            btnResetMatchFilter.UseVisualStyleBackColor = false;
            btnResetMatchFilter.Click += btnResetMatchFilter_Click;

            pnlMatchFooter.BackColor = Color.FromArgb(18, 18, 24);
            pnlMatchFooter.Controls.Add(lblMatchSummary);
            pnlMatchFooter.Dock = DockStyle.Bottom;
            pnlMatchFooter.Location = new Point(14, 576);
            pnlMatchFooter.Name = "pnlMatchFooter";
            pnlMatchFooter.Padding = new Padding(10, 0, 10, 0);
            pnlMatchFooter.Size = new Size(621, 32);
            pnlMatchFooter.TabIndex = 2;

            lblMatchSummary.Dock = DockStyle.Fill;
            lblMatchSummary.Font = new Font("Segoe UI", 8.5F);
            lblMatchSummary.ForeColor = Color.FromArgb(156, 163, 175);
            lblMatchSummary.Location = new Point(10, 0);
            lblMatchSummary.Name = "lblMatchSummary";
            lblMatchSummary.Size = new Size(601, 32);
            lblMatchSummary.TabIndex = 0;
            lblMatchSummary.Text = "Hiển thị 0 trận đấu";
            lblMatchSummary.TextAlign = ContentAlignment.MiddleLeft;

            dgvMatches.Dock = DockStyle.Fill;
            dgvMatches.Location = new Point(14, 88);
            dgvMatches.Name = "dgvMatches";
            dgvMatches.Size = new Size(621, 488);
            dgvMatches.TabIndex = 1;
            dgvMatches.CellClick += dgvMatches_CellClick;
            dgvMatches.CellFormatting += dgvMatches_CellFormatting;

            // FrmMatch
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 11, 15);
            ClientSize = new Size(1006, 622);
            Controls.Add(pnlMatchList);
            Controls.Add(pnlMatchSpacer);
            Controls.Add(pnlMatchForm);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(245, 245, 247);
            Name = "FrmMatch";
            Text = "Quản lý Lịch thi đấu & Kết quả";
            Load += FrmMatch_Load;

            pnlMatchList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMatches).EndInit();
            pnlMatchFooter.ResumeLayout(false);
            pnlMatchFilter.ResumeLayout(false);
            pnlMatchFilter.PerformLayout();
            pnlMatchForm.ResumeLayout(false);
            pnlMatchInputs.ResumeLayout(false);
            pnlMatchInputs.PerformLayout();
            tlpMatchButtons.ResumeLayout(false);
            tlpQuickScore.ResumeLayout(false);
            pnlScoreBox.ResumeLayout(false);
            pnlScoreBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numScoreB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numScoreA).EndInit();
            pnlMatchPreview.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMatchList = null!;
        private Panel pnlMatchFilter = null!;
        private Label lblMatchListTitle = null!;
        private TextBox txtSearchMatch = null!;
        private ComboBox cboFilterStatus = null!;
        private ComboBox cboFilterFormat = null!;
        private Button btnResetMatchFilter = null!;
        private Button btnExportMatches = null!;
        private DataGridView dgvMatches = null!;
        private Panel pnlMatchFooter = null!;
        private Label lblMatchSummary = null!;
        private Panel pnlMatchSpacer = null!;
        private Panel pnlMatchForm = null!;
        private Panel pnlMatchPreview = null!;
        private Label lblPreviewBadge = null!;
        private Label lblPreviewScore = null!;
        private Label lblPreviewInfo = null!;
        private Panel pnlMatchInputs = null!;
        private Label lblMatchFormTitle = null!;
        private Label lblTeamA = null!;
        private ComboBox cboTeamA = null!;
        private Label lblTeamB = null!;
        private ComboBox cboTeamB = null!;
        private Button btnSwapTeams = null!;
        private Label lblMatchDate = null!;
        private DateTimePicker dtpMatchDate = null!;
        private Label lblFormat = null!;
        private ComboBox cboFormat = null!;
        private Label lblStatus = null!;
        private ComboBox cboStatus = null!;
        private Panel pnlScoreBox = null!;
        private Label lblScoreTitle = null!;
        private NumericUpDown numScoreA = null!;
        private Label lblScoreSep = null!;
        private NumericUpDown numScoreB = null!;
        private TableLayoutPanel tlpQuickScore = null!;
        private Button btnPlusA = null!;
        private Button btnPlusB = null!;
        private Button btnFinishQuick = null!;
        private TableLayoutPanel tlpMatchButtons = null!;
        private Button btnAddMatch = null!;
        private Button btnUpdateMatch = null!;
        private Button btnDeleteMatch = null!;
        private Button btnClearMatch = null!;
    }
}
