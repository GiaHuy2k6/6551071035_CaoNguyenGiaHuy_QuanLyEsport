using Microsoft.EntityFrameworkCore;
using QLEsport.Data;
using QLEsport.Models;

namespace QLEsport.Forms
{
    public partial class FrmTeamPlayer : Form
    {
        private int? _selectedTeamId;
        private int? _selectedPlayerId;
        private bool _isLoadingCombo;

        private sealed class TeamDropdownItem
        {
            public int? TeamId { get; set; }
            public string DisplayName { get; set; } = string.Empty;
            public override string ToString() => DisplayName;
        }

        public FrmTeamPlayer()
        {
            InitializeComponent();
            UiHelper.StyleDataGridView(dgvTeams);
            UiHelper.StyleDataGridView(dgvPlayers);
        }

        private void FrmTeamPlayer_Load(object? sender, EventArgs e)
        {
            LoadTeams();
            LoadTeamDropdowns();
            LoadPlayers();
        }

        // ==================== TEAMS ====================

        private void LoadTeams()
        {
            using var db = new AppDbContext();
            var keyword = txtSearchTeam.Text.Trim().ToLower();

            var query = db.Teams
                .Include(t => t.Players)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(t =>
                    t.TeamName.ToLower().Contains(keyword) ||
                    t.Tag.ToLower().Contains(keyword) ||
                    t.Region.ToLower().Contains(keyword) ||
                    t.Coach.ToLower().Contains(keyword));
            }

            var list = query
                .OrderBy(t => t.TeamName)
                .Select(t => new
                {
                    t.TeamId,
                    t.TeamName,
                    t.Tag,
                    t.Region,
                    t.Coach,
                    PlayerCount = t.Players.Count
                })
                .ToList();

            dgvTeams.DataSource = list;

            if (dgvTeams.Columns.Count > 0)
            {
                dgvTeams.Columns["TeamId"]!.HeaderText = "Mã";
                dgvTeams.Columns["TeamName"]!.HeaderText = "Tên đội tuyển";
                dgvTeams.Columns["Tag"]!.HeaderText = "Viết tắt";
                dgvTeams.Columns["Region"]!.HeaderText = "Khu vực";
                dgvTeams.Columns["Coach"]!.HeaderText = "Huấn luyện viên";
                dgvTeams.Columns["PlayerCount"]!.HeaderText = "Tuyển thủ";

                dgvTeams.Columns["TeamId"]!.FillWeight = 10;
                dgvTeams.Columns["TeamName"]!.FillWeight = 32;
                dgvTeams.Columns["Tag"]!.FillWeight = 14;
                dgvTeams.Columns["Region"]!.FillWeight = 14;
                dgvTeams.Columns["Coach"]!.FillWeight = 18;
                dgvTeams.Columns["PlayerCount"]!.FillWeight = 12;
            }
        }

        private void ClearTeamForm()
        {
            _selectedTeamId = null;
            txtTeamName.Clear();
            txtTeamTag.Clear();
            cboTeamRegion.Text = string.Empty;
            txtTeamCoach.Clear();
            dgvTeams.ClearSelection();
            txtTeamName.Focus();
        }

        private void dgvTeams_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvTeams.Rows[e.RowIndex];
            _selectedTeamId = Convert.ToInt32(row.Cells["TeamId"].Value);
            txtTeamName.Text = row.Cells["TeamName"].Value?.ToString() ?? string.Empty;
            txtTeamTag.Text = row.Cells["Tag"].Value?.ToString() ?? string.Empty;
            cboTeamRegion.Text = row.Cells["Region"].Value?.ToString() ?? string.Empty;
            txtTeamCoach.Text = row.Cells["Coach"].Value?.ToString() ?? string.Empty;
        }

        private void btnAddTeam_Click(object? sender, EventArgs e)
        {
            var name = txtTeamName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                UiHelper.ShowWarning("Vui lòng nhập tên đội tuyển.");
                txtTeamName.Focus();
                return;
            }

            using var db = new AppDbContext();
            if (db.Teams.Any(t => t.TeamName.ToLower() == name.ToLower()))
            {
                UiHelper.ShowWarning("Tên đội tuyển đã tồn tại.");
                return;
            }

            db.Teams.Add(new Team
            {
                TeamName = name,
                Tag = txtTeamTag.Text.Trim().ToUpper(),
                Region = cboTeamRegion.Text.Trim(),
                Coach = txtTeamCoach.Text.Trim()
            });
            db.SaveChanges();

            LoadTeams();
            LoadTeamDropdowns();
            ClearTeamForm();
            UiHelper.ShowInfo("Đã thêm đội tuyển mới thành công.");
        }

        private void btnUpdateTeam_Click(object? sender, EventArgs e)
        {
            if (_selectedTeamId == null)
            {
                UiHelper.ShowWarning("Vui lòng chọn đội tuyển cần cập nhật từ danh sách.");
                return;
            }

            var name = txtTeamName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                UiHelper.ShowWarning("Tên đội tuyển không được để trống.");
                return;
            }

            using var db = new AppDbContext();
            var team = db.Teams.Find(_selectedTeamId.Value);
            if (team == null) return;

            team.TeamName = name;
            team.Tag = txtTeamTag.Text.Trim().ToUpper();
            team.Region = cboTeamRegion.Text.Trim();
            team.Coach = txtTeamCoach.Text.Trim();
            db.SaveChanges();

            LoadTeams();
            LoadTeamDropdowns();
            LoadPlayers();
            ClearTeamForm();
            UiHelper.ShowInfo("Đã cập nhật thông tin đội tuyển.");
        }

        private void btnDeleteTeam_Click(object? sender, EventArgs e)
        {
            if (_selectedTeamId == null)
            {
                UiHelper.ShowWarning("Vui lòng chọn đội tuyển cần xóa.");
                return;
            }

            using var db = new AppDbContext();
            bool hasMatches = db.Matches.Any(m => m.TeamAId == _selectedTeamId.Value || m.TeamBId == _selectedTeamId.Value);
            if (hasMatches)
            {
                UiHelper.ShowWarning("Không thể xóa đội tuyển này vì đã có lịch thi đấu liên quan. Vui lòng xóa các trận đấu của đội này trước.");
                return;
            }

            var team = db.Teams.Find(_selectedTeamId.Value);
            if (team == null) return;

            if (!UiHelper.Confirm($"Bạn có chắc muốn xóa đội tuyển \"{team.TeamName}\" không?"))
                return;

            db.Teams.Remove(team);
            db.SaveChanges();

            LoadTeams();
            LoadTeamDropdowns();
            LoadPlayers();
            ClearTeamForm();
            UiHelper.ShowInfo("Đã xóa đội tuyển.");
        }

        private void btnClearTeam_Click(object? sender, EventArgs e) => ClearTeamForm();

        private void txtSearchTeam_TextChanged(object? sender, EventArgs e) => LoadTeams();

        private void btnResetTeamSearch_Click(object? sender, EventArgs e)
        {
            txtSearchTeam.Clear();
            LoadTeams();
        }

        // ==================== PLAYERS ====================

        private void LoadTeamDropdowns()
        {
            _isLoadingCombo = true;
            try
            {
                using var db = new AppDbContext();
                var teams = db.Teams.AsNoTracking().OrderBy(t => t.TeamName).ToList();

                var filterItems = new List<TeamDropdownItem>
                {
                    new() { TeamId = null, DisplayName = "-- Tất cả đội --" }
                };
                filterItems.AddRange(teams.Select(t => new TeamDropdownItem
                {
                    TeamId = t.TeamId,
                    DisplayName = t.ToString()
                }));

                cboFilterTeam.DataSource = filterItems;
                cboFilterTeam.DisplayMember = nameof(TeamDropdownItem.DisplayName);
                cboFilterTeam.ValueMember = nameof(TeamDropdownItem.TeamId);

                var assignItems = new List<TeamDropdownItem>
                {
                    new() { TeamId = null, DisplayName = "(Chưa có đội)" }
                };
                assignItems.AddRange(teams.Select(t => new TeamDropdownItem
                {
                    TeamId = t.TeamId,
                    DisplayName = t.ToString()
                }));

                cboPlayerTeam.DataSource = assignItems;
                cboPlayerTeam.DisplayMember = nameof(TeamDropdownItem.DisplayName);
                cboPlayerTeam.ValueMember = nameof(TeamDropdownItem.TeamId);
            }
            finally
            {
                _isLoadingCombo = false;
            }
        }

        private void LoadPlayers()
        {
            using var db = new AppDbContext();
            var keyword = txtSearchPlayer.Text.Trim().ToLower();
            int? filterTeamId = (cboFilterTeam.SelectedItem as TeamDropdownItem)?.TeamId;

            var query = db.Players
                .Include(p => p.Team)
                .AsNoTracking()
                .AsQueryable();

            if (filterTeamId.HasValue)
            {
                query = query.Where(p => p.TeamId == filterTeamId.Value);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p =>
                    p.IGN.ToLower().Contains(keyword) ||
                    p.FullName.ToLower().Contains(keyword) ||
                    p.Role.ToLower().Contains(keyword));
            }

            var list = query
                .OrderBy(p => p.IGN)
                .Select(p => new
                {
                    p.PlayerId,
                    p.IGN,
                    p.FullName,
                    p.Role,
                    p.Age,
                    p.TeamId,
                    TeamDisplay = p.Team != null ? p.Team.TeamName : "(Tự do)"
                })
                .ToList();

            dgvPlayers.DataSource = list;

            if (dgvPlayers.Columns.Count > 0)
            {
                dgvPlayers.Columns["PlayerId"]!.HeaderText = "Mã";
                dgvPlayers.Columns["IGN"]!.HeaderText = "IGN";
                dgvPlayers.Columns["FullName"]!.HeaderText = "Họ và tên";
                dgvPlayers.Columns["Role"]!.HeaderText = "Vị trí";
                dgvPlayers.Columns["Age"]!.HeaderText = "Tuổi";
                dgvPlayers.Columns["TeamId"]!.Visible = false;
                dgvPlayers.Columns["TeamDisplay"]!.HeaderText = "Đội chủ quản";

                dgvPlayers.Columns["PlayerId"]!.FillWeight = 9;
                dgvPlayers.Columns["IGN"]!.FillWeight = 20;
                dgvPlayers.Columns["FullName"]!.FillWeight = 28;
                dgvPlayers.Columns["Role"]!.FillWeight = 14;
                dgvPlayers.Columns["Age"]!.FillWeight = 9;
                dgvPlayers.Columns["TeamDisplay"]!.FillWeight = 20;
            }
        }

        private void ClearPlayerForm()
        {
            _selectedPlayerId = null;
            txtPlayerIgn.Clear();
            txtPlayerFullName.Clear();
            cboPlayerRole.Text = string.Empty;
            numPlayerAge.Value = 20;
            if (cboPlayerTeam.Items.Count > 0) cboPlayerTeam.SelectedIndex = 0;
            dgvPlayers.ClearSelection();
            txtPlayerIgn.Focus();
        }

        private void dgvPlayers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPlayers.Rows[e.RowIndex];
            _selectedPlayerId = Convert.ToInt32(row.Cells["PlayerId"].Value);
            txtPlayerIgn.Text = row.Cells["IGN"].Value?.ToString() ?? string.Empty;
            txtPlayerFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            cboPlayerRole.Text = row.Cells["Role"].Value?.ToString() ?? string.Empty;

            if (row.Cells["Age"].Value != null && int.TryParse(row.Cells["Age"].Value.ToString(), out int age))
            {
                numPlayerAge.Value = Math.Clamp(age, (int)numPlayerAge.Minimum, (int)numPlayerAge.Maximum);
            }

            int? teamId = row.Cells["TeamId"].Value == null ? null : Convert.ToInt32(row.Cells["TeamId"].Value);
            SelectTeamInCombo(cboPlayerTeam, teamId);
        }

        private static void SelectTeamInCombo(ComboBox combo, int? teamId)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is TeamDropdownItem item && item.TeamId == teamId)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private void btnAddPlayer_Click(object? sender, EventArgs e)
        {
            var ign = txtPlayerIgn.Text.Trim();
            if (string.IsNullOrEmpty(ign))
            {
                UiHelper.ShowWarning("Vui lòng nhập tên thi đấu (IGN) của tuyển thủ.");
                txtPlayerIgn.Focus();
                return;
            }

            int? teamId = (cboPlayerTeam.SelectedItem as TeamDropdownItem)?.TeamId;

            using var db = new AppDbContext();
            db.Players.Add(new Player
            {
                IGN = ign,
                FullName = txtPlayerFullName.Text.Trim(),
                Role = cboPlayerRole.Text.Trim(),
                Age = (int)numPlayerAge.Value,
                TeamId = teamId
            });
            db.SaveChanges();

            LoadPlayers();
            LoadTeams();
            ClearPlayerForm();
            UiHelper.ShowInfo("Đã thêm tuyển thủ thành công.");
        }

        private void btnUpdatePlayer_Click(object? sender, EventArgs e)
        {
            if (_selectedPlayerId == null)
            {
                UiHelper.ShowWarning("Vui lòng chọn tuyển thủ cần cập nhật.");
                return;
            }

            var ign = txtPlayerIgn.Text.Trim();
            if (string.IsNullOrEmpty(ign))
            {
                UiHelper.ShowWarning("Tên thi đấu (IGN) không được để trống.");
                return;
            }

            int? teamId = (cboPlayerTeam.SelectedItem as TeamDropdownItem)?.TeamId;

            using var db = new AppDbContext();
            var player = db.Players.Find(_selectedPlayerId.Value);
            if (player == null) return;

            player.IGN = ign;
            player.FullName = txtPlayerFullName.Text.Trim();
            player.Role = cboPlayerRole.Text.Trim();
            player.Age = (int)numPlayerAge.Value;
            player.TeamId = teamId;
            db.SaveChanges();

            LoadPlayers();
            LoadTeams();
            ClearPlayerForm();
            UiHelper.ShowInfo("Đã cập nhật thông tin tuyển thủ.");
        }

        private void btnDeletePlayer_Click(object? sender, EventArgs e)
        {
            if (_selectedPlayerId == null)
            {
                UiHelper.ShowWarning("Vui lòng chọn tuyển thủ cần xóa.");
                return;
            }

            using var db = new AppDbContext();
            var player = db.Players.Find(_selectedPlayerId.Value);
            if (player == null) return;

            if (!UiHelper.Confirm($"Bạn có chắc muốn xóa tuyển thủ \"{player.IGN}\" không?"))
                return;

            db.Players.Remove(player);
            db.SaveChanges();

            LoadPlayers();
            LoadTeams();
            ClearPlayerForm();
            UiHelper.ShowInfo("Đã xóa tuyển thủ.");
        }

        private void btnClearPlayer_Click(object? sender, EventArgs e) => ClearPlayerForm();

        private void txtSearchPlayer_TextChanged(object? sender, EventArgs e) => LoadPlayers();

        private void cboFilterTeam_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isLoadingCombo) LoadPlayers();
        }

        private void btnResetPlayerSearch_Click(object? sender, EventArgs e)
        {
            txtSearchPlayer.Clear();
            if (cboFilterTeam.Items.Count > 0) cboFilterTeam.SelectedIndex = 0;
            LoadPlayers();
        }
    }
}
