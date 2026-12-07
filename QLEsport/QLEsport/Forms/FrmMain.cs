using Microsoft.EntityFrameworkCore;
using QLEsport.Data;

namespace QLEsport.Forms
{
    public partial class FrmMain : Form
    {
        private Form? _activeChildForm;

        public FrmMain()
        {
            InitializeComponent();
            UiHelper.StyleDataGridView(dgvRecentMatches);
            UiHelper.StyleDataGridView(dgvTopTeams);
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

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            lblPageTitle.Text = pageTitle;
            SetActiveNavButton(navButton);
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

        private void LoadDashboardData()
        {
            using var db = new AppDbContext();

            var teams = db.Teams.AsNoTracking().ToList();
            var playerCount = db.Players.AsNoTracking().Count();
            var matches = db.Matches
                .Include(m => m.TeamA)
                .Include(m => m.TeamB)
                .AsNoTracking()
                .OrderByDescending(m => m.MatchDate)
                .ToList();

            var finishedMatches = matches.Where(m => m.Status == "Đã kết thúc").ToList();

            lblStatTeamsValue.Text = teams.Count.ToString();
            lblStatPlayersValue.Text = playerCount.ToString();
            lblStatMatchesValue.Text = matches.Count.ToString();
            lblStatFinishedValue.Text = finishedMatches.Count.ToString();

            dgvRecentMatches.DataSource = matches
                .Take(10)
                .Select(m => new
                {
                    NgayDau = m.MatchDate.ToString("dd/MM/yyyy HH:mm"),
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

                dgvRecentMatches.Columns["NgayDau"]!.FillWeight = 24;
                dgvRecentMatches.Columns["CapDau"]!.FillWeight = 30;
                dgvRecentMatches.Columns["TheThuc"]!.FillWeight = 13;
                dgvRecentMatches.Columns["TiSo"]!.FillWeight = 13;
                dgvRecentMatches.Columns["TrangThai"]!.FillWeight = 20;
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
    }
}
