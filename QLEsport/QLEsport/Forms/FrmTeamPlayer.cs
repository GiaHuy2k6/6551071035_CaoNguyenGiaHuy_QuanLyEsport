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
            ApplyEsportTheme();
        }

        private void ApplyEsportTheme()
        {
            EsportTheme.EnableDoubleBufferingRecursive(this);
            EsportTheme.StyleDataGridView(dgvTeams, 36);
            EsportTheme.StyleDataGridView(dgvTeamRoster, 32);
            EsportTheme.StyleDataGridView(dgvPlayers, 36);

            EsportTheme.StyleCardPanel(pnlTeamList);
            EsportTheme.StyleCardPanel(pnlTeamForm);
            EsportTheme.StyleCardPanel(pnlPlayerList);
            EsportTheme.StyleCardPanel(pnlPlayerForm);
            EsportTheme.StyleCardPanel(pnlPlayerCard, isHero: true);

            EsportTheme.StylePrimaryButton(btnAddTeam);
            EsportTheme.StyleSuccessButton(btnUpdateTeam);
            EsportTheme.StyleOutlineButton(btnDeleteTeam);
            EsportTheme.StyleSecondaryButton(btnClearTeam);
            EsportTheme.StyleOutlineButton(btnExportTeams);
            EsportTheme.StyleSecondaryButton(btnResetTeamSearch);

            EsportTheme.StylePrimaryButton(btnAddPlayer);
            EsportTheme.StyleSuccessButton(btnUpdatePlayer);
            EsportTheme.StyleOutlineButton(btnDeletePlayer);
            EsportTheme.StyleSecondaryButton(btnClearPlayer);
            EsportTheme.StyleOutlineButton(btnExportPlayers);
            EsportTheme.StyleSecondaryButton(btnResetPlayerSearch);

            EsportTheme.StyleInputControls(this);
        }

        private void FrmTeamPlayer_Load(object? sender, EventArgs e)
        {
            LoadFilterDropdowns();
            LoadTeams();
            LoadPlayers();
        }

        // ==================== FILTERS ====================

        private void LoadFilterDropdowns()
        {
            _isLoadingCombo = true;
            try
            {
                using var db = new AppDbContext();
                var teams = db.Teams.AsNoTracking().OrderBy(t => t.TeamName).ToList();

                // Region filter for Teams
                var prevRegion = cboFilterTeamRegion.SelectedItem?.ToString();
                var regions = teams
                    .Select(t => t.Region)
                    .Where(r => !string.IsNullOrWhiteSpace(r))
                    .Distinct()
                    .OrderBy(r => r)
                    .ToList();

                cboFilterTeamRegion.Items.Clear();
                cboFilterTeamRegion.Items.Add("-- Tất cả khu vực --");
                foreach (var r in regions) cboFilterTeamRegion.Items.Add(r);
                cboFilterTeamRegion.SelectedIndex = !string.IsNullOrEmpty(prevRegion) && cboFilterTeamRegion.Items.Contains(prevRegion)
                    ? cboFilterTeamRegion.Items.IndexOf(prevRegion)
                    : 0;

                // Role filter for Players
                var prevRole = cboFilterRole.SelectedItem?.ToString();
                var roles = db.Players
                    .AsNoTracking()
                    .Select(p => p.Role)
                    .Where(r => !string.IsNullOrWhiteSpace(r))
                    .Distinct()
                    .OrderBy(r => r)
                    .ToList();

                cboFilterRole.Items.Clear();
                cboFilterRole.Items.Add("-- Tất cả vị trí --");
                foreach (var r in roles) cboFilterRole.Items.Add(r);
                cboFilterRole.SelectedIndex = !string.IsNullOrEmpty(prevRole) && cboFilterRole.Items.Contains(prevRole)
                    ? cboFilterRole.Items.IndexOf(prevRole)
                    : 0;

                // Team filter & assignment dropdowns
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

        // ==================== TEAMS ====================

        private void LoadTeams()
        {
            using var db = new AppDbContext();
            var keyword = txtSearchTeam.Text.Trim().ToLower();
            var regionFilter = cboFilterTeamRegion.SelectedIndex > 0
                ? cboFilterTeamRegion.SelectedItem?.ToString()
                : null;

            int totalTeams = db.Teams.AsNoTracking().Count();
            int totalPlayers = db.Players.AsNoTracking().Count();

            var query = db.Teams
                .Include(t => t.Players)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(regionFilter))
            {
                query = query.Where(t => t.Region == regionFilter);
            }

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
            lblTeamSummary.Text = $"Hiển thị {list.Count} / {totalTeams} đội tuyển  •  Tổng số tuyển thủ toàn giải: {totalPlayers}";

            if (dgvTeams.Columns.Count > 0)
            {
                dgvTeams.Columns["TeamId"]!.HeaderText = "Mã";
                dgvTeams.Columns["TeamName"]!.HeaderText = "Tên đội tuyển";
                dgvTeams.Columns["Tag"]!.HeaderText = "Viết tắt";
                dgvTeams.Columns["Region"]!.HeaderText = "Khu vực";
                dgvTeams.Columns["Coach"]!.HeaderText = "Huấn luyện viên";
                dgvTeams.Columns["PlayerCount"]!.HeaderText = "Thành viên";

                dgvTeams.Columns["TeamId"]!.FillWeight = 9;
                dgvTeams.Columns["TeamName"]!.FillWeight = 31;
                dgvTeams.Columns["Tag"]!.FillWeight = 13;
                dgvTeams.Columns["Region"]!.FillWeight = 13;
                dgvTeams.Columns["Coach"]!.FillWeight = 20;
                dgvTeams.Columns["PlayerCount"]!.FillWeight = 14;
                dgvTeams.Columns["PlayerCount"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (_selectedTeamId.HasValue)
            {
                LoadSelectedTeamRoster(_selectedTeamId.Value, txtTeamName.Text);
            }
            else if (list.Count > 0)
            {
                LoadSelectedTeamRoster(list[0].TeamId, list[0].TeamName);
            }
            else
            {
                dgvTeamRoster.DataSource = null;
                lblTeamRosterTitle.Text = "Đội hình hiện tại";
            }
        }

        private void LoadSelectedTeamRoster(int teamId, string teamName)
        {
            using var db = new AppDbContext();
            var roster = db.Players
                .AsNoTracking()
                .Where(p => p.TeamId == teamId)
                .OrderBy(p => p.Role)
                .ThenBy(p => p.IGN)
                .Select(p => new
                {
                    p.IGN,
                    p.Role,
                    p.Age
                })
                .ToList();

            lblTeamRosterTitle.Text = $"Đội hình {teamName} ({roster.Count} tuyển thủ)";
            dgvTeamRoster.DataSource = roster;

            if (dgvTeamRoster.Columns.Count > 0)
            {
                dgvTeamRoster.Columns["IGN"]!.HeaderText = "IGN";
                dgvTeamRoster.Columns["Role"]!.HeaderText = "Vị trí";
                dgvTeamRoster.Columns["Age"]!.HeaderText = "Tuổi";

                dgvTeamRoster.Columns["IGN"]!.FillWeight = 44;
                dgvTeamRoster.Columns["Role"]!.FillWeight = 34;
                dgvTeamRoster.Columns["Age"]!.FillWeight = 22;
                dgvTeamRoster.Columns["Age"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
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
            var teamName = row.Cells["TeamName"].Value?.ToString() ?? string.Empty;
            txtTeamName.Text = teamName;
            txtTeamTag.Text = row.Cells["Tag"].Value?.ToString() ?? string.Empty;
            cboTeamRegion.Text = row.Cells["Region"].Value?.ToString() ?? string.Empty;
            txtTeamCoach.Text = row.Cells["Coach"].Value?.ToString() ?? string.Empty;

            LoadSelectedTeamRoster(_selectedTeamId.Value, teamName);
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

            LoadFilterDropdowns();
            LoadTeams();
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

            LoadFilterDropdowns();
            LoadTeams();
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

            ClearTeamForm();
            LoadFilterDropdowns();
            LoadTeams();
            LoadPlayers();
            UiHelper.ShowInfo("Đã xóa đội tuyển.");
        }

        private void btnClearTeam_Click(object? sender, EventArgs e) => ClearTeamForm();

        private void txtSearchTeam_TextChanged(object? sender, EventArgs e) => LoadTeams();

        private void cboFilterTeamRegion_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isLoadingCombo) LoadTeams();
        }

        private void btnResetTeamSearch_Click(object? sender, EventArgs e)
        {
            txtSearchTeam.Clear();
            if (cboFilterTeamRegion.Items.Count > 0) cboFilterTeamRegion.SelectedIndex = 0;
            LoadTeams();
        }

        private void btnExportTeams_Click(object? sender, EventArgs e) =>
            UiHelper.ExportDataGridViewToCsv(dgvTeams, "DanhSachDoiTuyen");

        // ==================== PLAYERS ====================

        private void LoadPlayers()
        {
            using var db = new AppDbContext();
            var keyword = txtSearchPlayer.Text.Trim().ToLower();
            int? filterTeamId = (cboFilterTeam.SelectedItem as TeamDropdownItem)?.TeamId;
            var filterRole = cboFilterRole.SelectedIndex > 0
                ? cboFilterRole.SelectedItem?.ToString()
                : null;

            var query = db.Players
                .Include(p => p.Team)
                .AsNoTracking()
                .AsQueryable();

            if (filterTeamId.HasValue)
            {
                query = query.Where(p => p.TeamId == filterTeamId.Value);
            }

            if (!string.IsNullOrEmpty(filterRole))
            {
                query = query.Where(p => p.Role == filterRole);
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

            var ages = list.Where(p => p.Age.HasValue).Select(p => p.Age!.Value).ToList();
            double avgAge = ages.Count > 0 ? ages.Average() : 0;
            lblPlayerSummary.Text = $"Hiển thị {list.Count} tuyển thủ  •  Độ tuổi trung bình: {avgAge:0.0} tuổi";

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
                dgvPlayers.Columns["Age"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (_selectedPlayerId.HasValue)
            {
                UpdatePlayerProfileCard(_selectedPlayerId.Value);
            }
            else if (list.Count > 0)
            {
                UpdatePlayerProfileCard(list[0].PlayerId);
            }
        }

        private void UpdatePlayerProfileCard(int playerId)
        {
            using var db = new AppDbContext();
            var player = db.Players
                .Include(p => p.Team)
                .AsNoTracking()
                .FirstOrDefault(p => p.PlayerId == playerId);

            if (player == null)
            {
                lblCardIgn.Text = "Chọn tuyển thủ";
                lblCardRoleAge.Text = "Vị trí: —  •  Tuổi: —";
                lblCardTeam.Text = "Đội chủ quản: —";
                lblCardExtra.Text = "Nhấp vào một dòng để xem hồ sơ tuyển thủ.";
                return;
            }

            lblCardIgn.Text = player.IGN;
            lblCardRoleAge.Text = $"Vị trí: {(string.IsNullOrWhiteSpace(player.Role) ? "Chưa rõ" : player.Role)}  •  {(player.Age.HasValue ? $"{player.Age} tuổi" : "Chưa rõ tuổi")}";

            if (player.Team != null)
            {
                lblCardTeam.Text = $"Đội: {player.Team.TeamName} ({player.Team.Tag})  •  {player.Team.Region}";
                var teammates = db.Players
                    .AsNoTracking()
                    .Where(p => p.TeamId == player.TeamId && p.PlayerId != player.PlayerId)
                    .OrderBy(p => p.IGN)
                    .Select(p => p.IGN)
                    .Take(5)
                    .ToList();

                var teammatesText = teammates.Count > 0 ? string.Join(", ", teammates) : "Chưa có";
                lblCardExtra.Text = $"Họ tên: {player.FullName}\r\nHLV: {player.Team.Coach}\r\nĐồng đội: {teammatesText}";
            }
            else
            {
                lblCardTeam.Text = "Đội chủ quản: Tuyển thủ tự do";
                lblCardExtra.Text = $"Họ tên: {player.FullName}\r\nHiện chưa trực thuộc đội tuyển nào.";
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

            if (row.Cells["Age"].Value?.ToString() is string ageStr && int.TryParse(ageStr, out int age))
            {
                numPlayerAge.Value = Math.Clamp(age, (int)numPlayerAge.Minimum, (int)numPlayerAge.Maximum);
            }

            int? teamId = row.Cells["TeamId"].Value == null ? null : Convert.ToInt32(row.Cells["TeamId"].Value);
            SelectTeamInCombo(cboPlayerTeam, teamId);
            UpdatePlayerProfileCard(_selectedPlayerId.Value);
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

            LoadFilterDropdowns();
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

            LoadFilterDropdowns();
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

            ClearPlayerForm();
            LoadFilterDropdowns();
            LoadPlayers();
            LoadTeams();
            UiHelper.ShowInfo("Đã xóa tuyển thủ.");
        }

        private void btnClearPlayer_Click(object? sender, EventArgs e) => ClearPlayerForm();

        private void txtSearchPlayer_TextChanged(object? sender, EventArgs e) => LoadPlayers();

        private void cboFilterTeam_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isLoadingCombo) LoadPlayers();
        }

        private void cboFilterRole_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isLoadingCombo) LoadPlayers();
        }

        private void btnResetPlayerSearch_Click(object? sender, EventArgs e)
        {
            txtSearchPlayer.Clear();
            if (cboFilterTeam.Items.Count > 0) cboFilterTeam.SelectedIndex = 0;
            if (cboFilterRole.Items.Count > 0) cboFilterRole.SelectedIndex = 0;
            LoadPlayers();
        }

        private void btnExportPlayers_Click(object? sender, EventArgs e) =>
            UiHelper.ExportDataGridViewToCsv(dgvPlayers, "DanhSachTuyenThu");
    }
}
