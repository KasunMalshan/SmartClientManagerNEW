// ============================================================
// File: Forms/ImportExportForm.cs
// Purpose: Allows Admin users to save (export) and load (import)
//          client records in CSV or JSON format using AES-256
//          encryption (Task 6).
// ============================================================

using System.Drawing;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public class ImportExportForm : Form
    {
        private readonly ClientService _clientService;
        private readonly FileService _fileService;
        private readonly AuthenticationService _authService;

        private RadioButton rbJson = null!;
        private RadioButton rbCsv = null!;
        private TextBox txtEncryptionKey = null!;
        private CheckBox chkShowKey = null!;
        private Button btnExport = null!;
        private Button btnImport = null!;
        private Label lblStatus = null!;

        public event EventHandler? ClientsImported;

        public ImportExportForm(ClientService clientService, FileService fileService,
            AuthenticationService authService)
        {
            _clientService = clientService;
            _fileService   = fileService;
            _authService   = authService;
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "Import / Export Encrypted Client Files";
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            Font = new Font("Segoe UI", 10F);
            AutoScroll = true;

            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(28),
                AutoScroll = true
            };

            Label lblTitle = new Label
            {
                Text = "Encrypted File Management (AES-256)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 36,
                AutoEllipsis = true
            };

            Label lblInfo = new Label
            {
                Text = "All exported CSV and JSON files are encrypted using AES-256 before being written to disk. Plain-text export is disabled to protect client data.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Top,
                Height = 48
            };

            // ---- Format Selection ----
            GroupBox grpFormat = new GroupBox
            {
                Text = "1. Select File Format",
                Dock = DockStyle.Top,
                Height = 78,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 8, 12, 8)
            };

            rbJson = new RadioButton
            {
                Text = "JSON Format (.json)",
                AutoSize = true,
                Checked = true,
                Margin = new Padding(12, 8, 24, 8),
                Font = new Font("Segoe UI", 9.5F)
            };

            rbCsv = new RadioButton
            {
                Text = "CSV Format (.csv)",
                AutoSize = true,
                Margin = new Padding(12, 8, 24, 8),
                Font = new Font("Segoe UI", 9.5F)
            };

            FlowLayoutPanel formatFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            formatFlow.Controls.Add(rbJson);
            formatFlow.Controls.Add(rbCsv);
            grpFormat.Controls.Add(formatFlow);

            // ---- Encryption Key ----
            Label lblKey = new Label
            {
                Text = "2. Enter AES-256 Encryption / Decryption Key:",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            txtEncryptionKey = new TextBox
            {
                Dock = DockStyle.Fill,
                UseSystemPasswordChar = true,
                PlaceholderText = "Enter secret encryption key..."
            };

            chkShowKey = new CheckBox
            {
                Text = "Show key",
                Dock = DockStyle.Right,
                Width = 110,
                Font = new Font("Segoe UI", 9F)
            };
            chkShowKey.CheckedChanged += (s, e) =>
            {
                txtEncryptionKey.UseSystemPasswordChar = !chkShowKey.Checked;
            };

            // ---- Action Buttons ----
            btnExport = new Button
            {
                Text = "Save / Export Encrypted File",
                Size = new Size(280, 42),
                Margin = new Padding(0, 8, 12, 8),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            btnImport = new Button
            {
                Text = "Load / Import Encrypted File",
                Size = new Size(280, 42),
                Margin = new Padding(0, 8, 12, 8),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += BtnImport_Click;

            lblStatus = new Label
            {
                Text = "",
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            Panel keyRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36
            };
            keyRow.Controls.Add(txtEncryptionKey);
            keyRow.Controls.Add(chkShowKey);

            FlowLayoutPanel buttonFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 64,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            buttonFlow.Controls.Add(btnExport);
            buttonFlow.Controls.Add(btnImport);

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 12 };
            Panel spacer2 = new Panel { Dock = DockStyle.Top, Height = 8 };

            // Dock.Top controls are placed from the last one added.
            card.Controls.Add(lblStatus);
            card.Controls.Add(buttonFlow);
            card.Controls.Add(spacer2);
            card.Controls.Add(keyRow);
            card.Controls.Add(lblKey);
            card.Controls.Add(spacer);
            card.Controls.Add(grpFormat);
            card.Controls.Add(lblInfo);
            card.Controls.Add(lblTitle);

            Panel page = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            page.Controls.Add(card);
            Controls.Add(page);
        }

        private string GetDefaultDataFolder()
        {
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);
            return dataDir;
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (!_authService.CanSaveLoad())
            {
                MessageBox.Show("Access denied: only Admin users can export files.",
                    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string key = txtEncryptionKey.Text;
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Please enter an encryption key before exporting.",
                    "Missing Key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEncryptionKey.Focus();
                return;
            }

            bool isJson = rbJson.Checked;
            using SaveFileDialog dlg = new SaveFileDialog
            {
                InitialDirectory = GetDefaultDataFolder(),
                Filter = isJson ? "Encrypted JSON (*.json)|*.json" : "Encrypted CSV (*.csv)|*.csv",
                FileName = isJson ? "clients_encrypted.json" : "clients_encrypted.csv"
            };

            if (dlg.ShowDialog(FindForm() ?? this) != DialogResult.OK) return;

            List<Client> clients = _clientService.GetAllClients();
            var result = isJson
                ? _fileService.SaveJson(clients, dlg.FileName, key)
                : _fileService.SaveCsv(clients, dlg.FileName, key);

            lblStatus.Text = result.Message;
            lblStatus.ForeColor = result.Success
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(220, 38, 38);

            MessageBox.Show(result.Message,
                result.Success ? "Export Complete" : "Export Failed",
                MessageBoxButtons.OK,
                result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void BtnImport_Click(object? sender, EventArgs e)
        {
            if (!_authService.CanSaveLoad())
            {
                MessageBox.Show("Access denied: only Admin users can import files.",
                    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string key = txtEncryptionKey.Text;
            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Please enter the decryption key before importing.",
                    "Missing Key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEncryptionKey.Focus();
                return;
            }

            bool isJson = rbJson.Checked;
            using OpenFileDialog dlg = new OpenFileDialog
            {
                InitialDirectory = GetDefaultDataFolder(),
                Filter = isJson ? "Encrypted JSON (*.json)|*.json" : "Encrypted CSV (*.csv)|*.csv"
            };

            if (dlg.ShowDialog(FindForm() ?? this) != DialogResult.OK) return;

            var result = isJson
                ? _fileService.LoadJson(dlg.FileName, key)
                : _fileService.LoadCsv(dlg.FileName, key);

            if (result.Success)
            {
                var loadResult = _clientService.LoadClients(result.Clients);
                if (loadResult.Success)
                {
                    lblStatus.Text = $"{result.Message} {loadResult.Message}";
                    lblStatus.ForeColor = Color.FromArgb(22, 163, 74);

                    ClientsImported?.Invoke(this, EventArgs.Empty);

                    MessageBox.Show($"{result.Message}\n{loadResult.Message}",
                        "Import Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = loadResult.Message;
                    lblStatus.ForeColor = Color.FromArgb(220, 38, 38);

                    MessageBox.Show(loadResult.Message, "Import Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                lblStatus.Text = result.Message;
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);

                MessageBox.Show(result.Message, "Import Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
