using Microsoft.EntityFrameworkCore;
using QLEsport.Data;
using QLEsport.Models;

namespace QLEsport.Forms
{
    public partial class FrmMatch : Form
    {
        private int? _selectedMatchId;
        private bool _isInitializing;

        public FrmMatch()
        {
            InitializeComponent();
            ApplyEsportTheme();
        }

        private void ApplyEsportTheme()
        {
            EsportTheme.EnableDoubleBufferingRecursive(this);
            EsportTheme.StyleDataGridView(dgvMatches, 36);
            EsportTheme.StyleCardPanel(pnlMatchList);
            EsportTheme.StyleCardPanel(pnlMatchForm);
            EsportTheme.StyleCardPanel(pnlMatchPreview, isHero: true);
            EsportTheme.StyleCardPanel(pnlScoreBox);

            EsportTheme.StylePrimaryButton(btnAddMatch);
            EsportTheme.StyleSuccessButton(btnUpdateMatch);
            EsportTheme.StyleOutlineButton(btnDeleteMatch);
            EsportTheme.StyleSecondaryButton(btnClearMatch);
            EsportTheme.StyleOutlineButton(btnSwapTeams);
            EsportTheme.StyleOutlineButton(btnPlusA);
            EsportTheme.StyleOutlineButton(btnPlusB);
            EsportTheme.StylePrimaryButton(btnFinishQuick);
            EsportTheme.StyleOutlineButton(btnExportMatches);
            EsportTheme.StyleSecondaryButton(btnResetMatchFilter);

            EsportTheme.StyleInputControls(this);
        }

        private void FrmMatch_Load(object? sender, EventArgs e)
        {
            _isInitializing = true;
            try
            {
                cboFilterStatus.SelectedIndex = 0;
                cboFilterFormat.SelectedIndex = 0;
                cboFormat.SelectedIndex = 1; // BO3
                cboStatus.SelectedIndex = 0; // Chưa đấu
                LoadTeamCombos();
            }
            finally
            {
                _isInitializing = false;
            }

            UpdatePreviewBanner();
            LoadMatches();
        }

        private void LoadTeamCombos()
        {
            using var db = new AppDbContext();
            var teams = db.Teams.AsNoTracking().OrderBy(t => t.TeamName).ToList();

            cboTeamA.DataSource = new List<Team>(teams);
            cboTeamA.DisplayMember = nameof(Team.TeamName);
            cboTeamA.ValueMember = nameof(Team.TeamId);

            cboTeamB.DataSource = new List<Team>(teams);
            cboTeamB.DisplayMember = nameof(Team.TeamName);
            cboTeamB.ValueMember = nameof(Team.TeamId);

            if (teams.Count >= 2)
            {
                cboTeamA.SelectedIndex = 0;
                cboTeamB.SelectedIndex = 1;
            }
        }

        private void UpdatePreviewBanner()
        {
            var tagA = cboTeamA.SelectedItem is Team ta
                ? (string.IsNullOrWhiteSpace(ta.Tag) ? ta.TeamName : ta.Tag)
                : "ĐỘI A";
            var tagB = cboTeamB.SelectedItem is Team tb
                ? (string.IsNullOrWhiteSpace(tb.Tag) ? tb.TeamName : tb.Tag)
                : "ĐỘI B";
            var format = cboFormat.SelectedItem?.ToString() ?? "BO3";
            var status = cboStatus.SelectedItem?.ToString() ?? "Chưa đấu";

            lblPreviewBadge.Text = $"BẢNG TỈ SỐ TRỰC QUAN  •  {format}";
            lblPreviewScore.Text = status == "Chưa đấu"
                ? $"{tagA}   vs   {tagB}"
                : $"{tagA}   {(int)numScoreA.Value} : {(int)numScoreB.Value}   {tagB}";
            lblPreviewInfo.Text = $"{status}  •  {dtpMatchDate.Value:dd/MM/yyyy HH:mm}";

            lblPreviewBadge.ForeColor = status switch
            {
                "Đang đấu" => EsportTheme.StatusLive,
                "Đã kết thúc" => EsportTheme.StatusFinished,
                _ => EsportTheme.TextMuted
            };
        }

        private void MatchInput_Changed(object? sender, EventArgs e)
        {
            if (!_isInitializing) UpdatePreviewBanner();
        }

        private void LoadMatches()
        {
            using var db = new AppDbContext();
            var keyword = txtSearchMatch.Text.Trim().ToLower();
            var statusFilter = cboFilterStatus.SelectedIndex > 0 ? cboFilterStatus.SelectedItem?.ToString() : null;
            var formatFilter = cboFilterFormat.SelectedIndex > 0 ? cboFilterFormat.SelectedItem?.ToString() : null;

            var query = db.Matches
                .Include(m => m.TeamA)
                .Include(m => m.TeamB)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(m => m.Status == statusFilter);
            }

            if (!string.IsNullOrEmpty(formatFilter))
            {
                query = query.Where(m => m.Format == formatFilter);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(m =>
                    (m.TeamA != null && (m.TeamA.TeamName.ToLower().Contains(keyword) || m.TeamA.Tag.ToLower().Contains(keyword))) ||
                    (m.TeamB != null && (m.TeamB.TeamName.ToLower().Contains(keyword) || m.TeamB.Tag.ToLower().Contains(keyword))) ||
                    m.Format.ToLower().Contains(keyword));
            }

            var list = query
                .OrderByDescending(m => m.MatchDate)
                .Select(m => new
                {
                    m.MatchId,
                    m.TeamAId,
                    m.TeamBId,
                    RawDate = m.MatchDate,
                    MatchDateDisplay = m.MatchDate.ToString("dd/MM/yyyy HH:mm"),
                    TeamAName = m.TeamA != null ? m.TeamA.TeamName : "?",
                    ScoreDisplay = m.Status == "Chưa đấu" ? "vs" : $"{m.ScoreA} - {m.ScoreB}",
                    TeamBName = m.TeamB != null ? m.TeamB.TeamName : "?",
                    m.ScoreA,
                    m.ScoreB,
                    m.Format,
                    m.Status
                })
                .ToList();

            dgvMatches.DataSource = list;

            int finishedCount = list.Count(m => m.Status == "Đã kết thúc");
            int liveCount = list.Count(m => m.Status == "Đang đấu");
            int upcomingCount = list.Count(m => m.Status == "Chưa đấu");
            lblMatchSummary.Text = $"Hiển thị {list.Count} trận  •  Đã kết thúc: {finishedCount}  •  Đang đấu: {liveCount}  •  Chưa đấu: {upcomingCount}";

            if (dgvMatches.Columns.Count > 0)
            {
                dgvMatches.Columns["MatchId"]!.HeaderText = "Mã";
                dgvMatches.Columns["TeamAId"]!.Visible = false;
                dgvMatches.Columns["TeamBId"]!.Visible = false;
                dgvMatches.Columns["RawDate"]!.Visible = false;
                dgvMatches.Columns["ScoreA"]!.Visible = false;
                dgvMatches.Columns["ScoreB"]!.Visible = false;

                dgvMatches.Columns["MatchDateDisplay"]!.HeaderText = "Thời gian";
                dgvMatches.Columns["TeamAName"]!.HeaderText = "Đội A";
                dgvMatches.Columns["ScoreDisplay"]!.HeaderText = "Tỉ số";
                dgvMatches.Columns["TeamBName"]!.HeaderText = "Đội B";
                dgvMatches.Columns["Format"]!.HeaderText = "Thể thức";
                dgvMatches.Columns["Status"]!.HeaderText = "Trạng thái";

                dgvMatches.Columns["MatchId"]!.FillWeight = 8;
                dgvMatches.Columns["MatchDateDisplay"]!.FillWeight = 21;
                dgvMatches.Columns["TeamAName"]!.FillWeight = 21;
                dgvMatches.Columns["ScoreDisplay"]!.FillWeight = 11;
                dgvMatches.Columns["TeamBName"]!.FillWeight = 21;
                dgvMatches.Columns["Format"]!.FillWeight = 10;
                dgvMatches.Columns["Status"]!.FillWeight = 18;

                dgvMatches.Columns["ScoreDisplay"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMatches.Columns["Format"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void dgvMatches_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var colName = dgvMatches.Columns[e.ColumnIndex].Name;
            if (colName == "Status" && e.Value != null)
            {
                var status = e.Value.ToString();
                if (status == "Đang đấu")
                {
                    e.Value = "ĐANG ĐẤU";
                    e.CellStyle!.ForeColor = EsportTheme.StatusLive;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (status == "Đã kết thúc")
                {
                    e.CellStyle!.ForeColor = EsportTheme.StatusFinished;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle!.ForeColor = EsportTheme.StatusUpcoming;
                }
            }
            else if (colName == "ScoreDisplay")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = EsportTheme.TextBright;
            }
        }

        private void ClearMatchForm()
        {
            _selectedMatchId = null;
            if (cboTeamA.Items.Count >= 2)
            {
                cboTeamA.SelectedIndex = 0;
                cboTeamB.SelectedIndex = 1;
            }
            dtpMatchDate.Value = DateTime.Now;
            cboFormat.SelectedIndex = 1; // BO3
            cboStatus.SelectedIndex = 0; // Chưa đấu
            numScoreA.Value = 0;
            numScoreB.Value = 0;
            dgvMatches.ClearSelection();
            UpdatePreviewBanner();
        }

        private bool ValidateMatchInput(out int teamAId, out int teamBId)
        {
            teamAId = 0;
            teamBId = 0;

            if (cboTeamA.SelectedItem is not Team teamA || cboTeamB.SelectedItem is not Team teamB)
            {
                UiHelper.ShowWarning("Cần có ít nhất 2 đội tuyển để lập lịch thi đấu.");
                return false;
            }

            if (teamA.TeamId == teamB.TeamId)
            {
                UiHelper.ShowWarning("Đội A và Đội B không được trùng nhau.");
                return false;
            }

            var status = cboStatus.SelectedItem?.ToString() ?? "Chưa đấu";
            if (status == "Đã kết thúc" && numScoreA.Value == numScoreB.Value)
            {
                UiHelper.ShowWarning("Trận đấu đã kết thúc cần có tỉ số phân thắng bại (Đội A khác Đội B).");
                return false;
            }

            teamAId = teamA.TeamId;
            teamBId = teamB.TeamId;
            return true;
        }

        private void dgvMatches_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMatches.Rows[e.RowIndex];
            _selectedMatchId = Convert.ToInt32(row.Cells["MatchId"].Value);

            _isInitializing = true;
            try
            {
                int teamAId = Convert.ToInt32(row.Cells["TeamAId"].Value);
                int teamBId = Convert.ToInt32(row.Cells["TeamBId"].Value);
                cboTeamA.SelectedValue = teamAId;
                cboTeamB.SelectedValue = teamBId;

                if (row.Cells["RawDate"].Value is DateTime dt)
                {
                    dtpMatchDate.Value = dt;
                }

                cboFormat.SelectedItem = row.Cells["Format"].Value?.ToString() ?? "BO3";
                cboStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "Chưa đấu";
                numScoreA.Value = Convert.ToInt32(row.Cells["ScoreA"].Value);
                numScoreB.Value = Convert.ToInt32(row.Cells["ScoreB"].Value);
            }
            finally
            {
                _isInitializing = false;
            }

            UpdatePreviewBanner();
        }

        private void btnSwapTeams_Click(object? sender, EventArgs e)
        {
            if (cboTeamA.SelectedValue == null || cboTeamB.SelectedValue == null) return;

            _isInitializing = true;
            try
            {
                var tempTeam = cboTeamA.SelectedValue;
                cboTeamA.SelectedValue = cboTeamB.SelectedValue;
                cboTeamB.SelectedValue = tempTeam;

                var tempScore = numScoreA.Value;
                numScoreA.Value = numScoreB.Value;
                numScoreB.Value = tempScore;
            }
            finally
            {
                _isInitializing = false;
            }

            UpdatePreviewBanner();
        }

        private void btnPlusA_Click(object? sender, EventArgs e)
        {
            if (numScoreA.Value < numScoreA.Maximum) numScoreA.Value++;
            if (cboStatus.SelectedItem?.ToString() == "Chưa đấu")
                cboStatus.SelectedItem = "Đang đấu";
            UpdatePreviewBanner();
        }

        private void btnPlusB_Click(object? sender, EventArgs e)
        {
            if (numScoreB.Value < numScoreB.Maximum) numScoreB.Value++;
            if (cboStatus.SelectedItem?.ToString() == "Chưa đấu")
                cboStatus.SelectedItem = "Đang đấu";
            UpdatePreviewBanner();
        }

        private void btnFinishQuick_Click(object? sender, EventArgs e)
        {
            cboStatus.SelectedItem = "Đã kết thúc";
            UpdatePreviewBanner();

            if (_selectedMatchId != null)
            {
                btnUpdateMatch_Click(sender, e);
            }
        }

        private void btnAddMatch_Click(object? sender, EventArgs e)
        {
            if (!ValidateMatchInput(out int teamAId, out int teamBId)) return;

            using var db = new AppDbContext();
            db.Matches.Add(new Match
            {
                TeamAId = teamAId,
                TeamBId = teamBId,
                MatchDate = dtpMatchDate.Value,
                Format = cboFormat.SelectedItem?.ToString() ?? "BO3",
                Status = cboStatus.SelectedItem?.ToString() ?? "Chưa đấu",
                ScoreA = (int)numScoreA.Value,
                ScoreB = (int)numScoreB.Value
            });
            db.SaveChanges();

            LoadMatches();
            ClearMatchForm();
            UiHelper.ShowInfo("Đã thêm lịch thi đấu mới.");
        }

        private void btnUpdateMatch_Click(object? sender, EventArgs e)
        {
            if (_selectedMatchId == null)
            {
                UiHelper.ShowWarning("Vui lòng chọn trận đấu cần cập nhật từ danh sách.");
                return;
            }

            if (!ValidateMatchInput(out int teamAId, out int teamBId)) return;

            using var db = new AppDbContext();
            var match = db.Matches.Find(_selectedMatchId.Value);
            if (match == null) return;

            match.TeamAId = teamAId;
            match.TeamBId = teamBId;
            match.MatchDate = dtpMatchDate.Value;
            match.Format = cboFormat.SelectedItem?.ToString() ?? "BO3";
            match.Status = cboStatus.SelectedItem?.ToString() ?? "Chưa đấu";
            match.ScoreA = (int)numScoreA.Value;
            match.ScoreB = (int)numScoreB.Value;
            db.SaveChanges();

            LoadMatches();
            ClearMatchForm();
            UiHelper.ShowInfo("Đã cập nhật kết quả / lịch thi đấu.");
        }

        private void btnDeleteMatch_Click(object? sender, EventArgs e)
        {
            if (_selectedMatchId == null)
            {
                UiHelper.ShowWarning("Vui lòng chọn trận đấu cần xóa.");
                return;
            }

            if (!UiHelper.Confirm("Bạn có chắc muốn xóa trận đấu này không?"))
                return;

            using var db = new AppDbContext();
            var match = db.Matches.Find(_selectedMatchId.Value);
            if (match == null) return;

            db.Matches.Remove(match);
            db.SaveChanges();

            LoadMatches();
            ClearMatchForm();
            UiHelper.ShowInfo("Đã xóa trận đấu.");
        }

        private void btnClearMatch_Click(object? sender, EventArgs e) => ClearMatchForm();

        private void txtSearchMatch_TextChanged(object? sender, EventArgs e)
        {
            if (!_isInitializing) LoadMatches();
        }

        private void cboFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isInitializing) LoadMatches();
        }

        private void cboFilterFormat_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isInitializing) LoadMatches();
        }

        private void btnResetMatchFilter_Click(object? sender, EventArgs e)
        {
            txtSearchMatch.Clear();
            cboFilterStatus.SelectedIndex = 0;
            cboFilterFormat.SelectedIndex = 0;
            LoadMatches();
        }

        private void btnExportMatches_Click(object? sender, EventArgs e) =>
            UiHelper.ExportDataGridViewToCsv(dgvMatches, "LichThiDau");
    }
}
