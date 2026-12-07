// ============================================================
// File: Forms/ClientForm.cs
// Purpose: Allows adding a new client or updating an existing
//          client record with full input validation (Task 1).
// ============================================================

using System.Drawing;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public class ClientForm : Form
    {
        private readonly ClientService _clientService;
        private readonly Client? _editingClient; // null = Add Mode, non-null = Edit Mode

        private TextBox txtClientId = null!;
        private Button btnGenerateId = null!;
        private TextBox txtName = null!;
        private TextBox txtAddress = null!;
        private TextBox txtPhone = null!;
        private TextBox txtEmail = null!;
        private ComboBox cmbCategory = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        // Constructor for Add Mode
        public ClientForm(ClientService clientService) : this(clientService, null)
        {
        }

        // Constructor for Edit Mode (pass existing Client)
        public ClientForm(ClientService clientService, Client? clientToEdit)
        {
            _clientService = clientService;
            _editingClient = clientToEdit;
            BuildUI();
            PopulateFields();
        }

        private void BuildUI()
        {
            bool isEdit = _editingClient != null;

            Text = isEdit ? "Update Client Record" : "Register New Client";
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 10F);
            ScreenFit.FitDialog(this, 560, 540, 440, 460);

            // ---- Header ----
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            Label lblHeader = new Label
            {
                Text = isEdit ? "Update Client Details" : "New Client Registration",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 18)
            };
            header.Controls.Add(lblHeader);
            Controls.Add(header);

            int labelX = 28;
            int inputX = 160;
            int inputW = 315;
            int y = 88;
            int step = 50;

            // ---- Client ID + Auto-Generate button ----
            Controls.Add(MakeLabel("Client ID:", labelX, y));
            txtClientId = new TextBox
            {
                Location = new Point(inputX, y),
                Size = new Size(isEdit ? inputW : 205, 28),
                ReadOnly = isEdit
            };
            Controls.Add(txtClientId);

            if (!isEdit)
            {
                btnGenerateId = new Button
                {
                    Text = "Auto ID",
                    Location = new Point(inputX + 215, y - 1),
                    Size = new Size(100, 30),
                    BackColor = Color.FromArgb(226, 232, 240),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnGenerateId.FlatAppearance.BorderSize = 0;
                btnGenerateId.Click += (s, e) =>
                {
                    txtClientId.Text = _clientService.GenerateNextClientId();
                };
                Controls.Add(btnGenerateId);
            }

            // ---- Name ----
            y += step;
            Controls.Add(MakeLabel("Full Name:", labelX, y));
            txtName = new TextBox { Location = new Point(inputX, y), Size = new Size(inputW, 28) };
            Controls.Add(txtName);

            // ---- Address ----
            y += step;
            Controls.Add(MakeLabel("Address:", labelX, y));
            txtAddress = new TextBox { Location = new Point(inputX, y), Size = new Size(inputW, 28) };
            Controls.Add(txtAddress);

            // ---- Phone ----
            y += step;
            Controls.Add(MakeLabel("Phone Number:", labelX, y));
            txtPhone = new TextBox { Location = new Point(inputX, y), Size = new Size(inputW, 28) };
            Controls.Add(txtPhone);

            // ---- Email ----
            y += step;
            Controls.Add(MakeLabel("Email Address:", labelX, y));
            txtEmail = new TextBox { Location = new Point(inputX, y), Size = new Size(inputW, 28) };
            Controls.Add(txtEmail);

            // ---- Product Category ----
            y += step;
            Controls.Add(MakeLabel("Category:", labelX, y));
            cmbCategory = new ComboBox
            {
                Location = new Point(inputX, y),
                Size = new Size(inputW, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.AddRange(Client.ProductCategories);
            Controls.Add(cmbCategory);

            // ---- Action Buttons ----
            y += 65;
            btnSave = new Button
            {
                Text = isEdit ? "Update Client" : "Register Client",
                Location = new Point(inputX, y),
                Size = new Size(185, 40),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(inputX + 198, y),
                Size = new Size(117, 40),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            AnchorStyles stretch = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Anchor = stretch;
            txtAddress.Anchor = stretch;
            txtPhone.Anchor = stretch;
            txtEmail.Anchor = stretch;
            cmbCategory.Anchor = stretch;
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            if (isEdit)
                txtClientId.Anchor = stretch;
            else
                btnGenerateId.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };
        }

        private void PopulateFields()
        {
            if (_editingClient != null)
            {
                txtClientId.Text = _editingClient.ClientId;
                txtName.Text     = _editingClient.Name;
                txtAddress.Text  = _editingClient.Address;
                txtPhone.Text    = _editingClient.Phone;
                txtEmail.Text    = _editingClient.Email;
                cmbCategory.SelectedItem = _editingClient.Category;
            }
            else
            {
                txtClientId.Text = _clientService.GenerateNextClientId();
                if (cmbCategory.Items.Count > 0)
                    cmbCategory.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string clientId = txtClientId.Text.Trim().ToUpper();
            string name     = txtName.Text.Trim();
            string address  = txtAddress.Text.Trim();
            string phone    = txtPhone.Text.Trim();
            string email    = txtEmail.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString() ?? string.Empty;

            // Validate inputs using ValidationHelper
            List<string> errors = ValidationHelper.ValidateClient(
                clientId, name, address, phone, email, category);

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, errors),
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Client client = new Client(clientId, name, address, phone, email, category);

            // Call service layer (which also checks role permissions and uniqueness)
            var result = _editingClient == null
                ? _clientService.AddClient(client)
                : _clientService.UpdateClient(client);

            if (result.Success)
            {
                MessageBox.Show(result.Message, "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Operation Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
