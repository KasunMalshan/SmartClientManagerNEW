// ============================================================
// File: Helpers/PrintHelper.cs
// Purpose: Handles printing client records using PrintDocument
//          and PrintPreviewDialog (Task 4).
//          Supports both Ordered (sorted by Name) and
//          Unordered (original storage order) printing.
// ============================================================

using System.Drawing;
using System.Drawing.Printing;
using SmartClientManager.Models;

namespace SmartClientManager.Helpers
{
    public class PrintHelper
    {
        private List<Client> _clientsToPrint = new List<Client>();
        private string _reportTitle = "Client Records Report";
        private int _currentIndex = 0;
        private int _pageNumber = 1;

        // ---- Show PrintPreviewDialog for the given client list ----
        public void ShowPrintPreview(List<Client> clients, bool orderedByName, Form owner)
        {
            if (clients == null || clients.Count == 0)
            {
                MessageBox.Show("There are no client records to print.",
                    "Print Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _clientsToPrint = new List<Client>(clients);
            _reportTitle = orderedByName
                ? "Smart Client Manager – Client Records (Ordered by Name)"
                : "Smart Client Manager – Client Records (Unordered / Storage Order)";

            using PrintDocument printDoc = new PrintDocument();
            printDoc.DocumentName = "CRS Client Records";
            printDoc.DefaultPageSettings.Landscape = true;

            printDoc.BeginPrint += PrintDoc_BeginPrint;
            printDoc.PrintPage += PrintDoc_PrintPage;

            using PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = printDoc,
                WindowState = FormWindowState.Maximized,
                Text = _reportTitle
            };

            previewDialog.ShowDialog(owner);
        }

        // Save the same client report as a PDF file (Microsoft Print to PDF).
        public void ExportToPdf(List<Client> clients, bool orderedByName, Form owner, string? reportTitle = null)
        {
            if (clients == null || clients.Count == 0)
            {
                MessageBox.Show("There are no client records to convert to PDF.",
                    "Convert to PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? pdfPrinter = null;
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                if (printer.Contains("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase))
                {
                    pdfPrinter = printer;
                    break;
                }
            }

            if (pdfPrinter == null)
            {
                MessageBox.Show(
                    "Microsoft Print to PDF is not installed, so a PDF file cannot be created.",
                    "Convert to PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog saveDialog = new SaveFileDialog
            {
                Title = "Save client records as PDF",
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = orderedByName
                    ? "ClientRecords_Ordered.pdf"
                    : "ClientRecords.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                OverwritePrompt = true
            };

            if (saveDialog.ShowDialog(owner) != DialogResult.OK)
                return;

            _clientsToPrint = new List<Client>(clients);
            _reportTitle = reportTitle ?? (orderedByName
                ? "Smart Client Manager – Client Records (Ordered by Name)"
                : "Smart Client Manager – Client Records (Unordered / Storage Order)");

            try
            {
                if (File.Exists(saveDialog.FileName))
                    File.Delete(saveDialog.FileName);

                using PrintDocument printDoc = new PrintDocument();
                printDoc.DocumentName = "CRS Client Records";
                printDoc.PrinterSettings.PrinterName = pdfPrinter;
                printDoc.PrinterSettings.PrintToFile = true;
                printDoc.PrinterSettings.PrintFileName = saveDialog.FileName;
                printDoc.DefaultPageSettings.Landscape = true;
                printDoc.PrintController = new StandardPrintController();

                printDoc.BeginPrint += PrintDoc_BeginPrint;
                printDoc.PrintPage += PrintDoc_PrintPage;
                printDoc.Print();

                MessageBox.Show($"PDF saved:\n{saveDialog.FileName}",
                    "Convert to PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create the PDF file.\n{ex.Message}",
                    "Convert to PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Reset counters before printing or previewing begins
        private void PrintDoc_BeginPrint(object sender, PrintEventArgs e)
        {
            _currentIndex = 0;
            _pageNumber = 1;
        }

        // Draw one page of client records
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;

            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int width = e.MarginBounds.Width;
            int bottom = e.MarginBounds.Bottom;

            using Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            using Font subFont = new Font("Segoe UI", 9, FontStyle.Regular);
            using Font headerFont = new Font("Segoe UI", 9, FontStyle.Bold);
            using Font rowFont = new Font("Segoe UI", 9, FontStyle.Regular);

            int y = top;

            // Title & metadata
            g.DrawString(_reportTitle, titleFont, Brushes.Navy, left, y);
            y += 28;
            g.DrawString(
                $"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}   |   Total Clients: {_clientsToPrint.Count}   |   Page {_pageNumber}",
                subFont, Brushes.DimGray, left, y);
            y += 24;

            // Column positions (Landscape page width ~900px)
            int colId = left;
            int colName = left + 80;
            int colCategory = left + 230;
            int colPhone = left + 350;
            int colEmail = left + 470;
            int colAddress = left + 655;

            // Table header background
            int rowHeight = 24;
            g.FillRectangle(Brushes.LightSteelBlue, left, y, width, rowHeight);
            g.DrawRectangle(Pens.Gray, left, y, width, rowHeight);

            g.DrawString("ID", headerFont, Brushes.Black, colId + 4, y + 4);
            g.DrawString("Client Name", headerFont, Brushes.Black, colName + 4, y + 4);
            g.DrawString("Category", headerFont, Brushes.Black, colCategory + 4, y + 4);
            g.DrawString("Phone", headerFont, Brushes.Black, colPhone + 4, y + 4);
            g.DrawString("Email", headerFont, Brushes.Black, colEmail + 4, y + 4);
            g.DrawString("Address", headerFont, Brushes.Black, colAddress + 4, y + 4);

            y += rowHeight;

            // Draw client rows until page is full or list ends
            while (_currentIndex < _clientsToPrint.Count)
            {
                if (y + rowHeight > bottom)
                {
                    _pageNumber++;
                    e.HasMorePages = true;
                    return;
                }

                Client c = _clientsToPrint[_currentIndex];

                // Alternating row shading
                if (_currentIndex % 2 == 1)
                {
                    g.FillRectangle(Brushes.WhiteSmoke, left, y, width, rowHeight);
                }

                g.DrawRectangle(Pens.LightGray, left, y, width, rowHeight);

                g.DrawString(Truncate(c.ClientId, 10), rowFont, Brushes.Black, colId + 4, y + 4);
                g.DrawString(Truncate(c.Name, 22), rowFont, Brushes.Black, colName + 4, y + 4);
                g.DrawString(Truncate(c.Category, 16), rowFont, Brushes.Black, colCategory + 4, y + 4);
                g.DrawString(Truncate(c.Phone, 16), rowFont, Brushes.Black, colPhone + 4, y + 4);
                g.DrawString(Truncate(c.Email, 26), rowFont, Brushes.Black, colEmail + 4, y + 4);
                g.DrawString(Truncate(c.Address, 32), rowFont, Brushes.Black, colAddress + 4, y + 4);

                y += rowHeight;
                _currentIndex++;
            }

            e.HasMorePages = false;
        }

        private string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }
    }
}
