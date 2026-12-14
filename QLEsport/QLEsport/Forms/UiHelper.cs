using System.Text;

namespace QLEsport.Forms
{
    internal static class UiHelper
    {
        public static readonly Color SidebarBg = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive = Color.FromArgb(79, 70, 229);
        public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);
        public static readonly Color PageBg = Color.FromArgb(241, 245, 249);
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139);
        public static readonly Color GridHeaderBg = Color.FromArgb(30, 41, 59);
        public static readonly Color GridAltRowBg = Color.FromArgb(248, 250, 252);
        public static readonly Color GridSelectionBg = Color.FromArgb(224, 231, 255);
        public static readonly Color GridLineColor = Color.FromArgb(226, 232, 240);

        public static void StyleDataGridView(DataGridView dgv, int rowHeight = 34)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = GridLineColor;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = rowHeight;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridHeaderBg,
                ForeColor = Color.White,
                SelectionBackColor = GridHeaderBg,
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                SelectionBackColor = GridSelectionBg,
                SelectionForeColor = TextPrimary,
                Padding = new Padding(8, 0, 8, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridAltRowBg,
                ForeColor = TextPrimary,
                SelectionBackColor = GridSelectionBg,
                SelectionForeColor = TextPrimary
            };
        }

        public static void ExportDataGridViewToCsv(DataGridView dgv, string defaultFileName)
        {
            if (dgv.Rows.Count == 0)
            {
                ShowWarning("Không có dữ liệu để xuất.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                Title = "Xuất dữ liệu ra file CSV"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            var visibleCols = dgv.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", visibleCols.Select(c => EscapeCsv(c.HeaderText))));

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                var values = visibleCols.Select(c => EscapeCsv(row.Cells[c.Index].Value?.ToString() ?? string.Empty));
                sb.AppendLine(string.Join(",", values));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            ShowInfo($"Đã xuất dữ liệu thành công:\n{sfd.FileName}");
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }

        public static void ShowInfo(string message, string title = "Thông báo") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void ShowWarning(string message, string title = "Cảnh báo") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static bool Confirm(string message, string title = "Xác nhận") =>
            MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
