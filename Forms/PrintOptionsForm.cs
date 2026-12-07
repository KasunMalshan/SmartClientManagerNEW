// ============================================================
// File: Forms/PrintOptionsForm.cs
// Purpose: Option buttons for ordered print, unordered print,
//          or converting the client report to a PDF file.
// ============================================================

using System.Drawing;

namespace SmartClientManager.Forms
{
    public class PrintOptionsForm : Form
    {
        public enum PrintChoice
        {
            Ordered,
            Unordered,
            Pdf
        }

        private RadioButton rbOrdered = null!;
        private RadioButton rbUnordered = null!;
        private RadioButton rbPdf = null!;

        public PrintChoice Choice { get; private set; } = PrintChoice.Ordered;

        public PrintOptionsForm()
        {
            Text = "Print Client Records";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(440, 248);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            Label heading = new Label
            {
                Text = "Choose how to output the client records",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(24, 20),
                AutoSize = true
            };

            rbOrdered = new RadioButton
            {
                Text = "Ordered printing (A–Z by client name)",
                Location = new Point(28, 64),
                AutoSize = true,
                Checked = true
            };

            rbUnordered = new RadioButton
            {
                Text = "Unordered printing (storage order)",
                Location = new Point(28, 98),
                AutoSize = true
            };

            rbPdf = new RadioButton
            {
                Text = "Convert to PDF",
                Location = new Point(28, 132),
                AutoSize = true
            };

            Button btnOk = new Button
            {
                Text = "Continue",
                DialogResult = DialogResult.OK,
                Location = new Point(214, 188),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(322, 188),
                Size = new Size(94, 36),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                heading, rbOrdered, rbUnordered, rbPdf, btnOk, btnCancel
            });
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
            {
                if (rbPdf.Checked) Choice = PrintChoice.Pdf;
                else if (rbUnordered.Checked) Choice = PrintChoice.Unordered;
                else Choice = PrintChoice.Ordered;
            }

            base.OnFormClosing(e);
        }
    }
}
