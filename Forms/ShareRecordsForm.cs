// ============================================================
// File: Forms/ShareRecordsForm.cs
// Purpose: Embedded Share Records screen providing Print
//          preview and PDF export options for client records.
// ============================================================

using System.Drawing;
using SmartClientManager.Helpers;
using SmartClientManager.Models;
using SmartClientManager.Services;

namespace SmartClientManager.Forms
{
    public class ShareRecordsForm : Form
    {
        private readonly ClientService _clientService;
        private readonly AuthenticationService _authService;
        private readonly PrintHelper _printHelper = new PrintHelper();

        private Label lblRecordCount = null!;
        private RadioButton rbOrdered = null!;
        private RadioButton rbUnordered = null!;
        private Button btnPrint = null!;
        private Button btnPdf = null!;

        public ShareRecordsForm(ClientService clientService, AuthenticationService authService)
        {
            _clientService = clientService;
            _authService   = authService;
            BuildUI();
            RefreshData();
        }

        private void BuildUI()
        {
            Text = "Share Records";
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
                Text = "Share Client Records",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Top,
                Height = 36,
                AutoEllipsis = true
            };

            Label lblInfo = new Label
            {
                Text = "Print client records or save them as a PDF document.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Top,
                Height = 32
            };

            lblRecordCount = new Label
            {
                Text = "Available records: 0 client(s)",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                Dock = DockStyle.Top,
                Height = 30
            };

            // ---- Record Order Selection ----
            GroupBox grpOrder = new GroupBox
            {
                Text = "1. Select Record Order",
                Dock = DockStyle.Top,
                Height = 82,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Padding = new Padding(12, 8, 12, 8)
            };

            rbOrdered = new RadioButton
            {
                Text = "Ordered (A–Z by client name)",
                AutoSize = true,
                Checked = true,
                Margin = new Padding(12, 8, 24, 8),
                Font = new Font("Segoe UI", 9.5F)
            };

            rbUnordered = new RadioButton
            {
                Text = "Unordered (storage order)",
                AutoSize = true,
                Margin = new Padding(12, 8, 24, 8),
                Font = new Font("Segoe UI", 9.5F)
            };

            FlowLayoutPanel orderFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            orderFlow.Controls.Add(rbOrdered);
            orderFlow.Controls.Add(rbUnordered);
            grpOrder.Controls.Add(orderFlow);

            // ---- Output Options ----
            Label lblActions = new Label
            {
                Text = "2. Choose Output Option:",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            btnPrint = MakeActionButton("Print", Color.FromArgb(37, 99, 235));
            btnPrint.Click += (s, e) => ExportRecords(asPdf: false);

            btnPdf = MakeActionButton("PDF", Color.FromArgb(185, 28, 28));
            btnPdf.Click += (s, e) => ExportRecords(asPdf: true);

            FlowLayoutPanel buttonFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 64,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            buttonFlow.Controls.Add(btnPrint);
            buttonFlow.Controls.Add(btnPdf);

            Panel spacer1 = new Panel { Dock = DockStyle.Top, Height = 12 };
            Panel spacer2 = new Panel { Dock = DockStyle.Top, Height = 16 };

            // Dock.Top controls are placed from the last one added.
            card.Controls.Add(buttonFlow);
            card.Controls.Add(lblActions);
            card.Controls.Add(spacer2);
            card.Controls.Add(grpOrder);
            card.Controls.Add(spacer1);
            card.Controls.Add(lblRecordCount);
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

        private Button MakeActionButton(string text, Color backColor)
        {
            Button button = new Button
            {
                Text = text,
                Size = new Size(180, 44),
                Margin = new Padding(0, 8, 14, 8),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        public void RefreshData()
        {
            lblRecordCount.Text = $"Available records: {_clientService.Count} client(s)";
        }

        private void ExportRecords(bool asPdf)
        {
            if (!_authService.CanPrintRecords())
            {
                MessageBox.Show("Access denied: you do not have permission to share or print records.",
                    "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool ordered = rbOrdered.Checked;
            List<Client> clients = ordered
                ? _clientService.GetClientsSortedByName()
                : _clientService.GetAllClients();

            Form owner = FindForm() ?? this;
            if (asPdf)
                _printHelper.ExportToPdf(clients, ordered, owner);
            else
                _printHelper.ShowPrintPreview(clients, ordered, owner);
        }
    }
}
