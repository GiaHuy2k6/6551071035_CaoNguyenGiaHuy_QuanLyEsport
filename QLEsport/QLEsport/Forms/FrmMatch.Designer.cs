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
            pnlMatchFilter = new Panel();
            btnResetMatchFilter = new Button();
            cboFilterStatus = new ComboBox();
            txtSearchMatch = new TextBox();
            lblMatchListTitle = new Label();
            pnlMatchSpacer = new Panel();
            pnlMatchForm = new Panel();
            tlpMatchButtons = new TableLayoutPanel();
            btnClearMatch = new Button();
            btnDeleteMatch = new Button();
            btnUpdateMatch = new Button();
            btnAddMatch = new Button();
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
            cboTeamB = new ComboBox();
            lblTeamB = new Label();
            cboTeamA = new ComboBox();
            lblTeamA = new Label();
            lblMatchFormTitle = new Label();

            pnlMatchList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatches).BeginInit();
            pnlMatchFilter.SuspendLayout();
            pnlMatchForm.SuspendLayout();
            tlpMatchButtons.SuspendLayout();
            pnlScoreBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numScoreB).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numScoreA).BeginInit();
            SuspendLayout();

            // pnlMatchForm (Right)
            pnlMatchForm.AutoScroll = true;
            pnlMatchForm.BackColor = Color.White;
            pnlMatchForm.Controls.Add(tlpMatchButtons);
            pnlMatchForm.Controls.Add(pnlScoreBox);
            pnlMatchForm.Controls.Add(cboStatus);
            pnlMatchForm.Controls.Add(lblStatus);
            pnlMatchForm.Controls.Add(cboFormat);
            pnlMatchForm.Controls.Add(lblFormat);
            pnlMatchForm.Controls.Add(dtpMatchDate);
            pnlMatchForm.Controls.Add(lblMatchDate);
            pnlMatchForm.Controls.Add(cboTeamB);
            pnlMatchForm.Controls.Add(lblTeamB);
            pnlMatchForm.Controls.Add(cboTeamA);
            pnlMatchForm.Controls.Add(lblTeamA);
            pnlMatchForm.Controls.Add(lblMatchFormTitle);
            pnlMatchForm.Dock = DockStyle.Right;
            pnlMatchForm.Location = new Point(635, 0);
            pnlMatchForm.Name = "pnlMatchForm";
            pnlMatchForm.Padding = new Padding(18);
            pnlMatchForm.Size = new Size(325, 620);
            pnlMatchForm.TabIndex = 2;

            lblMatchFormTitle.AutoSize = true;
            lblMatchFormTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMatchFormTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblMatchFormTitle.Location = new Point(18, 14);
            lblMatchFormTitle.Name = "lblMatchFormTitle";
            lblMatchFormTitle.Size = new Size(156, 21);
            lblMatchFormTitle.TabIndex = 0;
            lblMatchFormTitle.Text = "Thông tin Trận đấu";

            lblTeamA.AutoSize = true;
            lblTeamA.Font = new Font("Segoe UI", 9.5F);
            lblTeamA.ForeColor = Color.FromArgb(51, 65, 85);
            lblTeamA.Location = new Point(18, 46);
            lblTeamA.Name = "lblTeamA";
            lblTeamA.Size = new Size(64, 17);
            lblTeamA.TabIndex = 1;
            lblTeamA.Text = "Đội A (*)";

            cboTeamA.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTeamA.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTeamA.Font = new Font("Segoe UI", 10F);
            cboTeamA.FormattingEnabled = true;
            cboTeamA.Location = new Point(18, 66);
            cboTeamA.Name = "cboTeamA";
            cboTeamA.Size = new Size(289, 25);
            cboTeamA.TabIndex = 2;

            lblTeamB.AutoSize = true;
            lblTeamB.Font = new Font("Segoe UI", 9.5F);
            lblTeamB.ForeColor = Color.FromArgb(51, 65, 85);
            lblTeamB.Location = new Point(18, 100);
            lblTeamB.Name = "lblTeamB";
            lblTeamB.Size = new Size(63, 17);
            lblTeamB.TabIndex = 3;
            lblTeamB.Text = "Đội B (*)";

            cboTeamB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboTeamB.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTeamB.Font = new Font("Segoe UI", 10F);
            cboTeamB.FormattingEnabled = true;
            cboTeamB.Location = new Point(18, 120);
            cboTeamB.Name = "cboTeamB";
            cboTeamB.Size = new Size(289, 25);
            cboTeamB.TabIndex = 4;

            lblMatchDate.AutoSize = true;
            lblMatchDate.Font = new Font("Segoe UI", 9.5F);
            lblMatchDate.ForeColor = Color.FromArgb(51, 65, 85);
            lblMatchDate.Location = new Point(18, 154);
            lblMatchDate.Name = "lblMatchDate";
            lblMatchDate.Size = new Size(106, 17);
            lblMatchDate.TabIndex = 5;
            lblMatchDate.Text = "Thời gian thi đấu";

            dtpMatchDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpMatchDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpMatchDate.Font = new Font("Segoe UI", 10F);
            dtpMatchDate.Format = DateTimePickerFormat.Custom;
            dtpMatchDate.Location = new Point(18, 174);
            dtpMatchDate.Name = "dtpMatchDate";
            dtpMatchDate.Size = new Size(289, 25);
            dtpMatchDate.TabIndex = 6;

            lblFormat.AutoSize = true;
            lblFormat.Font = new Font("Segoe UI", 9.5F);
            lblFormat.ForeColor = Color.FromArgb(51, 65, 85);
            lblFormat.Location = new Point(18, 208);
            lblFormat.Name = "lblFormat";
            lblFormat.Size = new Size(62, 17);
            lblFormat.TabIndex = 7;
            lblFormat.Text = "Thể thức";

            cboFormat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFormat.Font = new Font("Segoe UI", 10F);
            cboFormat.FormattingEnabled = true;
            cboFormat.Items.AddRange(["BO1", "BO3", "BO5"]);
            cboFormat.Location = new Point(18, 228);
            cboFormat.Name = "cboFormat";
            cboFormat.Size = new Size(289, 25);
            cboFormat.TabIndex = 8;

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F);
            lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblStatus.Location = new Point(18, 262);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(71, 17);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Trạng thái";

            cboStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 10F);
            cboStatus.FormattingEnabled = true;
            cboStatus.Items.AddRange(["Chưa đấu", "Đang đấu", "Đã kết thúc"]);
            cboStatus.Location = new Point(18, 282);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(289, 25);
            cboStatus.TabIndex = 10;

            // pnlScoreBox
            pnlScoreBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlScoreBox.BackColor = Color.FromArgb(248, 250, 252);
            pnlScoreBox.BorderStyle = BorderStyle.FixedSingle;
            pnlScoreBox.Controls.Add(numScoreB);
            pnlScoreBox.Controls.Add(lblScoreSep);
            pnlScoreBox.Controls.Add(numScoreA);
            pnlScoreBox.Controls.Add(lblScoreTitle);
            pnlScoreBox.Location = new Point(18, 320);
            pnlScoreBox.Name = "pnlScoreBox";
            pnlScoreBox.Size = new Size(289, 78);
            pnlScoreBox.TabIndex = 11;

            lblScoreTitle.AutoSize = true;
            lblScoreTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblScoreTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblScoreTitle.Location = new Point(84, 8);
            lblScoreTitle.Name = "lblScoreTitle";
            lblScoreTitle.Size = new Size(122, 15);
            lblScoreTitle.TabIndex = 0;
            lblScoreTitle.Text = "Tỉ số (Đội A  :  Đội B)";

            numScoreA.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numScoreA.Location = new Point(36, 32);
            numScoreA.Maximum = new decimal([10, 0, 0, 0]);
            numScoreA.Name = "numScoreA";
            numScoreA.Size = new Size(84, 29);
            numScoreA.TabIndex = 1;
            numScoreA.TextAlign = HorizontalAlignment.Center;

            lblScoreSep.AutoSize = true;
            lblScoreSep.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblScoreSep.ForeColor = Color.FromArgb(15, 23, 42);
            lblScoreSep.Location = new Point(136, 32);
            lblScoreSep.Name = "lblScoreSep";
            lblScoreSep.Size = new Size(17, 25);
            lblScoreSep.TabIndex = 2;
            lblScoreSep.Text = ":";

            numScoreB.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numScoreB.Location = new Point(168, 32);
            numScoreB.Maximum = new decimal([10, 0, 0, 0]);
            numScoreB.Name = "numScoreB";
            numScoreB.Size = new Size(84, 29);
            numScoreB.TabIndex = 3;
            numScoreB.TextAlign = HorizontalAlignment.Center;

            // tlpMatchButtons
            tlpMatchButtons.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpMatchButtons.ColumnCount = 2;
            tlpMatchButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMatchButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpMatchButtons.Controls.Add(btnAddMatch, 0, 0);
            tlpMatchButtons.Controls.Add(btnUpdateMatch, 1, 0);
            tlpMatchButtons.Controls.Add(btnDeleteMatch, 0, 1);
            tlpMatchButtons.Controls.Add(btnClearMatch, 1, 1);
            tlpMatchButtons.Location = new Point(18, 412);
            tlpMatchButtons.Name = "tlpMatchButtons";
            tlpMatchButtons.RowCount = 2;
            tlpMatchButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMatchButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpMatchButtons.Size = new Size(289, 88);
            tlpMatchButtons.TabIndex = 12;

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
            pnlMatchSpacer.BackColor = Color.FromArgb(241, 245, 249);
            pnlMatchSpacer.Dock = DockStyle.Right;
            pnlMatchSpacer.Location = new Point(621, 0);
            pnlMatchSpacer.Name = "pnlMatchSpacer";
            pnlMatchSpacer.Size = new Size(14, 620);
            pnlMatchSpacer.TabIndex = 1;

            // pnlMatchList (Left)
            pnlMatchList.BackColor = Color.White;
            pnlMatchList.Controls.Add(dgvMatches);
            pnlMatchList.Controls.Add(pnlMatchFilter);
            pnlMatchList.Dock = DockStyle.Fill;
            pnlMatchList.Location = new Point(0, 0);
            pnlMatchList.Name = "pnlMatchList";
            pnlMatchList.Padding = new Padding(16);
            pnlMatchList.Size = new Size(621, 620);
            pnlMatchList.TabIndex = 0;

            pnlMatchFilter.Controls.Add(btnResetMatchFilter);
            pnlMatchFilter.Controls.Add(cboFilterStatus);
            pnlMatchFilter.Controls.Add(txtSearchMatch);
            pnlMatchFilter.Controls.Add(lblMatchListTitle);
            pnlMatchFilter.Dock = DockStyle.Top;
            pnlMatchFilter.Location = new Point(16, 16);
            pnlMatchFilter.Name = "pnlMatchFilter";
            pnlMatchFilter.Size = new Size(589, 76);
            pnlMatchFilter.TabIndex = 0;

            lblMatchListTitle.AutoSize = true;
            lblMatchListTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMatchListTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblMatchListTitle.Location = new Point(0, 2);
            lblMatchListTitle.Name = "lblMatchListTitle";
            lblMatchListTitle.Size = new Size(216, 21);
            lblMatchListTitle.TabIndex = 0;
            lblMatchListTitle.Text = "Danh sách Lịch thi đấu & Kết quả";
            lblMatchListTitle.UseMnemonic = false;

            txtSearchMatch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchMatch.BorderStyle = BorderStyle.FixedSingle;
            txtSearchMatch.Font = new Font("Segoe UI", 10F);
            txtSearchMatch.Location = new Point(0, 34);
            txtSearchMatch.Name = "txtSearchMatch";
            txtSearchMatch.PlaceholderText = "Tìm theo tên đội hoặc thể thức...";
            txtSearchMatch.Size = new Size(318, 25);
            txtSearchMatch.TabIndex = 1;
            txtSearchMatch.TextChanged += txtSearchMatch_TextChanged;

            cboFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterStatus.Font = new Font("Segoe UI", 9.5F);
            cboFilterStatus.FormattingEnabled = true;
            cboFilterStatus.Items.AddRange(["-- Tất cả trạng thái --", "Chưa đấu", "Đang đấu", "Đã kết thúc"]);
            cboFilterStatus.Location = new Point(326, 34);
            cboFilterStatus.Name = "cboFilterStatus";
            cboFilterStatus.Size = new Size(169, 24);
            cboFilterStatus.TabIndex = 2;
            cboFilterStatus.SelectedIndexChanged += cboFilterStatus_SelectedIndexChanged;

            btnResetMatchFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnResetMatchFilter.BackColor = Color.FromArgb(241, 245, 249);
            btnResetMatchFilter.Cursor = Cursors.Hand;
            btnResetMatchFilter.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnResetMatchFilter.FlatStyle = FlatStyle.Flat;
            btnResetMatchFilter.Font = new Font("Segoe UI", 9F);
            btnResetMatchFilter.ForeColor = Color.FromArgb(51, 65, 85);
            btnResetMatchFilter.Location = new Point(503, 33);
            btnResetMatchFilter.Name = "btnResetMatchFilter";
            btnResetMatchFilter.Size = new Size(86, 27);
            btnResetMatchFilter.TabIndex = 3;
            btnResetMatchFilter.Text = "Xóa lọc";
            btnResetMatchFilter.UseVisualStyleBackColor = false;
            btnResetMatchFilter.Click += btnResetMatchFilter_Click;

            dgvMatches.Dock = DockStyle.Fill;
            dgvMatches.Location = new Point(16, 92);
            dgvMatches.Name = "dgvMatches";
            dgvMatches.Size = new Size(589, 512);
            dgvMatches.TabIndex = 1;
            dgvMatches.CellClick += dgvMatches_CellClick;
            dgvMatches.CellFormatting += dgvMatches_CellFormatting;

            // FrmMatch
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(960, 620);
            Controls.Add(pnlMatchList);
            Controls.Add(pnlMatchSpacer);
            Controls.Add(pnlMatchForm);
            Font = new Font("Segoe UI", 9F);
            Name = "FrmMatch";
            Text = "Quản lý Lịch thi đấu & Kết quả";
            Load += FrmMatch_Load;

            pnlMatchList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMatches).EndInit();
            pnlMatchFilter.ResumeLayout(false);
            pnlMatchFilter.PerformLayout();
            pnlMatchForm.ResumeLayout(false);
            pnlMatchForm.PerformLayout();
            tlpMatchButtons.ResumeLayout(false);
            pnlScoreBox.ResumeLayout(false);
            pnlScoreBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numScoreB).EndInit();
            ((System.ComponentModel.ISupportInitialize)numScoreA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMatchList = null!;
        private Panel pnlMatchFilter = null!;
        private Label lblMatchListTitle = null!;
        private TextBox txtSearchMatch = null!;
        private ComboBox cboFilterStatus = null!;
        private Button btnResetMatchFilter = null!;
        private DataGridView dgvMatches = null!;
        private Panel pnlMatchSpacer = null!;
        private Panel pnlMatchForm = null!;
        private Label lblMatchFormTitle = null!;
        private Label lblTeamA = null!;
        private ComboBox cboTeamA = null!;
        private Label lblTeamB = null!;
        private ComboBox cboTeamB = null!;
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
        private TableLayoutPanel tlpMatchButtons = null!;
        private Button btnAddMatch = null!;
        private Button btnUpdateMatch = null!;
        private Button btnDeleteMatch = null!;
        private Button btnClearMatch = null!;
    }
}
