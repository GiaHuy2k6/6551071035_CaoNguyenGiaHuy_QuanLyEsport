using Microsoft.EntityFrameworkCore;
using QLEsport.Data;

namespace QLEsport.Forms
{
    public partial class FrmRanking : Form
    {
        private bool _isLoadingRegions;

        public FrmRanking()
        {
            InitializeComponent();
            UiHelper.StyleDataGridView(dgvRanking);
        }

        private void FrmRanking_Load(object? sender, EventArgs e)
        {
            LoadRegionFilter();
            LoadRankingData();
        }

        private void LoadRegionFilter()
        {
            _isLoadingRegions = true;
            try
            {
                using var db = new AppDbContext();
                var regions = db.Teams
                    .AsNoTracking()
                    .Select(t => t.Region)
                    .Where(r => !string.IsNullOrWhiteSpace(r))
                    .Distinct()
                    .OrderBy(r => r)
                    .ToList();

                var selectedBefore = cboFilterRegion.SelectedItem?.ToString();
                cboFilterRegion.Items.Clear();
                cboFilterRegion.Items.Add("-- Tất cả khu vực --");
                foreach (var r in regions)
                {
                    cboFilterRegion.Items.Add(r);
                }

                if (!string.IsNullOrEmpty(selectedBefore) && cboFilterRegion.Items.Contains(selectedBefore))
                    cboFilterRegion.SelectedItem = selectedBefore;
                else
                    cboFilterRegion.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingRegions = false;
            }
        }

        private void LoadRankingData()
        {
            using var db = new AppDbContext();

            var regionFilter = cboFilterRegion.SelectedIndex > 0
                ? cboFilterRegion.SelectedItem?.ToString()
                : null;

            var teamsQuery = db.Teams.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(regionFilter))
            {
                teamsQuery = teamsQuery.Where(t => t.Region == regionFilter);
            }

            var teams = teamsQuery.ToList();
            var allMatches = db.Matches.AsNoTracking().ToList();
            var finishedMatches = allMatches.Where(m => m.Status == "Đã kết thúc").ToList();

            var standings = teams
                .Select(t =>
                {
                    int played = 0;
                    int wins = 0;
                    int losses = 0;
                    int gamesWon = 0;
                    int gamesLost = 0;

                    foreach (var m in finishedMatches)
                    {
                        if (m.TeamAId == t.TeamId)
                        {
                            played++;
                            gamesWon += m.ScoreA;
                            gamesLost += m.ScoreB;
                            if (m.ScoreA > m.ScoreB) wins++;
                            else if (m.ScoreA < m.ScoreB) losses++;
                        }
                        else if (m.TeamBId == t.TeamId)
                        {
                            played++;
                            gamesWon += m.ScoreB;
                            gamesLost += m.ScoreA;
                            if (m.ScoreB > m.ScoreA) wins++;
                            else if (m.ScoreB < m.ScoreA) losses++;
                        }
                    }

                    int diff = gamesWon - gamesLost;
                    double winRate = played > 0 ? (double)wins / played * 100.0 : 0.0;
                    int points = wins * 3;

                    return new
                    {
                        t.TeamName,
                        t.Tag,
                        t.Region,
                        Played = played,
                        Wins = wins,
                        Losses = losses,
                        WinRate = $"{winRate:0.#}%",
                        DiffValue = diff,
                        DiffDisplay = diff > 0 ? $"+{diff}" : diff.ToString(),
                        Points = points
                    };
                })
                .OrderByDescending(x => x.Points)
                .ThenByDescending(x => x.DiffValue)
                .ThenByDescending(x => x.Wins)
                .ThenBy(x => x.TeamName)
                .Select((x, idx) => new
                {
                    RankNum = idx + 1,
                    RankDisplay = $"#{idx + 1}",
                    x.TeamName,
                    x.Tag,
                    x.Region,
                    x.Played,
                    x.Wins,
                    x.Losses,
                    x.WinRate,
                    x.DiffDisplay,
                    x.DiffValue,
                    x.Points
                })
                .ToList();

            // Update KPI cards
            var leader = standings.FirstOrDefault();
            lblLeaderValue.Text = leader != null
                ? $"{leader.TeamName} ({leader.Points} đ)"
                : "Chưa có dữ liệu";

            lblCompletedValue.Text = $"{finishedMatches.Count} / {allMatches.Count}";
            lblTotalGamesValue.Text = finishedMatches.Sum(m => m.ScoreA + m.ScoreB).ToString();

            dgvRanking.DataSource = standings;

            if (dgvRanking.Columns.Count > 0)
            {
                dgvRanking.Columns["RankNum"]!.Visible = false;
                dgvRanking.Columns["DiffValue"]!.Visible = false;

                dgvRanking.Columns["RankDisplay"]!.HeaderText = "Hạng";
                dgvRanking.Columns["TeamName"]!.HeaderText = "Đội tuyển";
                dgvRanking.Columns["Tag"]!.HeaderText = "Viết tắt";
                dgvRanking.Columns["Region"]!.HeaderText = "Khu vực";
                dgvRanking.Columns["Played"]!.HeaderText = "Số trận";
                dgvRanking.Columns["Wins"]!.HeaderText = "Thắng";
                dgvRanking.Columns["Losses"]!.HeaderText = "Thua";
                dgvRanking.Columns["WinRate"]!.HeaderText = "Tỉ lệ thắng";
                dgvRanking.Columns["DiffDisplay"]!.HeaderText = "Hiệu số";
                dgvRanking.Columns["Points"]!.HeaderText = "Điểm";

                dgvRanking.Columns["RankDisplay"]!.FillWeight = 8;
                dgvRanking.Columns["TeamName"]!.FillWeight = 24;
                dgvRanking.Columns["Tag"]!.FillWeight = 10;
                dgvRanking.Columns["Region"]!.FillWeight = 10;
                dgvRanking.Columns["Played"]!.FillWeight = 9;
                dgvRanking.Columns["Wins"]!.FillWeight = 8;
                dgvRanking.Columns["Losses"]!.FillWeight = 8;
                dgvRanking.Columns["WinRate"]!.FillWeight = 11;
                dgvRanking.Columns["DiffDisplay"]!.FillWeight = 9;
                dgvRanking.Columns["Points"]!.FillWeight = 9;

                string[] centerCols = ["RankDisplay", "Tag", "Region", "Played", "Wins", "Losses", "WinRate", "DiffDisplay", "Points"];
                foreach (var col in centerCols)
                {
                    dgvRanking.Columns[col]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void dgvRanking_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRanking.Rows[e.RowIndex];
            int rank = Convert.ToInt32(row.Cells["RankNum"].Value);
            var colName = dgvRanking.Columns[e.ColumnIndex].Name;

            if (rank == 1)
                e.CellStyle!.BackColor = Color.FromArgb(254, 249, 195);
            else if (rank == 2)
                e.CellStyle!.BackColor = Color.FromArgb(241, 245, 249);
            else if (rank == 3)
                e.CellStyle!.BackColor = Color.FromArgb(255, 237, 213);

            if (colName == "RankDisplay" && rank <= 3)
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            else if (colName == "Points")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                e.CellStyle.ForeColor = Color.FromArgb(79, 70, 229);
            }
            else if (colName == "DiffDisplay")
            {
                int diff = Convert.ToInt32(row.Cells["DiffValue"].Value);
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                if (diff > 0) e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                else if (diff < 0) e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            }
        }

        private void cboFilterRegion_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isLoadingRegions) LoadRankingData();
        }

        private void btnRefreshRank_Click(object? sender, EventArgs e)
        {
            LoadRegionFilter();
            LoadRankingData();
        }
    }
}
