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
            kpiLeader = new EsportKpiCard();
            kpiCompleted = new EsportKpiCard();
            kpiTotalGames = new EsportKpiCard();
            kpiBestDiff = new EsportKpiCard();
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
            tlpRankContent.SuspendLayout();
            pnlRankTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRanking).BeginInit();
            pnlRankToolbar.SuspendLayout();
            tlpRankAnalytics.SuspendLayout();
            pnlTeamHistoryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTeamHistory).BeginInit();
            pnlPointsChartCard.SuspendLayout();
            SuspendLayout();

            // tlpRankCards (Top 4 EsportKpiCard columns)
            tlpRankCards.BackColor = Color.FromArgb(11, 11, 15);
            tlpRankCards.ColumnCount = 4;
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRankCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpRankCards.Controls.Add(kpiLeader, 0, 0);
            tlpRankCards.Controls.Add(kpiCompleted, 1, 0);
            tlpRankCards.Controls.Add(kpiTotalGames, 2, 0);
            tlpRankCards.Controls.Add(kpiBestDiff, 3, 0);
            tlpRankCards.Dock = DockStyle.Top;
            tlpRankCards.Location = new Point(0, 0);
            tlpRankCards.Name = "tlpRankCards";
            tlpRankCards.RowCount = 1;
            tlpRankCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRankCards.Size = new Size(1006, 120);
            tlpRankCards.TabIndex = 0;

            kpiLeader.Dock = DockStyle.Fill;
            kpiLeader.IconGlyph = "trophy";
            kpiLeader.Location = new Point(0, 0);
            kpiLeader.Margin = new Padding(0, 0, 12, 12);
            kpiLeader.Name = "kpiLeader";
            kpiLeader.Size = new Size(239, 108);
            kpiLeader.Subtitle = "0 ĐIỂM • HIỆU SỐ 0";
            kpiLeader.TabIndex = 0;
            kpiLeader.Title = "ĐỘI DẪN ĐẦU (#1)";
            kpiLeader.Value = "Chưa có";

            kpiCompleted.Dock = DockStyle.Fill;
            kpiCompleted.IconGlyph = "match";
            kpiCompleted.Location = new Point(251, 0);
            kpiCompleted.Margin = new Padding(0, 0, 12, 12);
            kpiCompleted.Name = "kpiCompleted";
            kpiCompleted.ProgressValue = 0F;
            kpiCompleted.ShowProgressBar = true;
            kpiCompleted.Size = new Size(239, 108);
            kpiCompleted.Subtitle = "0% TIẾN ĐỘ GIẢI ĐẤU";
            kpiCompleted.TabIndex = 1;
            kpiCompleted.Title = "TRẬN ĐÃ HOÀN THÀNH";
            kpiCompleted.Value = "0 / 0";

            kpiTotalGames.Dock = DockStyle.Fill;
            kpiTotalGames.IconGlyph = "shield";
            kpiTotalGames.Location = new Point(502, 0);
            kpiTotalGames.Margin = new Padding(0, 0, 12, 12);
            kpiTotalGames.Name = "kpiTotalGames";
            kpiTotalGames.Size = new Size(239, 108);
            kpiTotalGames.Subtitle = "TB 0.0 VÁN / TRẬN";
            kpiTotalGames.TabIndex = 2;
            kpiTotalGames.Title = "TỔNG SỐ VÁN ĐÃ ĐẤU";
            kpiTotalGames.Value = "0";

            kpiBestDiff.Dock = DockStyle.Fill;
            kpiBestDiff.IconGlyph = "bolt";
            kpiBestDiff.Location = new Point(753, 0);
            kpiBestDiff.Margin = new Padding(0, 0, 0, 12);
            kpiBestDiff.Name = "kpiBestDiff";
            kpiBestDiff.Size = new Size(253, 108);
            kpiBestDiff.Subtitle = "TỈ LỆ THẮNG: 0%";
            kpiBestDiff.TabIndex = 3;
            kpiBestDiff.Title = "HIỆU SỐ VÁN CAO NHẤT";
            kpiBestDiff.Value = "Chưa có";

            // tlpRankContent (Split Top Table 54% + Bottom Analytics 46%)
            tlpRankContent.BackColor = Color.FromArgb(11, 11, 15);
            tlpRankContent.ColumnCount = 1;
            tlpRankContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRankContent.Controls.Add(pnlRankTable, 0, 0);
            tlpRankContent.Controls.Add(tlpRankAnalytics, 0, 1);
            tlpRankContent.Dock = DockStyle.Fill;
            tlpRankContent.Location = new Point(0, 120);
            tlpRankContent.Name = "tlpRankContent";
            tlpRankContent.RowCount = 2;
            tlpRankContent.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpRankContent.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpRankContent.Size = new Size(1006, 502);
            tlpRankContent.TabIndex = 1;

            // pnlRankTable (Row 0)
            pnlRankTable.BackColor = Color.FromArgb(24, 24, 32);
            pnlRankTable.Controls.Add(dgvRanking);
            pnlRankTable.Controls.Add(pnlRankToolbar);
            pnlRankTable.Dock = DockStyle.Fill;
            pnlRankTable.Location = new Point(0, 0);
            pnlRankTable.Margin = new Padding(0, 0, 0, 12);
            pnlRankTable.Name = "pnlRankTable";
            pnlRankTable.Padding = new Padding(14);
            pnlRankTable.Size = new Size(1006, 259);
            pnlRankTable.TabIndex = 0;

            pnlRankToolbar.BackColor = Color.FromArgb(24, 24, 32);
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
            lblRankTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRankTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblRankTitle.Location = new Point(0, 8);
            lblRankTitle.Name = "lblRankTitle";
            lblRankTitle.Size = new Size(288, 20);
            lblRankTitle.TabIndex = 0;
            lblRankTitle.Text = "BẢNG XẾP HẠNG GIẢI ĐẤU (THẮNG = 3 ĐIỂM)";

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
            btnExportRank.Location = new Point(788, 5);
            btnExportRank.Name = "btnExportRank";
            btnExportRank.Size = new Size(92, 27);
            btnExportRank.TabIndex = 3;
            btnExportRank.Text = "Xuất CSV";
            btnExportRank.Click += btnExportRank_Click;

            btnRefreshRank.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshRank.Location = new Point(888, 5);
            btnRefreshRank.Name = "btnRefreshRank";
            btnRefreshRank.Size = new Size(90, 27);
            btnRefreshRank.TabIndex = 4;
            btnRefreshRank.Text = "Làm mới";
            btnRefreshRank.Click += btnRefreshRank_Click;

            dgvRanking.Dock = DockStyle.Fill;
            dgvRanking.Location = new Point(14, 56);
            dgvRanking.Name = "dgvRanking";
            dgvRanking.Size = new Size(978, 189);
            dgvRanking.TabIndex = 1;
            dgvRanking.CellClick += dgvRanking_CellClick;
            dgvRanking.CellFormatting += dgvRanking_CellFormatting;

            // tlpRankAnalytics (Row 1: Left Chart 52%, Right Team Match History 48%)
            tlpRankAnalytics.BackColor = Color.FromArgb(11, 11, 15);
            tlpRankAnalytics.ColumnCount = 2;
            tlpRankAnalytics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpRankAnalytics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpRankAnalytics.Controls.Add(pnlPointsChartCard, 0, 0);
            tlpRankAnalytics.Controls.Add(pnlTeamHistoryCard, 1, 0);
            tlpRankAnalytics.Dock = DockStyle.Fill;
            tlpRankAnalytics.Location = new Point(0, 271);
            tlpRankAnalytics.Margin = new Padding(0);
            tlpRankAnalytics.Name = "tlpRankAnalytics";
            tlpRankAnalytics.RowCount = 1;
            tlpRankAnalytics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRankAnalytics.Size = new Size(1006, 231);
            tlpRankAnalytics.TabIndex = 1;

            // pnlPointsChartCard (Left)
            pnlPointsChartCard.BackColor = Color.FromArgb(24, 24, 32);
            pnlPointsChartCard.Controls.Add(pnlPointsChart);
            pnlPointsChartCard.Controls.Add(lblPointsChartTitle);
            pnlPointsChartCard.Dock = DockStyle.Fill;
            pnlPointsChartCard.Location = new Point(0, 0);
            pnlPointsChartCard.Margin = new Padding(0, 0, 12, 0);
            pnlPointsChartCard.Name = "pnlPointsChartCard";
            pnlPointsChartCard.Padding = new Padding(14, 12, 14, 12);
            pnlPointsChartCard.Size = new Size(511, 231);
            pnlPointsChartCard.TabIndex = 0;

            lblPointsChartTitle.Dock = DockStyle.Top;
            lblPointsChartTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPointsChartTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblPointsChartTitle.Location = new Point(14, 12);
            lblPointsChartTitle.Name = "lblPointsChartTitle";
            lblPointsChartTitle.Size = new Size(483, 28);
            lblPointsChartTitle.TabIndex = 0;
            lblPointsChartTitle.Text = "BIỂU ĐỒ ĐIỂM SỐ & THÀNH TÍCH CÁC ĐỘI";
            lblPointsChartTitle.UseMnemonic = false;

            pnlPointsChart.BackColor = Color.FromArgb(24, 24, 32);
            pnlPointsChart.Dock = DockStyle.Fill;
            pnlPointsChart.Location = new Point(14, 40);
            pnlPointsChart.Name = "pnlPointsChart";
            pnlPointsChart.Size = new Size(483, 179);
            pnlPointsChart.TabIndex = 1;
            pnlPointsChart.Paint += pnlPointsChart_Paint;
            pnlPointsChart.Resize += pnlPointsChart_Resize;

            // pnlTeamHistoryCard (Right)
            pnlTeamHistoryCard.BackColor = Color.FromArgb(24, 24, 32);
            pnlTeamHistoryCard.Controls.Add(dgvTeamHistory);
            pnlTeamHistoryCard.Controls.Add(lblTeamHistoryTitle);
            pnlTeamHistoryCard.Dock = DockStyle.Fill;
            pnlTeamHistoryCard.Location = new Point(523, 0);
            pnlTeamHistoryCard.Margin = new Padding(0);
            pnlTeamHistoryCard.Name = "pnlTeamHistoryCard";
            pnlTeamHistoryCard.Padding = new Padding(14, 12, 14, 12);
            pnlTeamHistoryCard.Size = new Size(483, 231);
            pnlTeamHistoryCard.TabIndex = 1;

            lblTeamHistoryTitle.Dock = DockStyle.Top;
            lblTeamHistoryTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTeamHistoryTitle.ForeColor = Color.FromArgb(245, 245, 247);
            lblTeamHistoryTitle.Location = new Point(14, 12);
            lblTeamHistoryTitle.Name = "lblTeamHistoryTitle";
            lblTeamHistoryTitle.Size = new Size(455, 28);
            lblTeamHistoryTitle.TabIndex = 0;
            lblTeamHistoryTitle.Text = "LỊCH SỬ THI ĐẤU (NHẤP CHỌN ĐỘI Ở BẢNG TRÊN)";
            lblTeamHistoryTitle.UseMnemonic = false;

            dgvTeamHistory.Dock = DockStyle.Fill;
            dgvTeamHistory.Location = new Point(14, 40);
            dgvTeamHistory.Name = "dgvTeamHistory";
            dgvTeamHistory.Size = new Size(455, 179);
            dgvTeamHistory.TabIndex = 1;
            dgvTeamHistory.CellFormatting += dgvTeamHistory_CellFormatting;

            // FrmRanking
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 11, 15);
            ClientSize = new Size(1006, 622);
            Controls.Add(tlpRankContent);
            Controls.Add(tlpRankCards);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(245, 245, 247);
            Name = "FrmRanking";
            Text = "Bảng xếp hạng & Thống kê";
            Load += FrmRanking_Load;

            tlpRankCards.ResumeLayout(false);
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
        private EsportKpiCard kpiLeader = null!;
        private EsportKpiCard kpiCompleted = null!;
        private EsportKpiCard kpiTotalGames = null!;
        private EsportKpiCard kpiBestDiff = null!;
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
