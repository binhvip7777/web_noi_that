using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sland.WinForms.DataAccess;
using Sland.WinForms.Helpers;

namespace Sland.WinForms.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox _txtUsername;
        private readonly TextBox _txtPassword;
        private readonly CheckBox _chkShowPassword;
        private readonly AuthRepository _authRepository;
        private readonly RoundedCardPanel _cardPanel;
        private readonly Button _btnLogin;
        private readonly Button _btnRegister;

        public LoginForm()
        {
            _authRepository = new AuthRepository();

            Text = "SLAND Desktop - Đăng nhập";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(960, 580);
            MinimumSize = new Size(960, 580);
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

            _cardPanel = new RoundedCardPanel
            {
                Size = new Size(420, 430)
            };
            Controls.Add(_cardPanel);

            var avatar = new AvatarCircle
            {
                Size = new Size(86, 86),
                Location = new Point(167, 24)
            };

            var lblTitle = new Label
            {
                Text = "Chào mừng trở lại!",
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(78, 118)
            };

            var lblUserIcon = new Label
            {
                Text = "👤",
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 11F),
                ForeColor = Color.FromArgb(255, 202, 89),
                Location = new Point(44, 170)
            };

            _txtUsername = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(76, 172),
                Width = 300,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(31, 40, 78),
                ForeColor = Color.White
            };

            var lineUsername = new Panel
            {
                BackColor = Color.FromArgb(62, 75, 118),
                Location = new Point(44, 198),
                Size = new Size(332, 1)
            };

            var lblPasswordIcon = new Label
            {
                Text = "🔒",
                AutoSize = true,
                Font = new Font("Segoe UI Emoji", 11F),
                ForeColor = Color.FromArgb(255, 202, 89),
                Location = new Point(44, 222)
            };

            _txtPassword = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(76, 224),
                Width = 300,
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                BackColor = Color.FromArgb(31, 40, 78),
                ForeColor = Color.White
            };

            var linePassword = new Panel
            {
                BackColor = Color.FromArgb(255, 184, 46),
                Location = new Point(44, 250),
                Size = new Size(332, 1)
            };

            _chkShowPassword = new CheckBox
            {
                Text = "Hiện mật khẩu",
                AutoSize = true,
                Location = new Point(44, 266),
                ForeColor = Color.FromArgb(155, 166, 196),
                FlatStyle = FlatStyle.Flat
            };
            _chkShowPassword.CheckedChanged += delegate
            {
                _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;
            };

            _btnLogin = new Button
            {
                Text = "Đăng nhập",
                Size = new Size(332, 42),
                Location = new Point(44, 308),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 184, 46),
                ForeColor = Color.FromArgb(18, 24, 44),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.Click += BtnLogin_Click;

            _btnRegister = new Button
            {
                Text = "Đăng ký",
                Size = new Size(180, 30),
                Location = new Point(120, 360),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(31, 40, 78),
                ForeColor = Color.FromArgb(255, 202, 89),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnRegister.FlatAppearance.BorderSize = 0;
            _btnRegister.Click += BtnRegister_Click;

            _cardPanel.Controls.Add(avatar);
            _cardPanel.Controls.Add(lblTitle);
            _cardPanel.Controls.Add(lblUserIcon);
            _cardPanel.Controls.Add(_txtUsername);
            _cardPanel.Controls.Add(lineUsername);
            _cardPanel.Controls.Add(lblPasswordIcon);
            _cardPanel.Controls.Add(_txtPassword);
            _cardPanel.Controls.Add(linePassword);
            _cardPanel.Controls.Add(_chkShowPassword);
            _cardPanel.Controls.Add(_btnLogin);
            _cardPanel.Controls.Add(_btnRegister);

            AcceptButton = _btnLogin;

            Resize += delegate { LayoutLoginCard(); };
            Shown += delegate
            {
                LayoutLoginCard();
                _txtUsername.Focus();
            };

            LayoutLoginCard();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(15, 22, 43));

            using (var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(15, 22, 43), Color.FromArgb(18, 25, 48), 0F))
            {
                g.FillRectangle(brush, ClientRectangle);
            }

            DrawTopLeftWave(g);
            DrawBottomWave(g);
            DrawRightBlob(g);
            DrawDecorDots(g);

            using (var logoBrush = new SolidBrush(Color.FromArgb(255, 184, 46)))
            using (var titleBrush = new SolidBrush(Color.White))
            using (var mutedBrush = new SolidBrush(Color.FromArgb(155, 166, 196)))
            using (var logoFont = new Font("Segoe UI", 42F, FontStyle.Bold))
            using (var titleFont = new Font("Segoe UI", 28F, FontStyle.Bold))
            using (var textFont = new Font("Segoe UI", 10F, FontStyle.Regular))
            {
                using (var logoPath = CreateRoundedPath(new Rectangle(154, 92, 88, 88), 18))
                using (var darkBrush = new SolidBrush(Color.FromArgb(18, 24, 44)))
                {
                    g.FillPath(logoBrush, logoPath);
                    g.DrawString("S", logoFont, darkBrush, 176, 105);
                }
                g.DrawString("SLAND", titleFont, titleBrush, 130, 210);
                g.DrawString("Cửa Hàng Đồ Nội Thất", textFont, mutedBrush, 132, 258);
            }
        }

        private void LayoutLoginCard()
        {
            _cardPanel.Location = new Point(
                Math.Max(500, ClientSize.Width - _cardPanel.Width - 44),
                Math.Max(24, (ClientSize.Height - _cardPanel.Height) / 2));
        }

        private void DrawTopLeftWave(Graphics g)
        {
            using (var path = new GraphicsPath())
            {
                path.AddBezier(
                    new Point(-40, 0),
                    new Point(95, -10),
                    new Point(245, 34),
                    new Point(215, 102));
                path.AddLine(215, 102, 0, 135);
                path.AddLine(0, 135, -40, 0);

                using (var brush = new LinearGradientBrush(
                    new Rectangle(-40, 0, 280, 150),
                    Color.FromArgb(22, 32, 62),
                    Color.FromArgb(13, 18, 38),
                    0F))
                {
                    g.FillPath(brush, path);
                }
            }

            using (var brush = new LinearGradientBrush(
                new Rectangle(-80, -30, 200, 120),
                Color.FromArgb(26, 40, 75),
                Color.FromArgb(13, 18, 38),
                45F))
            {
                g.FillEllipse(brush, -90, -34, 205, 122);
            }

            using (var dotBrush = new SolidBrush(Color.FromArgb(255, 184, 46)))
            {
                g.FillEllipse(dotBrush, 125, 18, 8, 8);
                g.FillEllipse(dotBrush, 138, 18, 8, 8);
                g.FillEllipse(dotBrush, 151, 18, 8, 8);
            }
        }

        private void DrawBottomWave(Graphics g)
        {
            using (var path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddBezier(
                    new Point(-20, ClientSize.Height - 95),
                    new Point(155, ClientSize.Height - 100),
                    new Point(260, ClientSize.Height - 135),
                    new Point(385, ClientSize.Height - 98));
                path.AddBezier(
                    new Point(385, ClientSize.Height - 98),
                    new Point(500, ClientSize.Height - 68),
                    new Point(655, ClientSize.Height - 30),
                    new Point(ClientSize.Width + 10, ClientSize.Height - 66));
                path.AddLine(ClientSize.Width + 10, ClientSize.Height + 10, -20, ClientSize.Height + 10);
                path.CloseFigure();

                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, ClientSize.Height - 150, ClientSize.Width, 160),
                    Color.FromArgb(18, 28, 56),
                    Color.FromArgb(13, 18, 38),
                    0F))
                {
                    g.FillPath(brush, path);
                }
            }

            using (var brush = new LinearGradientBrush(
                new Rectangle(250, ClientSize.Height - 130, 340, 180),
                Color.FromArgb(26, 39, 74),
                Color.FromArgb(13, 18, 38),
                0F))
            {
                g.FillEllipse(brush, 230, ClientSize.Height - 115, 330, 170);
            }
        }

        private void DrawRightBlob(Graphics g)
        {
            using (var brush = new LinearGradientBrush(
                new Rectangle(ClientSize.Width - 170, 170, 220, 220),
                Color.FromArgb(24, 36, 70),
                Color.FromArgb(13, 18, 38),
                45F))
            {
                g.FillEllipse(brush, ClientSize.Width - 135, 190, 215, 215);
            }
        }

        private void DrawDecorDots(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(42, 55, 96)))
            {
                for (var i = 0; i < 8; i++)
                {
                    g.FillEllipse(brush, ClientSize.Width - 170 + (i * 14), 22, 6, 6);
                }

                for (var i = 0; i < 6; i++)
                {
                    g.FillEllipse(brush, 24, ClientSize.Height - 176 + (i * 14), 6, 6);
                }

                for (var row = 0; row < 5; row++)
                {
                    for (var col = 0; col < 2; col++)
                    {
                        g.FillEllipse(
                            brush,
                            ClientSize.Width - 70 + (col * 12),
                            ClientSize.Height - 155 + (row * 14),
                            6,
                            6);
                    }
                }
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                var user = _authRepository.Login(_txtUsername.Text, _txtPassword.Text);
                SessionContext.Current.SetUser(user);
                Hide();
                using (var mainForm = new MainForm())
                {
                    mainForm.ShowDialog();
                }
                Show();
                _txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageHelper.Error(ex.Message);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (var registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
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

        private sealed class RoundedCardPanel : Panel
        {
            public RoundedCardPanel()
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
                using (var shadowPath = CreateRoundedPath(new Rectangle(6, 8, Width - 13, Height - 13), 24))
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

        private sealed class AvatarCircle : Control
        {
            public AvatarCircle()
            {
                DoubleBuffered = true;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);

                using (var brush = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(186, 211, 255),
                    Color.FromArgb(128, 174, 246),
                    90F))
                using (var borderPen = new Pen(Color.FromArgb(215, 228, 250)))
                {
                    e.Graphics.FillEllipse(brush, rect);
                    e.Graphics.DrawEllipse(borderPen, rect);
                }

                using (var wingBrush = new SolidBrush(Color.FromArgb(92, 124, 182)))
                using (var bodyBrush = new SolidBrush(Color.FromArgb(248, 248, 248)))
                using (var accentBrush = new SolidBrush(Color.FromArgb(221, 99, 92)))
                {
                    var centerX = Width / 2;
                    var centerY = Height / 2 - 4;

                    var leftWing = new[]
                    {
                        new Point(centerX - 6, centerY - 2),
                        new Point(centerX - 28, centerY - 18),
                        new Point(centerX - 18, centerY + 8),
                        new Point(centerX - 2, centerY + 3)
                    };

                    var rightWing = new[]
                    {
                        new Point(centerX + 4, centerY - 2),
                        new Point(centerX + 28, centerY - 18),
                        new Point(centerX + 16, centerY + 10),
                        new Point(centerX + 1, centerY + 3)
                    };

                    e.Graphics.FillPolygon(wingBrush, leftWing);
                    e.Graphics.FillPolygon(wingBrush, rightWing);
                    e.Graphics.FillEllipse(bodyBrush, centerX - 6, centerY - 18, 12, 12);
                    e.Graphics.FillRectangle(bodyBrush, centerX - 3, centerY - 8, 6, 20);
                    e.Graphics.FillRectangle(accentBrush, centerX - 2, centerY + 10, 4, 13);
                    e.Graphics.FillEllipse(accentBrush, centerX - 9, centerY - 21, 6, 6);
                }
            }
        }
    }
}
