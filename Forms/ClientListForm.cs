// ============================================================
// File: Forms/ClientListForm.cs
// Purpose: Client Management and Search screen.
//          Tasks 2, 3 – Search by ID / Partial Name / Category,
//          and Admin-only Update & Delete with confirmation.
// ============================================================

using System.Drawing;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public class ClientListForm : Form
    {
        private readonly ClientService _clientService;
        private readonly AuthenticationService _authService;

        private ComboBox cmbSearchType = null!;
        private TextBox txtSearchTerm = null!;
        private ComboBox cmbCategoryFilter = null!;
        private Button btnSearch = null!;
        private Button btnShowAll = null!;

        private DataGridView dgvClients = null!;
        private Label lblCount = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Panel searchPanel = null!;
        private FlowLayoutPanel searchFlow = null!;
        private Panel actionPanel = null!;

        public event EventHandler? ClientsChanged;

        public ClientListForm(ClientService clientService, AuthenticationService authService)
        {
            _clientService = clientService;
            _authService   = authService;
            BuildUI();
            ApplyRolePermissions();
            RefreshGrid(_clientService.GetAllClients());
        }

        private void BuildUI()
        {
            Text = "Manage Clients";
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 9.5F);

            // ---- Top Search Bar Panel ----
            searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Color.White
            };

            Label lblSection = new Label
            {
                Text = "Search & Filter Clients",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(16, 10, 16, 0)
            };

            Label lblBy = new Label
            {
                Text = "Search By:",
                AutoSize = true,
                Margin = new Padding(4, 10, 8, 6),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            cmbSearchType = new ComboBox
            {
                Size = new Size(170, 28),
                Margin = new Padding(0, 6, 8, 6),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSearchType.Items.AddRange(new object[]
            {
                "Client Name (Partial)",
                "Client ID (Exact)",
                "Product Category"
            });
            cmbSearchType.SelectedIndex = 0;
            cmbSearchType.SelectedIndexChanged += CmbSearchType_SelectedIndexChanged;

            txtSearchTerm = new TextBox
            {
                Size = new Size(220, 28),
                Margin = new Padding(0, 6, 8, 6),
                PlaceholderText = "Enter name or ID..."
            };

            cmbCategoryFilter = new ComboBox
            {
                Size = new Size(220, 28),
                Margin = new Padding(0, 6, 8, 6),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Visible = false
            };
            cmbCategoryFilter.Items.AddRange(Client.ProductCategories);
            if (cmbCategoryFilter.Items.Count > 0) cmbCategoryFilter.SelectedIndex = 0;

            btnSearch = MakeButton("Search", new Size(95, 32), Color.FromArgb(37, 99, 235), Color.White);
            btnSearch.Click += BtnSearch_Click;

            btnShowAll = MakeButton("Show All", new Size(95, 32), Color.FromArgb(226, 232, 240), Color.FromArgb(30, 41, 59));
            btnShowAll.Click += (s, e) =>
            {
                txtSearchTerm.Clear();
                RefreshGrid(_clientService.GetAllClients());
            };

            lblCount = new Label
            {
                Text = "Showing 0 client(s)",
                AutoSize = true,
                Margin = new Padding(4, 10, 8, 6),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            searchFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(16, 0, 16, 8)
            };
            searchFlow.Controls.AddRange(new Control[]
            {
                lblBy, cmbSearchType, txtSearchTerm,
                cmbCategoryFilter, btnSearch, btnShowAll, lblCount
            });
            searchFlow.SizeChanged += (_, _) => FitBarHeight(searchPanel, searchFlow, 36);
            searchPanel.Controls.Add(searchFlow);
            searchPanel.Controls.Add(lblSection);

            // ---- Bottom Action Bar ----
            actionPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White
            };

            FlowLayoutPanel actionFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(12, 6, 12, 6)
            };

            btnAdd = MakeButton("+ Add Client", new Size(125, 36), Color.FromArgb(22, 163, 74), Color.White);
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = MakeButton("Update Selected", new Size(140, 36), Color.FromArgb(37, 99, 235), Color.White);
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = MakeButton("Delete Selected", new Size(140, 36), Color.FromArgb(220, 38, 38), Color.White);
            btnDelete.Click += BtnDelete_Click;

            actionFlow.Controls.AddRange(new Control[]
            {
                btnAdd, btnUpdate, btnDelete
            });
            actionFlow.SizeChanged += (_, _) => FitBarHeight(actionPanel, actionFlow, 0);
            actionPanel.Controls.Add(actionFlow);

            // ---- DataGridView ----
            dgvClients = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ScrollBars = ScrollBars.Both,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };

            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvClients.ColumnHeadersHeight = 36;
            dgvClients.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvClients.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dgvClients.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvClients.RowTemplate.Height = 30;

            Panel gridContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 10, 16, 10)
            };
            gridContainer.Controls.Add(dgvClients);

            Controls.Add(gridContainer);
            Controls.Add(searchPanel);
            Controls.Add(actionPanel);
        }

        private Button MakeButton(string text, Size size, Color back, Color fore)
        {
            Button btn = new Button
            {
                Text = text,
                Size = size,
                Margin = new Padding(0, 4, 8, 4),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void FitBarHeight(Panel bar, FlowLayoutPanel flow, int reservedTop)
        {
            int bottom = 0;
            foreach (Control control in flow.Controls)
            {
                if (!control.Visible) continue;
                bottom = Math.Max(bottom, control.Bottom);
            }

            int desired = reservedTop + bottom + flow.Padding.Bottom;
            if (desired < reservedTop + 44) desired = reservedTop + 44;
            if (bar.Height != desired)
                bar.Height = desired;
        }

        // Disable Update/Delete in UI for Staff (also enforced in ClientService)
        public void ApplyRolePermissions()
        {
            btnAdd.Enabled    = _authService.CanAddClient();
            btnUpdate.Enabled = _authService.CanUpdateClient();
            btnDelete.Enabled = _authService.CanDeleteClient();

            if (!btnUpdate.Enabled) btnUpdate.BackColor = Color.FromArgb(148, 163, 184);
            if (!btnDelete.Enabled) btnDelete.BackColor = Color.FromArgb(148, 163, 184);
        }

        public void RefreshData()
        {
            RefreshGrid(_clientService.GetAllClients());
        }

        private void RefreshGrid(List<Client> clients)
        {
            // Temporarily disable Fill mode while setting MinimumWidth so DataGridView
            // does not trigger uninitialized fill-column thickness logic before handle creation.
            dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            try
            {
                dgvClients.DataSource = null;
                dgvClients.DataSource = clients;

                DataGridViewColumn? registeredColumn = dgvClients.Columns["RegisteredDate"];
                if (registeredColumn != null)
                    registeredColumn.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

                SetColumnFloor("ClientId", 90);
                SetColumnFloor("Name", 140);
                SetColumnFloor("Address", 160);
                SetColumnFloor("Phone", 120);
                SetColumnFloor("Email", 160);
                SetColumnFloor("Category", 110);
                SetColumnFloor("RegisteredDate", 140);
            }
            finally
            {
                dgvClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            lblCount.Text = $"Showing {clients.Count} client(s)";
        }

        private void CmbSearchType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool isCategory = cmbSearchType.SelectedIndex == 2;
            txtSearchTerm.Visible     = !isCategory;
            cmbCategoryFilter.Visible = isCategory;
            searchFlow.PerformLayout();
            FitBarHeight(searchPanel, searchFlow, 36);
        }

        private void SetColumnFloor(string columnName, int minimumWidth)
        {
            DataGridViewColumn? column = dgvClients.Columns[columnName];
            if (column == null) return;
            column.MinimumWidth = minimumWidth;
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            List<Client> results = new List<Client>();

            if (cmbSearchType.SelectedIndex == 0)
            {
                // Partial name search
                results = _clientService.SearchByName(txtSearchTerm.Text);
            }
            else if (cmbSearchType.SelectedIndex == 1)
            {
                // Exact ID search
                Client? found = _clientService.FindById(txtSearchTerm.Text);
                if (found != null) results.Add(found);
            }
            else
            {
                // Category search
                string category = cmbCategoryFilter.SelectedItem?.ToString() ?? "";
                results = _clientService.SearchByCategory(category);
            }

            RefreshGrid(results);
        }

        private Client? GetSelectedClient()
        {
            if (dgvClients.SelectedRows.Count == 0) return null;
            return dgvClients.SelectedRows[0].DataBoundItem as Client;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using ClientForm form = new ClientForm(_clientService);
            if (form.ShowDialog(FindForm() ?? this) == DialogResult.OK)
            {
                RefreshData();
                ClientsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!_authService.CanUpdateClient())
            {
                MessageBox.Show("Access denied: only Admin users can update clients.",
                    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Client? selected = GetSelectedClient();
            if (selected == null)
            {
                MessageBox.Show("Please select a client row to update.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using ClientForm form = new ClientForm(_clientService, selected);
            if (form.ShowDialog(FindForm() ?? this) == DialogResult.OK)
            {
                RefreshData();
                ClientsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            Client? selected = GetSelectedClient();
            if (selected == null)
            {
                MessageBox.Show("Please select a client row to delete.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Show confirmation before deletion (Task 3)
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete client '{selected.Name}' ({selected.ClientId})?\nThis action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var result = _clientService.DeleteClient(selected.ClientId);
            if (result.Success)
            {
                MessageBox.Show(result.Message, "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshData();
                ClientsChanged?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(result.Message, "Delete Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
