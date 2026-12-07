// ============================================================
// File: Forms/DashboardForm.cs
// Purpose: Main application window with modern sidebar navigation,
//          role-based menu access, dashboard overview cards, and
//          embedded management/search/import-export screens.
// ============================================================

using System.Drawing;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public class DashboardForm : Form
    {
        private readonly AuthenticationService _authService;
        private readonly ClientService _clientService;
        private readonly FileService _fileService;

        public bool LoggedOut { get; private set; }

        private Panel sidebarPanel = null!;
        private Panel contentPanel = null!;
        private Label lblPageTitle = null!;
        private Label lblTotalClients = null!;
        private Label lblCategorySummary = null!;
        private Label lblDbStatus = null!;
        private Button btnSyncDb = null!;

        private Button btnNavDashboard = null!;
        private Button btnNavRegister = null!;
        private Button btnNavClients = null!;
        private Button btnNavShare = null!;
        private Button btnNavImportExport = null!;
        private Button btnLogout = null!;

        private Panel homeViewPanel = null!;
        private FlowLayoutPanel homeFlow = null!;
        private Panel cardTotal = null!;
        private Panel cardRole = null!;
        private Panel cardCategories = null!;
        private ClientListForm? clientListView;
        private ShareRecordsForm? shareRecordsView;
        private ImportExportForm? importExportView;

        public DashboardForm(AuthenticationService authService,
            ClientService clientService, FileService fileService)
        {
            _authService   = authService;
            _clientService = clientService;
            _fileService   = fileService;

            BuildUI();
            ShowDashboardHome();
        }

        private void BuildUI()
        {
            Text = "Smart Client Manager (CRS)";
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 10F);
            ScreenFit.PrepareMainWindow(this);

            // ---- Sidebar ----
            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label lblBrand = new Label
            {
                Text = "Smart Client\nManager",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 22),
                Size = new Size(195, 56)
            };

            string userInfo = _authService.CurrentUser != null
                ? $"{_authService.CurrentUser.Username} ({_authService.CurrentUser.Role})"
                : "Guest";

            Label lblUserBadge = new Label
            {
                Text = $"Signed in as:\n{userInfo}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(22, 86),
                Size = new Size(195, 42)
            };

            btnNavDashboard = MakeNavButton("Dashboard");
            btnNavDashboard.Click += (s, e) => ShowDashboardHome();

            btnNavRegister = MakeNavButton("Register Client");
            btnNavRegister.Click += BtnNavRegister_Click;

            btnNavClients = MakeNavButton("Manage Clients");
            btnNavClients.Click += (s, e) => ShowClientListView();

            btnNavShare = MakeNavButton("Share Records");
            btnNavShare.Click += (s, e) => ShowShareRecordsView();

            btnNavImportExport = MakeNavButton("Import / Export");
            btnNavImportExport.Click += (s, e) => ShowImportExportView();

            // Enforce role visibility/availability on navigation
            if (!_authService.CanSaveLoad())
            {
                btnNavImportExport.Enabled = false;
                btnNavImportExport.Text = "Import / Export (Admin)";
                btnNavImportExport.ForeColor = Color.FromArgb(100, 116, 139);
            }

            btnLogout = new Button
            {
                Text = "Logout",
                Dock = DockStyle.Bottom,
                Height = 48,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(248, 113, 113),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) =>
            {
                _authService.Logout();
                LoggedOut = true;
                Close();
            };

            Panel navHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 8, 12, 8)
            };
            // Last added Dock.Top control is placed at the top.
            navHost.Controls.Add(btnNavImportExport);
            navHost.Controls.Add(btnNavShare);
            navHost.Controls.Add(btnNavClients);
            navHost.Controls.Add(btnNavRegister);
            navHost.Controls.Add(btnNavDashboard);

            Panel brandHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 140,
                BackColor = Color.FromArgb(30, 41, 59)
            };
            brandHost.Controls.Add(lblUserBadge);
            brandHost.Controls.Add(lblBrand);

            sidebarPanel.Controls.Add(navHost);
            sidebarPanel.Controls.Add(brandHost);
            sidebarPanel.Controls.Add(btnLogout);

            // ---- Top Bar ----
            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White,
                Padding = new Padding(24, 14, 24, 10)
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 8, 0),
                AutoEllipsis = true
            };

            lblDbStatus = new Label
            {
                Text = "MySQL: Checking...",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Right,
                Width = 280,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true
            };

            btnSyncDb = new Button
            {
                Text = "Sync MySQL",
                Dock = DockStyle.Right,
                Width = 118,
                Margin = new Padding(12, 14, 16, 14),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSyncDb.FlatAppearance.BorderSize = 0;
            btnSyncDb.Click += BtnSyncDb_Click;

            topBar.Padding = new Padding(0, 14, 16, 14);
            topBar.Controls.Add(lblPageTitle);
            topBar.Controls.Add(lblDbStatus);
            topBar.Controls.Add(btnSyncDb);

            // ---- Main Content Area ----
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            BuildHomeView();

            Controls.Add(contentPanel);
            Controls.Add(topBar);
            Controls.Add(sidebarPanel);

            Resize += (_, _) => AdjustChromeForWidth();
            AdjustChromeForWidth();
        }

        private void AdjustChromeForWidth()
        {
            bool compact = ClientSize.Width < 980;
            sidebarPanel.Width = compact ? 188 : 235;
            lblDbStatus.Width = compact ? 150 : 280;
        }

        private Button MakeNavButton(string text)
        {
            Button btn = new Button
            {
                Text = "   " + text,
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void HighlightNavButton(Button active)
        {
            Button[] all = { btnNavDashboard, btnNavRegister, btnNavClients, btnNavShare, btnNavImportExport };
            foreach (Button b in all)
            {
                b.BackColor = (b == active)
                    ? Color.FromArgb(37, 99, 235)
                    : Color.FromArgb(30, 41, 59);
            }
        }

        private void BuildHomeView()
        {
            homeViewPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                AutoScroll = true
            };

            homeFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(4)
            };
            homeFlow.SizeChanged += (_, _) => ResizeHomeCards();

            cardTotal = MakeCard(150);
            Label lblTotalHeading = new Label
            {
                Text = "TOTAL REGISTERED CLIENTS",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(20, 20),
                AutoSize = true
            };
            lblTotalClients = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 32F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Location = new Point(18, 52),
                AutoSize = true
            };
            cardTotal.Controls.Add(lblTotalHeading);
            cardTotal.Controls.Add(lblTotalClients);

            cardRole = MakeCard(150);
            Label lblRoleHeading = new Label
            {
                Text = "CURRENT USER PERMISSIONS",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(20, 16, 12, 0)
            };
            Label lblRoleInfo = new Label
            {
                Text = _authService.CurrentUser?.GetRoleDescription() ?? "Not logged in",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 8, 16, 12)
            };
            cardRole.Controls.Add(lblRoleInfo);
            cardRole.Controls.Add(lblRoleHeading);

            cardCategories = MakeCard(220);
            Label lblCatHeading = new Label
            {
                Text = "CLIENTS BY PRODUCT CATEGORY",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(20, 16, 12, 0)
            };
            lblCategorySummary = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(51, 65, 85),
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 8, 16, 12)
            };
            cardCategories.Controls.Add(lblCategorySummary);
            cardCategories.Controls.Add(lblCatHeading);

            Button btnQuickAdd = new Button
            {
                Text = "+ Register New Client",
                Size = new Size(210, 44),
                Margin = new Padding(8, 8, 8, 8),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnQuickAdd.FlatAppearance.BorderSize = 0;
            btnQuickAdd.Click += BtnNavRegister_Click;

            Button btnQuickManage = new Button
            {
                Text = "Manage Clients",
                Size = new Size(220, 44),
                Margin = new Padding(8, 8, 8, 8),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnQuickManage.FlatAppearance.BorderSize = 0;
            btnQuickManage.Click += (s, e) => ShowClientListView();

            homeFlow.Controls.Add(cardTotal);
            homeFlow.Controls.Add(cardRole);
            homeFlow.Controls.Add(cardCategories);
            homeFlow.Controls.Add(btnQuickAdd);
            homeFlow.Controls.Add(btnQuickManage);
            homeViewPanel.Controls.Add(homeFlow);
        }

        private void ResizeHomeCards()
        {
            if (homeFlow == null || cardTotal == null) return;

            int inner = Math.Max(260, homeFlow.ClientSize.Width - homeFlow.Padding.Horizontal);
            int cardMargin = 16;
            bool stack = inner < 760;
            int totalWidth = stack ? inner - cardMargin : (int)((inner - cardMargin * 2) * 0.34);
            int roleWidth = stack ? inner - cardMargin : inner - cardMargin * 2 - totalWidth;
            int categoryWidth = inner - cardMargin;

            if (cardTotal.Width != totalWidth) cardTotal.Width = Math.Max(220, totalWidth);
            if (cardRole.Width != roleWidth) cardRole.Width = Math.Max(220, roleWidth);
            if (cardCategories.Width != categoryWidth) cardCategories.Width = Math.Max(220, categoryWidth);
        }

        private Panel MakeCard(int height)
        {
            return new Panel
            {
                Height = height,
                Margin = new Padding(8),
                BackColor = Color.White
            };
        }

        private void RefreshHomeStats()
        {
            UpdateDbStatusBadge();
            lblTotalClients.Text = _clientService.Count.ToString();

            var lines = new List<string>();
            foreach (string cat in Client.ProductCategories)
            {
                int count = _clientService.SearchByCategory(cat).Count;
                lines.Add($"• {cat,-18}: {count} client(s)");
            }
            lblCategorySummary.Text = string.Join(Environment.NewLine, lines);
        }

        private void UpdateDbStatusBadge()
        {
            if (_clientService.IsDatabaseConnected)
            {
                lblDbStatus.Text = "MySQL: Connected (smart_client_manager)";
                lblDbStatus.ForeColor = Color.FromArgb(22, 163, 74);
            }
            else
            {
                lblDbStatus.Text = "MySQL: Offline (In-Memory Mode)";
                lblDbStatus.ForeColor = Color.FromArgb(220, 38, 38);
            }
        }

        private void BtnSyncDb_Click(object? sender, EventArgs e)
        {
            var result = _clientService.SyncFromDatabase();
            RefreshHomeStats();
            clientListView?.RefreshData();
            shareRecordsView?.RefreshData();

            MessageBox.Show(result.Message,
                result.Success ? "MySQL Synced" : "MySQL Connection Failed",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void ShowDashboardHome()
        {
            lblPageTitle.Text = "Dashboard Overview";
            HighlightNavButton(btnNavDashboard);
            RefreshHomeStats();

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(homeViewPanel);
        }

        private void BtnNavRegister_Click(object? sender, EventArgs e)
        {
            using ClientForm form = new ClientForm(_clientService);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                RefreshHomeStats();
                clientListView?.RefreshData();
                shareRecordsView?.RefreshData();
            }
        }

        private void ShowClientListView()
        {
            lblPageTitle.Text = "Manage Clients";
            HighlightNavButton(btnNavClients);

            if (clientListView == null)
            {
                clientListView = new ClientListForm(_clientService, _authService)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                clientListView.ClientsChanged += (s, e) =>
                {
                    RefreshHomeStats();
                    shareRecordsView?.RefreshData();
                };
            }

            clientListView.ApplyRolePermissions();
            clientListView.RefreshData();

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(clientListView);
            clientListView.Show();
        }

        private void ShowImportExportView()
        {
            if (!_authService.CanSaveLoad())
            {
                MessageBox.Show("Access denied: only Admin users can import or export files.",
                    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblPageTitle.Text = "Import / Export Encrypted Data";
            HighlightNavButton(btnNavImportExport);

            if (importExportView == null)
            {
                importExportView = new ImportExportForm(_clientService, _fileService, _authService)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
                importExportView.ClientsImported += (s, e) =>
                {
                    RefreshHomeStats();
                    clientListView?.RefreshData();
                    shareRecordsView?.RefreshData();
                };
            }

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(importExportView);
            importExportView.Show();
        }

        private void ShowShareRecordsView()
        {
            if (!_authService.CanPrintRecords())
            {
                MessageBox.Show("Access denied: you do not have permission to share or print records.",
                    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lblPageTitle.Text = "Share Records";
            HighlightNavButton(btnNavShare);

            if (shareRecordsView == null)
            {
                shareRecordsView = new ShareRecordsForm(_clientService, _authService)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    Dock = DockStyle.Fill
                };
            }

            shareRecordsView.RefreshData();

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(shareRecordsView);
            shareRecordsView.Show();
        }
    }
}
