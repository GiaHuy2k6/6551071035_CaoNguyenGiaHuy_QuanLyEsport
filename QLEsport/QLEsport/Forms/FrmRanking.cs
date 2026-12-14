using System.Drawing.Drawing2D;
using Microsoft.EntityFrameworkCore;
using QLEsport.Data;

namespace QLEsport.Forms
{
    public partial class FrmRanking : Form
    {
        private bool _isLoadingRegions;
        private List<(string Tag, int Points, int Rank)> _chartData = [];

        public FrmRanking()
        {
            InitializeComponent();
            ApplyEsportTheme();
        }

        private void ApplyEsportTheme()
        {
            EsportTheme.EnableDoubleBufferingRecursive(this);
            EsportTheme.StyleDataGridView(dgvRanking, 34);
            EsportTheme.StyleDataGridView(dgvTeamHistory, 32);

            EsportTheme.StyleCardPanel(pnlRankTable);
            EsportTheme.StyleCardPanel(pnlPointsChartCard);
            EsportTheme.StyleCardPanel(pnlTeamHistoryCard);

            EsportTheme.StyleOutlineButton(btnExportRank);
            EsportTheme.StylePrimaryButton(btnRefreshRank);
            EsportTheme.StyleInputControls(this);

            var logo = EsportTheme.EsportLogo;
            if (logo != null)
            {
                kpiLeader.WatermarkImage = logo;
                kpiCompleted.WatermarkImage = logo;
                kpiTotalGames.WatermarkImage = logo;
                kpiBestDiff.WatermarkImage = logo;
            }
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
            var keyword = txtSearchRank.Text.Trim().ToLower();

            var teamsQuery = db.Teams.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(regionFilter))
            {
                teamsQuery = teamsQuery.Where(t => t.Region == regionFilter);
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                teamsQuery = teamsQuery.Where(t =>
                    t.TeamName.ToLower().Contains(keyword) ||
                    t.Tag.ToLower().Contains(keyword));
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
                        t.TeamId,
                        t.TeamName,
                        t.Tag,
                        t.Region,
                        Played = played,
                        Wins = wins,
                        Losses = losses,
                        WinRateNum = winRate,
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
                    x.TeamId,
                    RankNum = idx + 1,
                    RankDisplay = $"#{idx + 1}",
                    x.TeamName,
                    x.Tag,
                    x.Region,
                    x.Played,
                    x.Wins,
                    x.Losses,
                    x.WinRateNum,
                    x.WinRate,
                    x.DiffDisplay,
                    x.DiffValue,
                    x.Points
                })
                .ToList();

            // Update 4 EsportKpiCard HUD cards
            var leader = standings.FirstOrDefault();
            if (leader != null)
            {
                kpiLeader.Value = leader.TeamName;
                kpiLeader.Subtitle = $"{leader.Points} ĐIỂM  •  HIỆU SỐ {leader.DiffDisplay}";
            }
            else
            {
                kpiLeader.Value = "Chưa có";
                kpiLeader.Subtitle = "0 ĐIỂM • HIỆU SỐ 0";
            }

            double completedPct = allMatches.Count > 0 ? (double)finishedMatches.Count / allMatches.Count * 100.0 : 0;
            kpiCompleted.Value = $"{finishedMatches.Count} / {allMatches.Count}";
            kpiCompleted.Subtitle = $"{completedPct:0.#}% TIẾN ĐỘ GIẢI ĐẤU";
            kpiCompleted.ProgressValue = (float)completedPct;

            int totalGames = finishedMatches.Sum(m => m.ScoreA + m.ScoreB);
            double avgGames = finishedMatches.Count > 0 ? (double)totalGames / finishedMatches.Count : 0;
            kpiTotalGames.Value = totalGames.ToString();
            kpiTotalGames.Subtitle = $"TB {avgGames:0.0} VÁN / TRẬN";

            var bestDiff = standings
                .OrderByDescending(x => x.DiffValue)
                .ThenByDescending(x => x.WinRateNum)
                .FirstOrDefault();

            if (bestDiff != null)
            {
                var shortName = string.IsNullOrWhiteSpace(bestDiff.Tag) ? bestDiff.TeamName : bestDiff.Tag;
                kpiBestDiff.Value = $"{shortName} ({bestDiff.DiffDisplay})";
                kpiBestDiff.Subtitle = $"TỈ LỆ THẮNG: {bestDiff.WinRate}";
            }
            else
            {
                kpiBestDiff.Value = "Chưa có";
                kpiBestDiff.Subtitle = "TỈ LỆ THẮNG: 0%";
            }

            dgvRanking.DataSource = standings;

            if (dgvRanking.Columns.Count > 0)
            {
                dgvRanking.Columns["TeamId"]!.Visible = false;
                dgvRanking.Columns["RankNum"]!.Visible = false;
                dgvRanking.Columns["DiffValue"]!.Visible = false;
                dgvRanking.Columns["WinRateNum"]!.Visible = false;

                dgvRanking.Columns["RankDisplay"]!.HeaderText = "HẠNG";
                dgvRanking.Columns["TeamName"]!.HeaderText = "ĐỘI TUYỂN";
                dgvRanking.Columns["Tag"]!.HeaderText = "VIẾT TẮT";
                dgvRanking.Columns["Region"]!.HeaderText = "KHU VỰC";
                dgvRanking.Columns["Played"]!.HeaderText = "SỐ TRẬN";
                dgvRanking.Columns["Wins"]!.HeaderText = "THẮNG";
                dgvRanking.Columns["Losses"]!.HeaderText = "THUA";
                dgvRanking.Columns["WinRate"]!.HeaderText = "TỈ LỆ THẮNG";
                dgvRanking.Columns["DiffDisplay"]!.HeaderText = "HIỆU SỐ";
                dgvRanking.Columns["Points"]!.HeaderText = "ĐIỂM";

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

            // Prepare GDI+ Red Bar Chart data
            _chartData = standings
                .Take(8)
                .Select(x => (
                    Tag: string.IsNullOrWhiteSpace(x.Tag) ? x.TeamName : x.Tag,
                    x.Points,
                    Rank: x.RankNum
                ))
                .ToList();
            pnlPointsChart.Invalidate();

            // Load history for leading team by default
            if (leader != null)
            {
                LoadTeamMatchHistory(leader.TeamId, leader.TeamName);
            }
            else
            {
                dgvTeamHistory.DataSource = null;
                lblTeamHistoryTitle.Text = "LỊCH SỬ THI ĐẤU";
            }
        }

        private void LoadTeamMatchHistory(int teamId, string teamName)
        {
            using var db = new AppDbContext();
            var matches = db.Matches
                .Include(m => m.TeamA)
                .Include(m => m.TeamB)
                .AsNoTracking()
                .Where(m => m.TeamAId == teamId || m.TeamBId == teamId)
                .OrderByDescending(m => m.MatchDate)
                .ToList();

            lblTeamHistoryTitle.Text = $"LỊCH SỬ THI ĐẤU — {teamName.ToUpperInvariant()} ({matches.Count} TRẬN)";

            dgvTeamHistory.DataSource = matches
                .Select(m =>
                {
                    bool isTeamA = m.TeamAId == teamId;
                    var opponent = isTeamA ? m.TeamB : m.TeamA;
                    int myScore = isTeamA ? m.ScoreA : m.ScoreB;
                    int oppScore = isTeamA ? m.ScoreB : m.ScoreA;

                    string result = m.Status switch
                    {
                        "Đã kết thúc" => myScore > oppScore ? "Thắng" : "Thua",
                        "Đang đấu" => "Đang đấu",
                        _ => "Chưa đấu"
                    };

                    return new
                    {
                        Ngay = m.MatchDate.ToString("dd/MM HH:mm"),
                        DoiThu = opponent != null ? opponent.TeamName : "?",
                        TheThuc = m.Format,
                        TiSo = m.Status == "Chưa đấu" ? "-" : $"{myScore} - {oppScore}",
                        KetQua = result
                    };
                })
                .ToList();

            if (dgvTeamHistory.Columns.Count > 0)
            {
                dgvTeamHistory.Columns["Ngay"]!.HeaderText = "THỜI GIAN";
                dgvTeamHistory.Columns["DoiThu"]!.HeaderText = "ĐỐI THỦ";
                dgvTeamHistory.Columns["TheThuc"]!.HeaderText = "THỂ THỨC";
                dgvTeamHistory.Columns["TiSo"]!.HeaderText = "TỈ SỐ";
                dgvTeamHistory.Columns["KetQua"]!.HeaderText = "KẾT QUẢ";

                dgvTeamHistory.Columns["Ngay"]!.FillWeight = 23;
                dgvTeamHistory.Columns["DoiThu"]!.FillWeight = 33;
                dgvTeamHistory.Columns["TheThuc"]!.FillWeight = 14;
                dgvTeamHistory.Columns["TiSo"]!.FillWeight = 14;
                dgvTeamHistory.Columns["KetQua"]!.FillWeight = 16;

                dgvTeamHistory.Columns["TheThuc"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvTeamHistory.Columns["TiSo"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvTeamHistory.Columns["KetQua"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void dgvRanking_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRanking.Rows[e.RowIndex];
            int teamId = Convert.ToInt32(row.Cells["TeamId"].Value);
            string teamName = row.Cells["TeamName"].Value?.ToString() ?? string.Empty;
            LoadTeamMatchHistory(teamId, teamName);
        }

        private void dgvRanking_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRanking.Rows[e.RowIndex];
            int rank = Convert.ToInt32(row.Cells["RankNum"].Value);
            var colName = dgvRanking.Columns[e.ColumnIndex].Name;

            if (rank == 1)
                e.CellStyle!.BackColor = Color.FromArgb(38, 18, 22);
            else if (rank == 2)
                e.CellStyle!.BackColor = Color.FromArgb(28, 22, 26);

            if (colName == "RankDisplay" && rank <= 3)
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = rank == 1 ? EsportTheme.PrimaryRedHover : EsportTheme.TextBright;
            }
            else if (colName == "Points")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                e.CellStyle.ForeColor = EsportTheme.PrimaryRedHover;
            }
            else if (colName == "DiffDisplay")
            {
                int diff = Convert.ToInt32(row.Cells["DiffValue"].Value);
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                if (diff > 0) e.CellStyle.ForeColor = EsportTheme.StatusFinished;
                else if (diff < 0) e.CellStyle.ForeColor = EsportTheme.StatusLive;
                else e.CellStyle.ForeColor = EsportTheme.TextMuted;
            }
        }

        private void dgvTeamHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var colName = dgvTeamHistory.Columns[e.ColumnIndex].Name;

            if (colName == "KetQua" && e.Value != null)
            {
                var res = e.Value.ToString();
                e.CellStyle!.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (res == "Thắng") e.CellStyle.ForeColor = EsportTheme.StatusFinished;
                else if (res == "Thua" || res == "Đang đấu") e.CellStyle.ForeColor = EsportTheme.StatusLive;
                else e.CellStyle.ForeColor = EsportTheme.StatusUpcoming;
            }
            else if (colName == "TiSo")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.ForeColor = EsportTheme.TextBright;
            }
        }

        private void pnlPointsChart_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlPointsChart.ClientSize.Width;
            int h = pnlPointsChart.ClientSize.Height;

            if (_chartData.Count == 0 || w < 60 || h < 60)
            {
                using var emptyFont = new Font("Segoe UI", 9.5F);
                using var emptyBrush = new SolidBrush(EsportTheme.TextMuted);
                g.DrawString("Chưa có dữ liệu bảng xếp hạng.", emptyFont, emptyBrush, 8, 24);
                return;
            }

            int padLeft = 36;
            int padRight = 14;
            int padTop = 24;
            int padBottom = 30;
            int chartW = Math.Max(40, w - padLeft - padRight);
            int chartH = Math.Max(40, h - padTop - padBottom);
            int maxPoints = Math.Max(3, _chartData.Max(x => x.Points));
            if (maxPoints % 3 != 0) maxPoints = ((maxPoints / 3) + 1) * 3;

            using var gridPen = new Pen(EsportTheme.GridLine, 1);
            using var axisPen = new Pen(EsportTheme.Border, 1);
            using var axisFont = new Font("Segoe UI", 8F);
            using var labelFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var axisBrush = new SolidBrush(EsportTheme.TextMuted);
            using var textBrush = new SolidBrush(EsportTheme.TextPrimary);

            int steps = 3;
            for (int i = 0; i <= steps; i++)
            {
                int val = maxPoints * i / steps;
                int y = padTop + chartH - (int)Math.Round((double)chartH * i / steps);
                g.DrawLine(i == 0 ? axisPen : gridPen, padLeft, y, padLeft + chartW, y);
                var valStr = val.ToString();
                var sz = g.MeasureString(valStr, axisFont);
                g.DrawString(valStr, axisFont, axisBrush, padLeft - sz.Width - 6, y - sz.Height / 2);
            }

            int count = _chartData.Count;
            float slotW = (float)chartW / count;
            int barW = Math.Clamp((int)(slotW * 0.52f), 18, 52);

            for (int i = 0; i < count; i++)
            {
                var (tag, points, rank) = _chartData[i];
                int barH = points > 0 ? Math.Max(6, (int)Math.Round((double)points / maxPoints * chartH)) : 3;
                int x = padLeft + (int)Math.Round(i * slotW + (slotW - barW) / 2f);
                int y = padTop + chartH - barH;

                Color barColor = points > 0
                    ? EsportTheme.RedChartRamp[Math.Min(rank - 1, EsportTheme.RedChartRamp.Length - 1)]
                    : EsportTheme.Border;

                using var barBrush = new SolidBrush(barColor);
                g.FillRectangle(barBrush, x, y, barW, barH);

                var ptStr = $"{points}đ";
                var ptSz = g.MeasureString(ptStr, labelFont);
                g.DrawString(ptStr, labelFont, textBrush, x + (barW - ptSz.Width) / 2f, y - ptSz.Height - 2);

                var tagDisplay = tag.Length > 8 ? tag[..8] : tag;
                var tagSz = g.MeasureString(tagDisplay, labelFont);
                g.DrawString(tagDisplay, labelFont, axisBrush, x + (barW - tagSz.Width) / 2f, padTop + chartH + 6);
            }
        }

        private void pnlPointsChart_Resize(object? sender, EventArgs e) =>
            pnlPointsChart.Invalidate();

        private void txtSearchRank_TextChanged(object? sender, EventArgs e) =>
            LoadRankingData();

        private void cboFilterRegion_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isLoadingRegions) LoadRankingData();
        }

        private void btnRefreshRank_Click(object? sender, EventArgs e)
        {
            LoadRegionFilter();
            LoadRankingData();
        }

        private void btnExportRank_Click(object? sender, EventArgs e) =>
            UiHelper.ExportDataGridViewToCsv(dgvRanking, "BangXepHang");
    }
}
