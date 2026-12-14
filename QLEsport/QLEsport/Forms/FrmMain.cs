using System.Drawing.Drawing2D;
using Microsoft.EntityFrameworkCore;
using QLEsport.Data;

namespace QLEsport.Forms
{
    public partial class FrmMain : Form
    {
        private Form? _activeChildForm;
        private List<(string Role, int Count)> _roleDistribution = [];

        public FrmMain()
        {
            InitializeComponent();
            UiHelper.StyleDataGridView(dgvRecentMatches, 32);
            UiHelper.StyleDataGridView(dgvTopTeams, 32);
        }

        private void FrmMain_Load(object? sender, EventArgs e)
        {
            lblHeaderDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy");
            ShowDashboard();
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons = [btnNavDashboard, btnNavTeamPlayer, btnNavMatch, btnNavRanking];
            foreach (var btn in navButtons)
            {
                bool isActive = btn == activeButton;
                btn.BackColor = isActive ? UiHelper.SidebarActive : UiHelper.SidebarBg;
                btn.ForeColor = isActive ? Color.White : Color.FromArgb(203, 213, 225);
                btn.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void CloseActiveChildForm()
        {
            if (_activeChildForm != null)
            {
                pnlContent.Controls.Remove(_activeChildForm);
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }
        }

        private void OpenChildForm(Form childForm, Button navButton, string pageTitle)
        {
            CloseActiveChildForm();
            pnlDashboard.Visible = false;

            _activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            lblPageTitle.Text = pageTitle;
            SetActiveNavButton(navButton);

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
            UpdateStatusBar();
        }

        private void ShowDashboard()
        {
            CloseActiveChildForm();
            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();
            lblPageTitle.Text = "Tổng quan giải đấu";
            SetActiveNavButton(btnNavDashboard);
            LoadDashboardData();
        }

        private void UpdateStatusBar()
        {
            using var db = new AppDbContext();
            int teamCount = db.Teams.AsNoTracking().Count();
            int playerCount = db.Players.AsNoTracking().Count();
            int matchCount = db.Matches.AsNoTracking().Count();
            lblStatusSummary.Text = $"Đội tuyển: {teamCount}  |  Tuyển thủ: {playerCount}  |  Trận đấu: {matchCount}";
        }

        private void LoadDashboardData()
        {
            using var db = new AppDbContext();

            var teams = db.Teams.AsNoTracking().ToList();
            var players = db.Players.AsNoTracking().ToList();
            var matches = db.Matches
                .Include(m => m.TeamA)
                .Include(m => m.TeamB)
                .AsNoTracking()
                .OrderByDescending(m => m.MatchDate)
                .ToList();

            var finishedMatches = matches.Where(m => m.Status == "Đã kết thúc").ToList();
            var liveCount = matches.Count(m => m.Status == "Đang đấu");
            var upcomingCount = matches.Count(m => m.Status == "Chưa đấu");
            var regionCount = teams.Select(t => t.Region).Where(r => !string.IsNullOrWhiteSpace(r)).Distinct().Count();
            double avgPlayers = teams.Count > 0 ? (double)players.Count / teams.Count : 0;
            double progress = matches.Count > 0 ? (double)finishedMatches.Count / matches.Count * 100.0 : 0;

            lblStatTeamsValue.Text = teams.Count.ToString();
            lblStatTeamsSub.Text = $"{regionCount} khu vực tham gia";

            lblStatPlayersValue.Text = players.Count.ToString();
            lblStatPlayersSub.Text = $"Trung bình {avgPlayers:0.0} tuyển thủ/đội";

            lblStatMatchesValue.Text = matches.Count.ToString();
            lblStatMatchesSub.Text = $"{liveCount} đang đấu • {upcomingCount} sắp đấu";

            lblStatFinishedValue.Text = finishedMatches.Count.ToString();
            lblStatFinishedSub.Text = $"{progress:0.#}% tiến độ giải đấu";

            lblStatusSummary.Text = $"Đội tuyển: {teams.Count}  |  Tuyển thủ: {players.Count}  |  Trận đấu: {matches.Count}";

            dgvRecentMatches.DataSource = matches
                .Take(12)
                .Select(m => new
                {
                    NgayDau = m.MatchDate.ToString("dd/MM HH:mm"),
                    CapDau = $"{m.TeamA?.Tag ?? m.TeamA?.TeamName ?? "?"} vs {m.TeamB?.Tag ?? m.TeamB?.TeamName ?? "?"}",
                    TheThuc = m.Format,
                    TiSo = m.Status == "Chưa đấu" ? "-" : $"{m.ScoreA} - {m.ScoreB}",
                    TrangThai = m.Status
                })
                .ToList();

            if (dgvRecentMatches.Columns.Count > 0)
            {
                dgvRecentMatches.Columns["NgayDau"]!.HeaderText = "Thời gian";
                dgvRecentMatches.Columns["CapDau"]!.HeaderText = "Cặp đấu";
                dgvRecentMatches.Columns["TheThuc"]!.HeaderText = "Thể thức";
                dgvRecentMatches.Columns["TiSo"]!.HeaderText = "Tỉ số";
                dgvRecentMatches.Columns["TrangThai"]!.HeaderText = "Trạng thái";

                dgvRecentMatches.Columns["NgayDau"]!.FillWeight = 22;
                dgvRecentMatches.Columns["CapDau"]!.FillWeight = 32;
                dgvRecentMatches.Columns["TheThuc"]!.FillWeight = 13;
                dgvRecentMatches.Columns["TiSo"]!.FillWeight = 13;
                dgvRecentMatches.Columns["TrangThai"]!.FillWeight = 20;
                dgvRecentMatches.Columns["TiSo"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvRecentMatches.Columns["TheThuc"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            var rankings = teams
                .Select(t =>
                {
                    int wins = 0;
                    int losses = 0;
                    int diff = 0;

                    foreach (var m in finishedMatches)
                    {
                        if (m.TeamAId == t.TeamId)
                        {
                            diff += m.ScoreA - m.ScoreB;
                            if (m.ScoreA > m.ScoreB) wins++;
                            else if (m.ScoreA < m.ScoreB) losses++;
                        }
                        else if (m.TeamBId == t.TeamId)
                        {
                            diff += m.ScoreB - m.ScoreA;
                            if (m.ScoreB > m.ScoreA) wins++;
                            else if (m.ScoreB < m.ScoreA) losses++;
                        }
                    }

                    return new
                    {
                        TeamName = string.IsNullOrWhiteSpace(t.Tag) ? t.TeamName : $"{t.TeamName} ({t.Tag})",
                        Wins = wins,
                        Losses = losses,
                        Diff = diff,
                        Points = wins * 3
                    };
                })
                .OrderByDescending(x => x.Points)
                .ThenByDescending(x => x.Diff)
                .ThenBy(x => x.TeamName)
                .Select((x, idx) => new
                {
                    Hang = $"#{idx + 1}",
                    DoiTuyen = x.TeamName,
                    ThangThua = $"{x.Wins} - {x.Losses}",
                    Diem = x.Points
                })
                .ToList();

            dgvTopTeams.DataSource = rankings;

            if (dgvTopTeams.Columns.Count > 0)
            {
                dgvTopTeams.Columns["Hang"]!.HeaderText = "Hạng";
                dgvTopTeams.Columns["DoiTuyen"]!.HeaderText = "Đội tuyển";
                dgvTopTeams.Columns["ThangThua"]!.HeaderText = "T - B";
                dgvTopTeams.Columns["Diem"]!.HeaderText = "Điểm";

                dgvTopTeams.Columns["Hang"]!.FillWeight = 16;
                dgvTopTeams.Columns["DoiTuyen"]!.FillWeight = 48;
                dgvTopTeams.Columns["ThangThua"]!.FillWeight = 18;
                dgvTopTeams.Columns["Diem"]!.FillWeight = 18;
                dgvTopTeams.Columns["Hang"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvTopTeams.Columns["ThangThua"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvTopTeams.Columns["Diem"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Spotlight match: prioritize Live -> Nearest Upcoming -> Latest Finished
            var spotlight = matches.FirstOrDefault(m => m.Status == "Đang đấu")
                ?? matches.Where(m => m.Status == "Chưa đấu").OrderBy(m => m.MatchDate).FirstOrDefault()
                ?? matches.FirstOrDefault();

            if (spotlight != null)
            {
                string teamA = spotlight.TeamA?.TeamName ?? "Đội A";
                string teamB = spotlight.TeamB?.TeamName ?? "Đội B";

                if (spotlight.Status == "Đang đấu")
                {
                    lblSpotlightBadge.Text = "● ĐANG DIỄN RA TRỰC TIẾP";
                    lblSpotlightBadge.ForeColor = Color.FromArgb(248, 113, 113);
                    lblSpotlightMatchup.Text = $"{teamA}   {spotlight.ScoreA} - {spotlight.ScoreB}   {teamB}";
                }
                else if (spotlight.Status == "Chưa đấu")
                {
                    lblSpotlightBadge.Text = "★ TRẬN ĐẤU TIÊU ĐIỂM SẮP TỚI";
                    lblSpotlightBadge.ForeColor = Color.FromArgb(250, 204, 21);
                    lblSpotlightMatchup.Text = $"{teamA}   vs   {teamB}";
                }
                else
                {
                    lblSpotlightBadge.Text = "✓ KẾT QUẢ GẦN NHẤT";
                    lblSpotlightBadge.ForeColor = Color.FromArgb(52, 211, 153);
                    lblSpotlightMatchup.Text = $"{teamA}   {spotlight.ScoreA} - {spotlight.ScoreB}   {teamB}";
                }

                lblSpotlightMeta.Text = $"Thể thức {spotlight.Format}  •  Thời gian: {spotlight.MatchDate:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblSpotlightBadge.Text = "TRẬN ĐẤU TIÊU ĐIỂM";
                lblSpotlightMatchup.Text = "Chưa có lịch thi đấu nào";
                lblSpotlightMeta.Text = "Nhấn Cập nhật tỉ số để tạo cặp đấu mới.";
            }

            // Role distribution chart
            _roleDistribution = players
                .GroupBy(p => string.IsNullOrWhiteSpace(p.Role) ? "Khác" : p.Role)
                .Select(g => (Role: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Role)
                .Take(5)
                .ToList();

            pnlRoleChart.Invalidate();
        }

        private void dgvRecentMatches_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var colName = dgvRecentMatches.Columns[e.ColumnIndex].Name;
            if (colName == "TrangThai" && e.Value != null)
            {
                var status = e.Value.ToString();
                if (status == "Đã kết thúc")
                {
                    e.CellStyle!.ForeColor = Color.FromArgb(21, 128, 61);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                else if (status == "Đang đấu")
                {
                    e.CellStyle!.ForeColor = Color.FromArgb(217, 119, 6);
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }
            else if (colName == "TiSo")
            {
                e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
        }

        private void pnlRoleChart_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_roleDistribution.Count == 0)
            {
                using var emptyFont = new Font("Segoe UI", 9.5F);
                using var emptyBrush = new SolidBrush(UiHelper.TextSecondary);
                g.DrawString("Chưa có dữ liệu tuyển thủ.", emptyFont, emptyBrush, 4, 24);
                return;
            }

            Color[] barColors =
            [
                Color.FromArgb(79, 70, 229),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(59, 130, 246),
                Color.FromArgb(236, 72, 153)
            ];

            int maxCount = Math.Max(1, _roleDistribution.Max(x => x.Count));
            int rowCount = _roleDistribution.Count;
            int rowHeight = Math.Max(18, pnlRoleChart.Height / Math.Max(rowCount, 1));
            int labelWidth = 74;
            int valueWidth = 36;
            int barMaxWidth = Math.Max(40, pnlRoleChart.Width - labelWidth - valueWidth - 12);

            using var labelFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var valueFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var textBrush = new SolidBrush(UiHelper.TextPrimary);
            using var trackBrush = new SolidBrush(Color.FromArgb(241, 245, 249));

            for (int i = 0; i < rowCount; i++)
            {
                var (role, count) = _roleDistribution[i];
                int y = i * rowHeight + 2;
                int barHeight = Math.Min(13, Math.Max(9, rowHeight - 8));
                int barY = y + (rowHeight - barHeight) / 2 - 2;

                g.DrawString(role, labelFont, textBrush, 0, barY - 2);
                g.FillRectangle(trackBrush, labelWidth, barY, barMaxWidth, barHeight);

                int fillWidth = (int)Math.Round((double)count / maxCount * barMaxWidth);
                using var fillBrush = new SolidBrush(barColors[i % barColors.Length]);
                g.FillRectangle(fillBrush, labelWidth, barY, Math.Max(6, fillWidth), barHeight);

                g.DrawString(count.ToString(), valueFont, textBrush, labelWidth + barMaxWidth + 8, barY - 2);
            }
        }

        private void btnNavDashboard_Click(object? sender, EventArgs e) =>
            ShowDashboard();

        private void btnNavTeamPlayer_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FrmTeamPlayer(), btnNavTeamPlayer, "Quản lý Đội tuyển & Tuyển thủ");

        private void btnNavMatch_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FrmMatch(), btnNavMatch, "Quản lý Lịch thi đấu & Kết quả");

        private void btnNavRanking_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FrmRanking(), btnNavRanking, "Bảng xếp hạng & Thống kê");

        private void btnQuickRefresh_Click(object? sender, EventArgs e)
        {
            if (_activeChildForm == null)
            {
                LoadDashboardData();
            }
            else if (_activeChildForm is FrmTeamPlayer)
            {
                OpenChildForm(new FrmTeamPlayer(), btnNavTeamPlayer, "Quản lý Đội tuyển & Tuyển thủ");
            }
            else if (_activeChildForm is FrmMatch)
            {
                OpenChildForm(new FrmMatch(), btnNavMatch, "Quản lý Lịch thi đấu & Kết quả");
            }
            else if (_activeChildForm is FrmRanking)
            {
                OpenChildForm(new FrmRanking(), btnNavRanking, "Bảng xếp hạng & Thống kê");
            }
        }

        private void btnSeedSample_Click(object? sender, EventArgs e)
        {
            if (!UiHelper.Confirm("Thao tác này sẽ khôi phục dữ liệu mẫu mặc định (6 đội tuyển, 14 tuyển thủ, 8 trận đấu).\nBạn có muốn tiếp tục không?"))
                return;

            DatabaseInitializer.ResetToSampleData();
            btnQuickRefresh_Click(sender, e);
            UiHelper.ShowInfo("Đã nạp lại dữ liệu mẫu thành công!");
        }

        private void btnAbout_Click(object? sender, EventArgs e)
        {
            UiHelper.ShowInfo(
                "Esport Gaming — Hệ thống Quản lý Giải đấu Esport\n\n" +
                "• Sinh viên thực hiện: Cao Nguyễn Gia Huy\n" +
                "• MSSV: 6551071035\n" +
                "• Công nghệ: C# Windows Forms (.NET 10) + SQLite EF Core\n" +
                $"• File CSDL: {AppDbContext.DbPath}",
                "Thông tin ứng dụng");
        }
    }
}
