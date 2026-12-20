using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sland.WinForms.Helpers
{
    public static class UiHelper
    {
        public static readonly Font HeaderFont = new Font("Segoe UI", 16, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 9, FontStyle.Regular);
        public static readonly Color PrimaryColor = Color.FromArgb(255, 184, 46);
        public static readonly Color AccentColor = Color.FromArgb(44, 205, 159);
        public static readonly Color DangerColor = Color.FromArgb(244, 91, 105);
        public static readonly Color InfoColor = Color.FromArgb(69, 151, 231);
        public static readonly Color BackgroundColor = Color.FromArgb(24, 31, 58);
        public static readonly Color SurfaceColor = Color.FromArgb(29, 37, 69);
        public static readonly Color SurfaceLightColor = Color.FromArgb(35, 45, 82);
        public static readonly Color SidebarColor = Color.FromArgb(13, 18, 38);
        public static readonly Color SidebarHoverColor = Color.FromArgb(31, 38, 74);
        public static readonly Color SidebarActiveColor = Color.FromArgb(64, 52, 35);
        public static readonly Color GridHeaderColor = Color.FromArgb(16, 22, 44);
        public static readonly Color BorderColor = Color.FromArgb(50, 61, 99);
        public static readonly Color TextColor = Color.FromArgb(234, 240, 255);
        public static readonly Color MutedTextColor = Color.FromArgb(147, 158, 188);

        public static Button CreateActionButton(string text)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = false,
                Height = 38,
                Width = 126,
                FlatStyle = FlatStyle.Flat,
                BackColor = GetActionColor(text),
                ForeColor = GetActionForeColor(text),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseCompatibleTextRendering = true
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor, 0.12F);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor, 0.12F);
            ApplyRoundedRegion(button, 8);
            return button;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.BackgroundColor = SurfaceColor;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BorderColor;
            grid.RowTemplate.Height = 42;
            grid.ColumnHeadersHeight = 48;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            grid.DefaultCellStyle.Font = NormalFont;
            grid.DefaultCellStyle.BackColor = SurfaceColor;
            grid.DefaultCellStyle.ForeColor = TextColor;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 63, 107);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(26, 34, 64);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = TextColor;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeaderColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        public static void ApplyDashboardTheme(Control root)
        {
            if (root == null) return;

            foreach (Control child in root.Controls)
            {
                StyleControl(child);
                if (child.HasChildren)
                {
                    ApplyDashboardTheme(child);
                }
            }
        }

        private static void StyleControl(Control control)
        {
            if (control is DataGridView grid)
            {
                StyleGrid(grid);
                return;
            }

            if (control is Panel panel)
            {
                if (panel.BackColor == Color.White || panel.BackColor == Color.WhiteSmoke || panel.BackColor == SystemColors.Control)
                {
                    panel.BackColor = SurfaceColor;
                }
            }

            if (control is TabPage tabPage)
            {
                tabPage.BackColor = BackgroundColor;
            }

            if (control is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
                textBox.BackColor = SurfaceLightColor;
                textBox.ForeColor = TextColor;
                textBox.Font = NormalFont;
                return;
            }

            if (control is ComboBox comboBox)
            {
                comboBox.FlatStyle = FlatStyle.Flat;
                comboBox.Font = NormalFont;
                comboBox.BackColor = SurfaceLightColor;
                comboBox.ForeColor = TextColor;
                return;
            }

            if (control is DateTimePicker dateTimePicker)
            {
                dateTimePicker.Font = NormalFont;
                dateTimePicker.CalendarForeColor = TextColor;
                dateTimePicker.CalendarMonthBackground = SurfaceColor;
                return;
            }

            if (control is Button button)
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.BackColor = GetActionColor(button.Text);
                button.ForeColor = GetActionForeColor(button.Text);
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor, 0.12F);
                button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor, 0.12F);
                button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
                ApplyRoundedRegion(button, 8);
                return;
            }

            if (control is CheckBox checkBox)
            {
                checkBox.ForeColor = TextColor;
                checkBox.Font = NormalFont;
                return;
            }

            if (control is Label label)
            {
                if (Equals(label.Tag, "DarkText"))
                {
                    label.ForeColor = Color.Black;
                    return;
                }

                if (label.Font.Size <= 9f && label.Font.Style == FontStyle.Regular)
                {
                    label.ForeColor = MutedTextColor;
                }
                else
                {
                    label.ForeColor = TextColor;
                }
            }
        }

        public static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null)
            {
                return;
            }

            control.Resize += delegate { SetRoundedRegion(control, radius); };
            SetRoundedRegion(control, radius);
        }

        private static void SetRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            using (var path = CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                control.Region = new Region(path);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            var diameter = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Color GetActionColor(string text)
        {
            var value = (text ?? string.Empty).ToLowerInvariant();
            if (value.Contains("xóa") || value.Contains("hủy") || value.Contains("đăng xuất"))
            {
                return DangerColor;
            }

            if (value.Contains("sửa") || value.Contains("chi tiết") || value.Contains("tải") || value.Contains("in"))
            {
                return InfoColor;
            }

            if (value.Contains("lưu") || value.Contains("thêm") || value.Contains("đặt") || value.Contains("gửi") || value.Contains("đăng ký") || value.Contains("áp dụng") || value.Contains("xem"))
            {
                return AccentColor;
            }

            if (value.Contains("xử lý") || value.Contains("thanh toán") || value.Contains("trạng thái"))
            {
                return PrimaryColor;
            }

            return SurfaceLightColor;
        }

        private static Color GetActionForeColor(string text)
        {
            var value = (text ?? string.Empty).ToLowerInvariant();
            return value.Contains("xử lý") || value.Contains("thanh toán") || value.Contains("trạng thái")
                ? Color.FromArgb(18, 24, 44)
                : Color.White;
        }
    }
}
