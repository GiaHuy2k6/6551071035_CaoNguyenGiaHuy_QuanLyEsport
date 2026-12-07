namespace QLEsport.Forms
{
    partial class FrmRanking
    {
        private System.ComponentModel.IContainer? components = null;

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
            tlpRankCards = new TableLayoutPanel();
            pnlCardGames = new Panel();
            lblTotalGamesValue = new Label();
            lblTotalGamesTitle = new Label();
            pnlAccentGames = new Panel();
            pnlCardCompleted = new Panel();
            lblCompletedValue = new Label();
            lblCompletedTitle = new Label();
            pnlAccentCompleted = new Panel();
            pnlCardLeader = new Panel();
            lblLeaderValue = new Label();
            lblLeaderTitle = new Label();
            pnlAccentLeader = new Panel();
            pnlRankTable = new Panel();
            dgvRanking = new DataGridView();
            pnlRankToolbar = new Panel();
            btnRefreshRank = new Button();
            cboFilterRegion = new ComboBox();
            lblRankTitle = new Label();

            tlpRankCards.SuspendLayout();
            pnlCardGames.SuspendLayout();
            pnlCardCompleted.SuspendLayout();
            pnlCardLeader.SuspendLayout();
            pnlRankTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRanking).BeginInit();
            pnlRankToolbar.SuspendLayout();
            SuspendLayout();

            // tlpRankCards
            tlpRankCards.ColumnCount = 3;
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpRankCards.Controls.Add(pnlCardLeader, 0, 0);
            tlpRankCards.Controls.Add(pnlCardCompleted, 1, 0);
            tlpRankCards.Controls.Add(pnlCardGames, 2, 0);
            tlpRankCards.Dock = DockStyle.Top;
            tlpRankCards.Location = new Point(0, 0);
            tlpRankCards.Name = "tlpRankCards";
            tlpRankCards.RowCount = 1;
            tlpRankCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRankCards.Size = new Size(960, 112);
            tlpRankCards.TabIndex = 0;

            // pnlCardLeader
            pnlCardLeader.BackColor = Color.White;
            pnlCardLeader.Controls.Add(lblLeaderValue);
            pnlCardLeader.Controls.Add(lblLeaderTitle);
            pnlCardLeader.Controls.Add(pnlAccentLeader);
            pnlCardLeader.Dock = DockStyle.Fill;
            pnlCardLeader.Location = new Point(0, 0);
            pnlCardLeader.Margin = new Padding(0, 0, 12, 14);
            pnlCardLeader.Name = "pnlCardLeader";
            pnlCardLeader.Size = new Size(333, 98);
            pnlCardLeader.TabIndex = 0;

            pnlAccentLeader.BackColor = Color.FromArgb(234, 179, 8);
            pnlAccentLeader.Dock = DockStyle.Left;
            pnlAccentLeader.Location = new Point(0, 0);
            pnlAccentLeader.Name = "pnlAccentLeader";
            pnlAccentLeader.Size = new Size(5, 98);
            pnlAccentLeader.TabIndex = 0;

            lblLeaderTitle.AutoSize = true;
            lblLeaderTitle.Font = new Font("Segoe UI", 9.5F);
            lblLeaderTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLeaderTitle.Location = new Point(20, 16);
            lblLeaderTitle.Name = "lblLeaderTitle";
            lblLeaderTitle.Size = new Size(115, 17);
            lblLeaderTitle.TabIndex = 1;
            lblLeaderTitle.Text = "Đội dẫn đầu (#1)";

            lblLeaderValue.AutoSize = true;
            lblLeaderValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLeaderValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblLeaderValue.Location = new Point(19, 44);
            lblLeaderValue.Name = "lblLeaderValue";
            lblLeaderValue.Size = new Size(109, 30);
            lblLeaderValue.TabIndex = 2;
            lblLeaderValue.Text = "Chưa có";

            // pnlCardCompleted
            pnlCardCompleted.BackColor = Color.White;
            pnlCardCompleted.Controls.Add(lblCompletedValue);
            pnlCardCompleted.Controls.Add(lblCompletedTitle);
            pnlCardCompleted.Controls.Add(pnlAccentCompleted);
            pnlCardCompleted.Dock = DockStyle.Fill;
            pnlCardCompleted.Location = new Point(345, 0);
            pnlCardCompleted.Margin = new Padding(0, 0, 12, 14);
            pnlCardCompleted.Name = "pnlCardCompleted";
            pnlCardCompleted.Size = new Size(295, 98);
            pnlCardCompleted.TabIndex = 1;

            pnlAccentCompleted.BackColor = Color.FromArgb(16, 185, 129);
            pnlAccentCompleted.Dock = DockStyle.Left;
            pnlAccentCompleted.Location = new Point(0, 0);
            pnlAccentCompleted.Name = "pnlAccentCompleted";
            pnlAccentCompleted.Size = new Size(5, 98);
            pnlAccentCompleted.TabIndex = 0;

            lblCompletedTitle.AutoSize = true;
            lblCompletedTitle.Font = new Font("Segoe UI", 9.5F);
            lblCompletedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCompletedTitle.Location = new Point(20, 16);
            lblCompletedTitle.Name = "lblCompletedTitle";
            lblCompletedTitle.Size = new Size(141, 17);
            lblCompletedTitle.TabIndex = 1;
            lblCompletedTitle.Text = "Trận đấu đã hoàn thành";

            lblCompletedValue.AutoSize = true;
            lblCompletedValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblCompletedValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblCompletedValue.Location = new Point(19, 41);
            lblCompletedValue.Name = "lblCompletedValue";
            lblCompletedValue.Size = new Size(65, 36);
            lblCompletedValue.TabIndex = 2;
            lblCompletedValue.Text = "0 / 0";

            // pnlCardGames
            pnlCardGames.BackColor = Color.White;
            pnlCardGames.Controls.Add(lblTotalGamesValue);
            pnlCardGames.Controls.Add(lblTotalGamesTitle);
            pnlCardGames.Controls.Add(pnlAccentGames);
            pnlCardGames.Dock = DockStyle.Fill;
            pnlCardGames.Location = new Point(652, 0);
            pnlCardGames.Margin = new Padding(0, 0, 0, 14);
            pnlCardGames.Name = "pnlCardGames";
            pnlCardGames.Size = new Size(308, 98);
            pnlCardGames.TabIndex = 2;

            pnlAccentGames.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccentGames.Dock = DockStyle.Left;
            pnlAccentGames.Location = new Point(0, 0);
            pnlAccentGames.Name = "pnlAccentGames";
            pnlAccentGames.Size = new Size(5, 98);
            pnlAccentGames.TabIndex = 0;

            lblTotalGamesTitle.AutoSize = true;
            lblTotalGamesTitle.Font = new Font("Segoe UI", 9.5F);
            lblTotalGamesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalGamesTitle.Location = new Point(20, 16);
            lblTotalGamesTitle.Name = "lblTotalGamesTitle";
            lblTotalGamesTitle.Size = new Size(125, 17);
            lblTotalGamesTitle.TabIndex = 1;
            lblTotalGamesTitle.Text = "Tổng số ván đã đấu";

            lblTotalGamesValue.AutoSize = true;
            lblTotalGamesValue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTotalGamesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalGamesValue.Location = new Point(19, 41);
            lblTotalGamesValue.Name = "lblTotalGamesValue";
            lblTotalGamesValue.Size = new Size(31, 36);
            lblTotalGamesValue.TabIndex = 2;
            lblTotalGamesValue.Text = "0";

            // pnlRankTable
            pnlRankTable.BackColor = Color.White;
            pnlRankTable.Controls.Add(dgvRanking);
            pnlRankTable.Controls.Add(pnlRankToolbar);
            pnlRankTable.Dock = DockStyle.Fill;
            pnlRankTable.Location = new Point(0, 112);
            pnlRankTable.Name = "pnlRankTable";
            pnlRankTable.Padding = new Padding(16);
            pnlRankTable.Size = new Size(960, 508);
            pnlRankTable.TabIndex = 1;

            pnlRankToolbar.Controls.Add(btnRefreshRank);
            pnlRankToolbar.Controls.Add(cboFilterRegion);
            pnlRankToolbar.Controls.Add(lblRankTitle);
            pnlRankToolbar.Dock = DockStyle.Top;
            pnlRankToolbar.Location = new Point(16, 16);
            pnlRankToolbar.Name = "pnlRankToolbar";
            pnlRankToolbar.Size = new Size(928, 48);
            pnlRankToolbar.TabIndex = 0;

            lblRankTitle.AutoSize = true;
            lblRankTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblRankTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRankTitle.Location = new Point(0, 10);
            lblRankTitle.Name = "lblRankTitle";
            lblRankTitle.Size = new Size(305, 21);
            lblRankTitle.TabIndex = 0;
            lblRankTitle.Text = "Bảng xếp hạng giải đấu (Thắng = 3 điểm)";

            cboFilterRegion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterRegion.Font = new Font("Segoe UI", 9.5F);
            cboFilterRegion.FormattingEnabled = true;
            cboFilterRegion.Location = new Point(628, 8);
            cboFilterRegion.Name = "cboFilterRegion";
            cboFilterRegion.Size = new Size(182, 24);
            cboFilterRegion.TabIndex = 1;
            cboFilterRegion.SelectedIndexChanged += cboFilterRegion_SelectedIndexChanged;

            btnRefreshRank.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshRank.BackColor = Color.FromArgb(79, 70, 229);
            btnRefreshRank.Cursor = Cursors.Hand;
            btnRefreshRank.FlatAppearance.BorderSize = 0;
            btnRefreshRank.FlatStyle = FlatStyle.Flat;
            btnRefreshRank.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRefreshRank.ForeColor = Color.White;
            btnRefreshRank.Location = new Point(820, 6);
            btnRefreshRank.Name = "btnRefreshRank";
            btnRefreshRank.Size = new Size(108, 30);
            btnRefreshRank.TabIndex = 2;
            btnRefreshRank.Text = "Làm mới";
            btnRefreshRank.UseVisualStyleBackColor = false;
            btnRefreshRank.Click += btnRefreshRank_Click;

            dgvRanking.Dock = DockStyle.Fill;
            dgvRanking.Location = new Point(16, 64);
            dgvRanking.Name = "dgvRanking";
            dgvRanking.Size = new Size(928, 428);
            dgvRanking.TabIndex = 1;
            dgvRanking.CellFormatting += dgvRanking_CellFormatting;

            // FrmRanking
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(960, 620);
            Controls.Add(pnlRankTable);
            Controls.Add(tlpRankCards);
            Font = new Font("Segoe UI", 9F);
            Name = "FrmRanking";
            Text = "Bảng xếp hạng & Thống kê";
            Load += FrmRanking_Load;

            tlpRankCards.ResumeLayout(false);
            pnlCardGames.ResumeLayout(false);
            pnlCardGames.PerformLayout();
            pnlCardCompleted.ResumeLayout(false);
            pnlCardCompleted.PerformLayout();
            pnlCardLeader.ResumeLayout(false);
            pnlCardLeader.PerformLayout();
            pnlRankTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRanking).EndInit();
            pnlRankToolbar.ResumeLayout(false);
            pnlRankToolbar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRankCards = null!;
        private Panel pnlCardLeader = null!;
        private Panel pnlAccentLeader = null!;
        private Label lblLeaderTitle = null!;
        private Label lblLeaderValue = null!;
        private Panel pnlCardCompleted = null!;
        private Panel pnlAccentCompleted = null!;
        private Label lblCompletedTitle = null!;
        private Label lblCompletedValue = null!;
        private Panel pnlCardGames = null!;
        private Panel pnlAccentGames = null!;
        private Label lblTotalGamesTitle = null!;
        private Label lblTotalGamesValue = null!;
        private Panel pnlRankTable = null!;
        private Panel pnlRankToolbar = null!;
        private Label lblRankTitle = null!;
        private ComboBox cboFilterRegion = null!;
        private Button btnRefreshRank = null!;
        private DataGridView dgvRanking = null!;
    }
}
