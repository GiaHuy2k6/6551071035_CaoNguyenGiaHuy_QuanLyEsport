using System.Text;

namespace QLEsport.Forms
{
    internal static class UiHelper
    {
        public static readonly Color SidebarBg = EsportTheme.SurfaceDark;
        public static readonly Color SidebarActive = EsportTheme.ActiveRedBg;
        public static readonly Color SidebarHover = EsportTheme.SidebarHover;
        public static readonly Color PageBg = EsportTheme.MainCanvas;
        public static readonly Color TextPrimary = EsportTheme.TextPrimary;
        public static readonly Color TextSecondary = EsportTheme.TextMuted;
        public static readonly Color GridHeaderBg = EsportTheme.GridHeaderBg;
        public static readonly Color GridAltRowBg = EsportTheme.CardAltBg;
        public static readonly Color GridSelectionBg = EsportTheme.GridSelectionBg;
        public static readonly Color GridLineColor = EsportTheme.GridLine;

        public static void StyleDataGridView(DataGridView dgv, int rowHeight = 36) =>
            EsportTheme.StyleDataGridView(dgv, rowHeight);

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
