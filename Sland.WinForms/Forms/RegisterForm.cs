using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sland.WinForms.DataAccess;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.Forms
{
    public class RegisterForm : Form
    {
        private readonly TextBox _txtFullName;
        private readonly TextBox _txtUsername;
        private readonly TextBox _txtEmail;
        private readonly TextBox _txtPhone;
        private readonly DateTimePicker _dtpBirthday;
        private readonly ComboBox _cboGender;
        private readonly TextBox _txtPassword;
        private readonly TextBox _txtAffiliateRef;
        private readonly CheckBox _chkShowPassword;
        private readonly AuthRepository _authRepository;
        private readonly CardPanel _cardPanel;

        public RegisterForm()
        {
            _authRepository = new AuthRepository();

            Text = "Đăng ký tài khoản";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(880, 680);
            MinimumSize = new Size(880, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(15, 22, 43);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint,
                true);

            _cardPanel = new CardPanel
            {
                Size = new Size(450, 590)
            };
            Controls.Add(_cardPanel);

            var lblTitle = new Label
            {
                Text = "Đăng ký tài khoản mới",
                AutoSize = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(38, 28)
            };

            _cardPanel.Controls.Add(lblTitle);

            var currentTop = 84;
            const int labelLeft = 40;
            const int inputLeft = 40;
            const int inputWidth = 370;
            const int step = 50;

            _cardPanel.Controls.Add(CreateLabel("Họ và tên", labelLeft, currentTop));
            _txtFullName = CreateTextBox(inputLeft, currentTop + 24, inputWidth);
            _cardPanel.Controls.Add(_txtFullName);
            currentTop += step;

            _cardPanel.Controls.Add(CreateLabel("Tên đăng nhập", labelLeft, currentTop));
            _txtUsername = CreateTextBox(inputLeft, currentTop + 24, inputWidth);
            _cardPanel.Controls.Add(_txtUsername);
            currentTop += step;

            _cardPanel.Controls.Add(CreateLabel("Email", labelLeft, currentTop));
            _txtEmail = CreateTextBox(inputLeft, currentTop + 24, inputWidth);
            _cardPanel.Controls.Add(_txtEmail);
            currentTop += step;

            _cardPanel.Controls.Add(CreateLabel("Điện thoại", labelLeft, currentTop));
            _txtPhone = CreateTextBox(inputLeft, currentTop + 24, inputWidth);
            _cardPanel.Controls.Add(_txtPhone);
            currentTop += step;

            _cardPanel.Controls.Add(CreateLabel("Ngày sinh", labelLeft, currentTop));
            _dtpBirthday = new DateTimePicker
            {
                Location = new Point(inputLeft, currentTop + 24),
                Width = 220,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddYears(-18),
                Font = new Font("Segoe UI", 10F),
                CalendarForeColor = Color.White,
                CalendarMonthBackground = Color.FromArgb(31, 40, 78)
            };
            _cardPanel.Controls.Add(_dtpBirthday);
            currentTop += step;

            _cardPanel.Controls.Add(CreateLabel("Giới tính", labelLeft, currentTop));
            _cboGender = new ComboBox
            {
                Location = new Point(inputLeft, currentTop + 24),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(31, 40, 78),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _cboGender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            _cboGender.SelectedIndex = 0;
            _cardPanel.Controls.Add(_cboGender);
            currentTop += step;

            _cardPanel.Controls.Add(CreateLabel("Mật khẩu", labelLeft, currentTop));
            _txtPassword = CreateTextBox(inputLeft, currentTop + 24, inputWidth);
            _txtPassword.UseSystemPasswordChar = true;
            _cardPanel.Controls.Add(_txtPassword);
            currentTop += 46;

            _chkShowPassword = new CheckBox
            {
                Text = "Hiện mật khẩu",
                AutoSize = true,
                Location = new Point(inputLeft, currentTop),
                ForeColor = Color.FromArgb(155, 166, 196),
                FlatStyle = FlatStyle.Flat
            };
            _chkShowPassword.CheckedChanged += delegate
            {
                _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
            };
            _cardPanel.Controls.Add(_chkShowPassword);
            currentTop += 30;

            _cardPanel.Controls.Add(CreateLabel("Mã giới thiệu", labelLeft, currentTop));
            _txtAffiliateRef = CreateTextBox(inputLeft, currentTop + 24, inputWidth);
            _cardPanel.Controls.Add(_txtAffiliateRef);

            var btnSave = new Button
            {
                Text = "Tạo tài khoản",
                Location = new Point(40, 520),
                Size = new Size(140, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 184, 46),
                ForeColor = Color.FromArgb(18, 24, 44),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            _cardPanel.Controls.Add(btnSave);

            Resize += delegate { LayoutCard(); };
            Shown += delegate
            {
                LayoutCard();
                _txtFullName.Focus();
            };

            LayoutCard();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(15, 22, 43));

            DrawTopLeftWave(g);
            DrawBottomWave(g);
            DrawRightBlob(g);
            DrawDecorDots(g);
        }

        private void LayoutCard()
        {
            _cardPanel.Location = new Point(
                Math.Max(34, (ClientSize.Width - _cardPanel.Width) / 2),
                Math.Max(28, (ClientSize.Height - _cardPanel.Height) / 2));
        }

        private static Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                ForeColor = Color.FromArgb(234, 240, 255)
            };
        }

        private static TextBox CreateTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(31, 40, 78),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void DrawTopLeftWave(Graphics g)
        {
            using (var path = new GraphicsPath())
            {
                path.AddBezier(
                    new Point(-40, 0),
                    new Point(120, -8),
                    new Point(290, 46),
                    new Point(255, 120));
                path.AddLine(255, 120, 0, 154);
                path.AddLine(0, 154, -40, 0);

                using (var brush = new LinearGradientBrush(
                    new Rectangle(-40, 0, 330, 180),
                    Color.FromArgb(22, 32, 62),
                    Color.FromArgb(13, 18, 38),
                    0F))
                {
                    g.FillPath(brush, path);
                }
            }

            using (var brush = new LinearGradientBrush(
                new Rectangle(-90, -30, 230, 140),
                Color.FromArgb(26, 40, 75),
                Color.FromArgb(13, 18, 38),
                45F))
            {
                g.FillEllipse(brush, -105, -36, 220, 130);
            }
        }

        private void DrawBottomWave(Graphics g)
        {
            using (var path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddBezier(
                    new Point(-20, ClientSize.Height - 98),
                    new Point(140, ClientSize.Height - 110),
                    new Point(270, ClientSize.Height - 152),
                    new Point(420, ClientSize.Height - 108));
                path.AddBezier(
                    new Point(420, ClientSize.Height - 108),
                    new Point(580, ClientSize.Height - 66),
                    new Point(720, ClientSize.Height - 32),
                    new Point(ClientSize.Width + 10, ClientSize.Height - 74));
                path.AddLine(ClientSize.Width + 10, ClientSize.Height + 10, -20, ClientSize.Height + 10);
                path.CloseFigure();

                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, ClientSize.Height - 170, ClientSize.Width, 180),
                    Color.FromArgb(18, 28, 56),
                    Color.FromArgb(13, 18, 38),
                    0F))
                {
                    g.FillPath(brush, path);
                }
            }
        }

        private void DrawRightBlob(Graphics g)
        {
            using (var brush = new LinearGradientBrush(
                new Rectangle(ClientSize.Width - 170, 150, 220, 240),
                Color.FromArgb(24, 36, 70),
                Color.FromArgb(13, 18, 38),
                45F))
            {
                g.FillEllipse(brush, ClientSize.Width - 145, 180, 230, 220);
            }
        }

        private void DrawDecorDots(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(42, 55, 96)))
            {
                for (var i = 0; i < 7; i++)
                {
                    g.FillEllipse(brush, ClientSize.Width - 180 + (i * 14), 26, 6, 6);
                }

                for (var i = 0; i < 6; i++)
                {
                    g.FillEllipse(brush, 26, ClientSize.Height - 182 + (i * 14), 6, 6);
                }

                for (var row = 0; row < 5; row++)
                {
                    for (var col = 0; col < 2; col++)
                    {
                        g.FillEllipse(
                            brush,
                            ClientSize.Width - 82 + (col * 12),
                            ClientSize.Height - 168 + (row * 14),
                            6,
                            6);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidationHelper.HasRequiredText(_txtFullName.Text, _txtUsername.Text, _txtEmail.Text, _txtPhone.Text, _txtPassword.Text))
                {
                    MessageHelper.Error("Vui lòng nhập đầy đủ thông tin.");
                    return;
                }

                if (!ValidationHelper.IsValidEmail(_txtEmail.Text))
                {
                    MessageHelper.Error("Email không hợp lệ.");
                    return;
                }

                if (!ValidationHelper.IsValidPhone(_txtPhone.Text))
                {
                    MessageHelper.Error("Số điện thoại không hợp lệ.");
                    return;
                }

                _authRepository.Register(
                    _txtFullName.Text,
                    _txtUsername.Text,
                    _txtEmail.Text,
                    _txtPhone.Text,
                    _dtpBirthday.Value.Date,
                    Convert.ToString(_cboGender.SelectedItem),
                    _txtPassword.Text,
                    _txtAffiliateRef.Text);

                MessageHelper.Info("Đăng ký thành công. Bạn có thể đăng nhập ngay bây giờ.");
                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.Error(ex.Message);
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

        private sealed class CardPanel : Panel
        {
            public CardPanel()
            {
                DoubleBuffered = true;
                BackColor = Color.FromArgb(24, 31, 58);
                Resize += delegate { UpdateRegion(); };
                UpdateRegion();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);

                using (var shadowBrush = new SolidBrush(Color.FromArgb(80, 0, 0, 0)))
                using (var shadowPath = CreateRoundedPath(new Rectangle(7, 9, Width - 15, Height - 15), 24))
                {
                    e.Graphics.FillPath(shadowBrush, shadowPath);
                }

                using (var fillPath = CreateRoundedPath(rect, 24))
                using (var fillBrush = new SolidBrush(Color.FromArgb(24, 31, 58)))
                using (var borderPen = new Pen(Color.FromArgb(55, 68, 112)))
                {
                    e.Graphics.FillPath(fillBrush, fillPath);
                    e.Graphics.DrawPath(borderPen, fillPath);
                }
            }

            private void UpdateRegion()
            {
                using (var path = CreateRoundedPath(new Rectangle(0, 0, Width, Height), 24))
                {
                    Region = new Region(path);
                }
            }
        }
    }
}
