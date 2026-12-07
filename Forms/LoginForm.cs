// ============================================================
// File: Forms/LoginForm.cs
// Purpose: Authenticates Admin and Staff users before entering
//          the Smart Client Manager dashboard (Task 5).
// ============================================================

using System.Drawing;
using SmartClientManager.Helpers;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public class LoginForm : Form
    {
        private readonly AuthenticationService _authService;

        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private Button btnExit = null!;
        private Label lblError = null!;

        public LoginForm(AuthenticationService authService)
        {
            _authService = authService;
            BuildUI();
        }

        private void BuildUI()
        {
            // ---- Form Properties ----
            Text = "Smart Client Manager – Login";
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(380, 360);
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 10F);
            ScreenFit.FitDialog(this, 480, 440, 380, 360);

            // ---- Top Banner ----
            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label lblTitle = new Label
            {
                Text = "Smart Client Manager",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(28, 18)
            };

            Label lblSubtitle = new Label
            {
                Text = "Client Registration System (CRS) – Sign In",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(30, 52)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);
            Controls.Add(headerPanel);

            // ---- Input Fields ----
            Label lblUsername = new Label
            {
                Text = "Username",
                Location = new Point(35, 118),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtUsername = new TextBox
            {
                Location = new Point(35, 143),
                Size = new Size(375, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            Label lblPassword = new Label
            {
                Text = "Password",
                Location = new Point(35, 185),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtPassword = new TextBox
            {
                Location = new Point(35, 210),
                Size = new Size(375, 28),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseSystemPasswordChar = true
            };

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                Location = new Point(35, 246),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(71, 85, 105)
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            lblError = new Label
            {
                Text = "",
                Location = new Point(35, 274),
                Size = new Size(375, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(220, 38, 38),
                Font = new Font("Segoe UI", 9F)
            };

            // ---- Buttons ----
            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(35, 304),
                Size = new Size(255, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            btnExit = new Button
            {
                Text = "Exit",
                Location = new Point(300, 304),
                Size = new Size(110, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            // Hint label for default credentials (helpful during demo/testing)
            Label lblHint = new Label
            {
                Text = "Demo accounts:  admin / admin123   |   staff / staff123",
                Location = new Point(35, 353),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139)
            };

            Controls.AddRange(new Control[]
            {
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                chkShowPassword, lblError,
                btnLogin, btnExit, lblHint
            });

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter both username and password.";
                return;
            }

            if (_authService.Login(username, password))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblError.Text = "Invalid username or password. Please try again.";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
