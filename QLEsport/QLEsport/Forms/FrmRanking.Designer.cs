namespace QLEsport.Forms
{
    partial class FrmRanking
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
            tlpRankCards = new TableLayoutPanel();
            pnlCardBestDiff = new Panel();
            lblBestDiffSub = new Label();
            lblBestDiffValue = new Label();
            lblBestDiffTitle = new Label();
            pnlAccentBestDiff = new Panel();
            pnlCardGames = new Panel();
            lblTotalGamesSub = new Label();
            lblTotalGamesValue = new Label();
            lblTotalGamesTitle = new Label();
            pnlAccentGames = new Panel();
            pnlCardCompleted = new Panel();
            lblCompletedSub = new Label();
            lblCompletedValue = new Label();
            lblCompletedTitle = new Label();
            pnlAccentCompleted = new Panel();
            pnlCardLeader = new Panel();
            lblLeaderSub = new Label();
            lblLeaderValue = new Label();
            lblLeaderTitle = new Label();
            pnlAccentLeader = new Panel();
            tlpRankContent = new TableLayoutPanel();
            pnlRankTable = new Panel();
            dgvRanking = new DataGridView();
            pnlRankToolbar = new Panel();
            btnRefreshRank = new Button();
            btnExportRank = new Button();
            cboFilterRegion = new ComboBox();
            txtSearchRank = new TextBox();
            lblRankTitle = new Label();
            tlpRankAnalytics = new TableLayoutPanel();
            pnlTeamHistoryCard = new Panel();
            dgvTeamHistory = new DataGridView();
            lblTeamHistoryTitle = new Label();
            pnlPointsChartCard = new Panel();
            pnlPointsChart = new Panel();
            lblPointsChartTitle = new Label();

            tlpRankCards.SuspendLayout();
            pnlCardBestDiff.SuspendLayout();
            pnlCardGames.SuspendLayout();
            pnlCardCompleted.SuspendLayout();
            pnlCardLeader.SuspendLayout();
            tlpRankContent.SuspendLayout();
            pnlRankTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRanking).BeginInit();
            pnlRankToolbar.SuspendLayout();
            tlpRankAnalytics.SuspendLayout();
            pnlTeamHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeamHistory).BeginInit();
            pnlPointsChartCard.SuspendLayout();
            SuspendLayout();

            // tlpRankCards (Top 4 KPI cards)
            tlpRankCards.ColumnCount = 4;
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRankCards.Controls.Add(pnlCardLeader, 0, 0);
            tlpRankCards.Controls.Add(pnlCardCompleted, 1, 0);
            tlpRankCards.Controls.Add(pnlCardGames, 2, 0);
            tlpRankCards.Controls.Add(pnlCardBestDiff, 3, 0);
            tlpRankCards.Dock = DockStyle.Top;
            tlpRankCards.Location = new Point(0, 0);
            tlpRankCards.Name = "tlpRankCards";
            tlpRankCards.RowCount = 1;
            tlpRankCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRankCards.Size = new Size(1006, 108);
            tlpRankCards.TabIndex = 0;

            // pnlCardLeader
            pnlCardLeader.BackColor = Color.White;
            pnlCardLeader.Controls.Add(lblLeaderSub);
            pnlCardLeader.Controls.Add(lblLeaderValue);
            pnlCardLeader.Controls.Add(lblLeaderTitle);
            pnlCardLeader.Controls.Add(pnlAccentLeader);
            pnlCardLeader.Dock = DockStyle.Fill;
            pnlCardLeader.Location = new Point(0, 0);
            pnlCardLeader.Margin = new Padding(0, 0, 12, 12);
            pnlCardLeader.Name = "pnlCardLeader";
            pnlCardLeader.Size = new Size(259, 96);
            pnlCardLeader.TabIndex = 0;

            pnlAccentLeader.BackColor = Color.FromArgb(234, 179, 8);
            pnlAccentLeader.Dock = DockStyle.Left;
            pnlAccentLeader.Location = new Point(0, 0);
            pnlAccentLeader.Name = "pnlAccentLeader";
            pnlAccentLeader.Size = new Size(5, 96);
            pnlAccentLeader.TabIndex = 0;

            lblLeaderTitle.AutoSize = true;
            lblLeaderTitle.Font = new Font("Segoe UI", 9F);
            lblLeaderTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblLeaderTitle.Location = new Point(16, 10);
            lblLeaderTitle.Name = "lblLeaderTitle";
            lblLeaderTitle.Size = new Size(108, 15);
            lblLeaderTitle.TabIndex = 1;
            lblLeaderTitle.Text = "Đội dẫn đầu (#1)";

            lblLeaderValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblLeaderValue.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblLeaderValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblLeaderValue.Location = new Point(15, 30);
            lblLeaderValue.Name = "lblLeaderValue";
            lblLeaderValue.Size = new Size(236, 30);
            lblLeaderValue.TabIndex = 2;
            lblLeaderValue.Text = "Chưa có";

            lblLeaderSub.AutoSize = true;
            lblLeaderSub.Font = new Font("Segoe UI", 8.5F);
            lblLeaderSub.ForeColor = Color.FromArgb(180, 83, 9);
            lblLeaderSub.Location = new Point(16, 68);
            lblLeaderSub.Name = "lblLeaderSub";
            lblLeaderSub.Size = new Size(92, 15);
            lblLeaderSub.TabIndex = 3;
            lblLeaderSub.Text = "0 điểm • Hiệu số 0";

            // pnlCardCompleted
            pnlCardCompleted.BackColor = Color.White;
            pnlCardCompleted.Controls.Add(lblCompletedSub);
            pnlCardCompleted.Controls.Add(lblCompletedValue);
            pnlCardCompleted.Controls.Add(lblCompletedTitle);
            pnlCardCompleted.Controls.Add(pnlAccentCompleted);
            pnlCardCompleted.Dock = DockStyle.Fill;
            pnlCardCompleted.Location = new Point(271, 0);
            pnlCardCompleted.Margin = new Padding(0, 0, 12, 12);
            pnlCardCompleted.Name = "pnlCardCompleted";
            pnlCardCompleted.Size = new Size(229, 96);
            pnlCardCompleted.TabIndex = 1;

            pnlAccentCompleted.BackColor = Color.FromArgb(16, 185, 129);
            pnlAccentCompleted.Dock = DockStyle.Left;
            pnlAccentCompleted.Location = new Point(0, 0);
            pnlAccentCompleted.Name = "pnlAccentCompleted";
            pnlAccentCompleted.Size = new Size(5, 96);
            pnlAccentCompleted.TabIndex = 0;

            lblCompletedTitle.AutoSize = true;
            lblCompletedTitle.Font = new Font("Segoe UI", 9F);
            lblCompletedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCompletedTitle.Location = new Point(16, 10);
            lblCompletedTitle.Name = "lblCompletedTitle";
            lblCompletedTitle.Size = new Size(127, 15);
            lblCompletedTitle.TabIndex = 1;
            lblCompletedTitle.Text = "Trận đã hoàn thành";

            lblCompletedValue.AutoSize = true;
            lblCompletedValue.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblCompletedValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblCompletedValue.Location = new Point(15, 28);
            lblCompletedValue.Name = "lblCompletedValue";
            lblCompletedValue.Size = new Size(65, 31);
            lblCompletedValue.TabIndex = 2;
            lblCompletedValue.Text = "0 / 0";

            lblCompletedSub.AutoSize = true;
            lblCompletedSub.Font = new Font("Segoe UI", 8.5F);
            lblCompletedSub.ForeColor = Color.FromArgb(16, 185, 129);
            lblCompletedSub.Location = new Point(16, 68);
            lblCompletedSub.Name = "lblCompletedSub";
            lblCompletedSub.Size = new Size(88, 15);
            lblCompletedSub.TabIndex = 3;
            lblCompletedSub.Text = "0% tiến độ giải";

            // pnlCardGames
            pnlCardGames.BackColor = Color.White;
            pnlCardGames.Controls.Add(lblTotalGamesSub);
            pnlCardGames.Controls.Add(lblTotalGamesValue);
            pnlCardGames.Controls.Add(lblTotalGamesTitle);
            pnlCardGames.Controls.Add(pnlAccentGames);
            pnlCardGames.Dock = DockStyle.Fill;
            pnlCardGames.Location = new Point(512, 0);
            pnlCardGames.Margin = new Padding(0, 0, 12, 12);
            pnlCardGames.Name = "pnlCardGames";
            pnlCardGames.Size = new Size(229, 96);
            pnlCardGames.TabIndex = 2;

            pnlAccentGames.BackColor = Color.FromArgb(79, 70, 229);
            pnlAccentGames.Dock = DockStyle.Left;
            pnlAccentGames.Location = new Point(0, 0);
            pnlAccentGames.Name = "pnlAccentGames";
            pnlAccentGames.Size = new Size(5, 96);
            pnlAccentGames.TabIndex = 0;

            lblTotalGamesTitle.AutoSize = true;
            lblTotalGamesTitle.Font = new Font("Segoe UI", 9F);
            lblTotalGamesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalGamesTitle.Location = new Point(16, 10);
            lblTotalGamesTitle.Name = "lblTotalGamesTitle";
            lblTotalGamesTitle.Size = new Size(118, 15);
            lblTotalGamesTitle.TabIndex = 1;
            lblTotalGamesTitle.Text = "Tổng số ván đã đấu";

            lblTotalGamesValue.AutoSize = true;
            lblTotalGamesValue.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTotalGamesValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalGamesValue.Location = new Point(15, 28);
            lblTotalGamesValue.Name = "lblTotalGamesValue";
            lblTotalGamesValue.Size = new Size(30, 31);
            lblTotalGamesValue.TabIndex = 2;
            lblTotalGamesValue.Text = "0";

            lblTotalGamesSub.AutoSize = true;
            lblTotalGamesSub.Font = new Font("Segoe UI", 8.5F);
            lblTotalGamesSub.ForeColor = Color.FromArgb(79, 70, 229);
            lblTotalGamesSub.Location = new Point(16, 68);
            lblTotalGamesSub.Name = "lblTotalGamesSub";
            lblTotalGamesSub.Size = new Size(92, 15);
            lblTotalGamesSub.TabIndex = 3;
            lblTotalGamesSub.Text = "TB 0.0 ván/trận";

            // pnlCardBestDiff
            pnlCardBestDiff.BackColor = Color.White;
            pnlCardBestDiff.Controls.Add(lblBestDiffSub);
            pnlCardBestDiff.Controls.Add(lblBestDiffValue);
            pnlCardBestDiff.Controls.Add(lblBestDiffTitle);
            pnlCardBestDiff.Controls.Add(pnlAccentBestDiff);
            pnlCardBestDiff.Dock = DockStyle.Fill;
            pnlCardBestDiff.Location = new Point(753, 0);
            pnlCardBestDiff.Margin = new Padding(0, 0, 0, 12);
            pnlCardBestDiff.Name = "pnlCardBestDiff";
            pnlCardBestDiff.Size = new Size(253, 96);
            pnlCardBestDiff.TabIndex = 3;

            pnlAccentBestDiff.BackColor = Color.FromArgb(225, 29, 72);
            pnlAccentBestDiff.Dock = DockStyle.Left;
            pnlAccentBestDiff.Location = new Point(0, 0);
            pnlAccentBestDiff.Name = "pnlAccentBestDiff";
            pnlAccentBestDiff.Size = new Size(5, 96);
            pnlAccentBestDiff.TabIndex = 0;

            lblBestDiffTitle.AutoSize = true;
            lblBestDiffTitle.Font = new Font("Segoe UI", 9F);
            lblBestDiffTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblBestDiffTitle.Location = new Point(16, 10);
            lblBestDiffTitle.Name = "lblBestDiffTitle";
            lblBestDiffTitle.Size = new Size(106, 15);
            lblBestDiffTitle.TabIndex = 1;
            lblBestDiffTitle.Text = "Hiệu số ván cao nhất";

            lblBestDiffValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblBestDiffValue.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblBestDiffValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblBestDiffValue.Location = new Point(15, 30);
            lblBestDiffValue.Name = "lblBestDiffValue";
            lblBestDiffValue.Size = new Size(228, 30);
            lblBestDiffValue.TabIndex = 2;
            lblBestDiffValue.Text = "Chưa có";

            lblBestDiffSub.AutoSize = true;
            lblBestDiffSub.Font = new Font("Segoe UI", 8.5F);
            lblBestDiffSub.ForeColor = Color.FromArgb(225, 29, 72);
            lblBestDiffSub.Location = new Point(16, 68);
            lblBestDiffSub.Name = "lblBestDiffSub";
            lblBestDiffSub.Size = new Size(92, 15);
            lblBestDiffSub.TabIndex = 3;
            lblBestDiffSub.Text = "Tỉ lệ thắng: 0%";

            // tlpRankContent (Split Top Table 54% + Bottom Analytics 46%)
            tlpRankContent.ColumnCount = 1;
            tlpRankContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRankContent.Controls.Add(pnlRankTable, 0, 0);
            tlpRankContent.Controls.Add(tlpRankAnalytics, 0, 1);
            tlpRankContent.Dock = DockStyle.Fill;
            tlpRankContent.Location = new Point(0, 108);
            tlpRankContent.Name = "tlpRankContent";
            tlpRankContent.RowCount = 2;
            tlpRankContent.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpRankContent.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpRankContent.Size = new Size(1006, 514);
            tlpRankContent.TabIndex = 1;

            // pnlRankTable (Row 0)
            pnlRankTable.BackColor = Color.White;
            pnlRankTable.Controls.Add(dgvRanking);
            pnlRankTable.Controls.Add(pnlRankToolbar);
            pnlRankTable.Dock = DockStyle.Fill;
            pnlRankTable.Location = new Point(0, 0);
            pnlRankTable.Margin = new Padding(0, 0, 0, 12);
            pnlRankTable.Name = "pnlRankTable";
            pnlRankTable.Padding = new Padding(14);
            pnlRankTable.Size = new Size(1006, 265);
            pnlRankTable.TabIndex = 0;

            pnlRankToolbar.Controls.Add(btnRefreshRank);
            pnlRankToolbar.Controls.Add(btnExportRank);
            pnlRankToolbar.Controls.Add(cboFilterRegion);
            pnlRankToolbar.Controls.Add(txtSearchRank);
            pnlRankToolbar.Controls.Add(lblRankTitle);
            pnlRankToolbar.Dock = DockStyle.Top;
            pnlRankToolbar.Location = new Point(14, 14);
            pnlRankToolbar.Name = "pnlRankToolbar";
            pnlRankToolbar.Size = new Size(978, 42);
            pnlRankToolbar.TabIndex = 0;

            lblRankTitle.AutoSize = true;
            lblRankTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRankTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblRankTitle.Location = new Point(0, 8);
            lblRankTitle.Name = "lblRankTitle";
            lblRankTitle.Size = new Size(288, 20);
            lblRankTitle.TabIndex = 0;
            lblRankTitle.Text = "Bảng xếp hạng giải đấu (Thắng = 3 điểm)";

            txtSearchRank.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearchRank.BorderStyle = BorderStyle.FixedSingle;
            txtSearchRank.Font = new Font("Segoe UI", 9.5F);
            txtSearchRank.Location = new Point(450, 6);
            txtSearchRank.Name = "txtSearchRank";
            txtSearchRank.PlaceholderText = "Tìm tên đội...";
            txtSearchRank.Size = new Size(166, 24);
            txtSearchRank.TabIndex = 1;
            txtSearchRank.TextChanged += txtSearchRank_TextChanged;

            cboFilterRegion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboFilterRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterRegion.Font = new Font("Segoe UI", 9.5F);
            cboFilterRegion.FormattingEnabled = true;
            cboFilterRegion.Location = new Point(624, 6);
            cboFilterRegion.Name = "cboFilterRegion";
            cboFilterRegion.Size = new Size(156, 24);
            cboFilterRegion.TabIndex = 2;
            cboFilterRegion.SelectedIndexChanged += cboFilterRegion_SelectedIndexChanged;

            btnExportRank.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportRank.BackColor = Color.FromArgb(238, 242, 255);
            btnExportRank.Cursor = Cursors.Hand;
            btnExportRank.FlatAppearance.BorderSize = 0;
            btnExportRank.FlatStyle = FlatStyle.Flat;
            btnExportRank.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportRank.ForeColor = Color.FromArgb(79, 70, 229);
            btnExportRank.Location = new Point(788, 5);
            btnExportRank.Name = "btnExportRank";
            btnExportRank.Size = new Size(92, 27);
            btnExportRank.TabIndex = 3;
            btnExportRank.Text = "Xuất CSV";
            btnExportRank.UseVisualStyleBackColor = false;
            btnExportRank.Click += btnExportRank_Click;

            btnRefreshRank.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshRank.BackColor = Color.FromArgb(79, 70, 229);
            btnRefreshRank.Cursor = Cursors.Hand;
            btnRefreshRank.FlatAppearance.BorderSize = 0;
            btnRefreshRank.FlatStyle = FlatStyle.Flat;
            btnRefreshRank.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshRank.ForeColor = Color.White;
            btnRefreshRank.Location = new Point(888, 5);
            btnRefreshRank.Name = "btnRefreshRank";
            btnRefreshRank.Size = new Size(90, 27);
            btnRefreshRank.TabIndex = 4;
            btnRefreshRank.Text = "Làm mới";
            btnRefreshRank.UseVisualStyleBackColor = false;
            btnRefreshRank.Click += btnRefreshRank_Click;

            dgvRanking.Dock = DockStyle.Fill;
            dgvRanking.Location = new Point(14, 56);
            dgvRanking.Name = "dgvRanking";
            dgvRanking.Size = new Size(978, 195);
            dgvRanking.TabIndex = 1;
            dgvRanking.CellClick += dgvRanking_CellClick;
            dgvRanking.CellFormatting += dgvRanking_CellFormatting;

            // tlpRankAnalytics (Row 1: Left Chart 52%, Right Team Match History 48%)
            tlpRankAnalytics.ColumnCount = 2;
            tlpRankAnalytics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpRankAnalytics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpRankAnalytics.Controls.Add(pnlPointsChartCard, 0, 0);
            tlpRankAnalytics.Controls.Add(pnlTeamHistoryCard, 1, 0);
            tlpRankAnalytics.Dock = DockStyle.Fill;
            tlpRankAnalytics.Location = new Point(0, 277);
            tlpRankAnalytics.Margin = new Padding(0);
            tlpRankAnalytics.Name = "tlpRankAnalytics";
            tlpRankAnalytics.RowCount = 1;
            tlpRankAnalytics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRankAnalytics.Size = new Size(1006, 237);
            tlpRankAnalytics.TabIndex = 1;

            // pnlPointsChartCard (Left)
            pnlPointsChartCard.BackColor = Color.White;
            pnlPointsChartCard.Controls.Add(pnlPointsChart);
            pnlPointsChartCard.Controls.Add(lblPointsChartTitle);
            pnlPointsChartCard.Dock = DockStyle.Fill;
            pnlPointsChartCard.Location = new Point(0, 0);
            pnlPointsChartCard.Margin = new Padding(0, 0, 12, 0);
            pnlPointsChartCard.Name = "pnlPointsChartCard";
            pnlPointsChartCard.Padding = new Padding(14, 12, 14, 12);
            pnlPointsChartCard.Size = new Size(511, 237);
            pnlPointsChartCard.TabIndex = 0;

            lblPointsChartTitle.Dock = DockStyle.Top;
            lblPointsChartTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblPointsChartTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblPointsChartTitle.Location = new Point(14, 12);
            lblPointsChartTitle.Name = "lblPointsChartTitle";
            lblPointsChartTitle.Size = new Size(483, 28);
            lblPointsChartTitle.TabIndex = 0;
            lblPointsChartTitle.Text = "Biểu đồ Điểm số & Thành tích các đội";
            lblPointsChartTitle.UseMnemonic = false;

            pnlPointsChart.BackColor = Color.White;
            pnlPointsChart.Dock = DockStyle.Fill;
            pnlPointsChart.Location = new Point(14, 40);
            pnlPointsChart.Name = "pnlPointsChart";
            pnlPointsChart.Size = new Size(483, 185);
            pnlPointsChart.TabIndex = 1;
            pnlPointsChart.Paint += pnlPointsChart_Paint;
            pnlPointsChart.Resize += pnlPointsChart_Resize;

            // pnlTeamHistoryCard (Right)
            pnlTeamHistoryCard.BackColor = Color.White;
            pnlTeamHistoryCard.Controls.Add(dgvTeamHistory);
            pnlTeamHistoryCard.Controls.Add(lblTeamHistoryTitle);
            pnlTeamHistoryCard.Dock = DockStyle.Fill;
            pnlTeamHistoryCard.Location = new Point(523, 0);
            pnlTeamHistoryCard.Margin = new Padding(0);
            pnlTeamHistoryCard.Name = "pnlTeamHistoryCard";
            pnlTeamHistoryCard.Padding = new Padding(14, 12, 14, 12);
            pnlTeamHistoryCard.Size = new Size(483, 237);
            pnlTeamHistoryCard.TabIndex = 1;

            lblTeamHistoryTitle.Dock = DockStyle.Top;
            lblTeamHistoryTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTeamHistoryTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTeamHistoryTitle.Location = new Point(14, 12);
            lblTeamHistoryTitle.Name = "lblTeamHistoryTitle";
            lblTeamHistoryTitle.Size = new Size(455, 28);
            lblTeamHistoryTitle.TabIndex = 0;
            lblTeamHistoryTitle.Text = "Lịch sử thi đấu (nhấp chọn đội ở bảng trên)";
            lblTeamHistoryTitle.UseMnemonic = false;

            dgvTeamHistory.Dock = DockStyle.Fill;
            dgvTeamHistory.Location = new Point(14, 40);
            dgvTeamHistory.Name = "dgvTeamHistory";
            dgvTeamHistory.Size = new Size(455, 185);
            dgvTeamHistory.TabIndex = 1;
            dgvTeamHistory.CellFormatting += dgvTeamHistory_CellFormatting;

            // FrmRanking
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1006, 622);
            Controls.Add(tlpRankContent);
            Controls.Add(tlpRankCards);
            Font = new Font("Segoe UI", 9F);
            Name = "FrmRanking";
            Text = "Bảng xếp hạng & Thống kê";
            Load += FrmRanking_Load;

            tlpRankCards.ResumeLayout(false);
            pnlCardBestDiff.ResumeLayout(false);
            pnlCardBestDiff.PerformLayout();
            pnlCardGames.ResumeLayout(false);
            pnlCardGames.PerformLayout();
            pnlCardCompleted.ResumeLayout(false);
            pnlCardCompleted.PerformLayout();
            pnlCardLeader.ResumeLayout(false);
            pnlCardLeader.PerformLayout();
            tlpRankContent.ResumeLayout(false);
            pnlRankTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRanking).EndInit();
            pnlRankToolbar.ResumeLayout(false);
            pnlRankToolbar.PerformLayout();
            tlpRankAnalytics.ResumeLayout(false);
            pnlTeamHistoryCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTeamHistory).EndInit();
            pnlPointsChartCard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpRankCards = null!;
        private Panel pnlCardLeader = null!;
        private Panel pnlAccentLeader = null!;
        private Label lblLeaderTitle = null!;
        private Label lblLeaderValue = null!;
        private Label lblLeaderSub = null!;
        private Panel pnlCardCompleted = null!;
        private Panel pnlAccentCompleted = null!;
        private Label lblCompletedTitle = null!;
        private Label lblCompletedValue = null!;
        private Label lblCompletedSub = null!;
        private Panel pnlCardGames = null!;
        private Panel pnlAccentGames = null!;
        private Label lblTotalGamesTitle = null!;
        private Label lblTotalGamesValue = null!;
        private Label lblTotalGamesSub = null!;
        private Panel pnlCardBestDiff = null!;
        private Panel pnlAccentBestDiff = null!;
        private Label lblBestDiffTitle = null!;
        private Label lblBestDiffValue = null!;
        private Label lblBestDiffSub = null!;
        private TableLayoutPanel tlpRankContent = null!;
        private Panel pnlRankTable = null!;
        private Panel pnlRankToolbar = null!;
        private Label lblRankTitle = null!;
        private TextBox txtSearchRank = null!;
        private ComboBox cboFilterRegion = null!;
        private Button btnExportRank = null!;
        private Button btnRefreshRank = null!;
        private DataGridView dgvRanking = null!;
        private TableLayoutPanel tlpRankAnalytics = null!;
        private Panel pnlPointsChartCard = null!;
        private Label lblPointsChartTitle = null!;
        private Panel pnlPointsChart = null!;
        private Panel pnlTeamHistoryCard = null!;
        private Label lblTeamHistoryTitle = null!;
        private DataGridView dgvTeamHistory = null!;
    }
}
