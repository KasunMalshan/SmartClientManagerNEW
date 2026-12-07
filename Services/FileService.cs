// ============================================================
// File: Services/FileService.cs
// Purpose: Saves and loads client data in CSV or JSON format.
//          All files are AES-256 encrypted (Task 6) and protected
//          by Admin-only permission checks (Task 5).
// OOP Concept: Abstraction – callers use SaveCsv/SaveJson and
//              LoadCsv/LoadJson without handling crypto/parsing.
// ============================================================

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    public class FileService
    {
        private readonly EncryptionService _encryption;
        private readonly AuthenticationService _authService;

        private const string CsvHeader = "ClientId,Name,Address,Phone,Email,Category,RegisteredDate";

        public FileService(EncryptionService encryption, AuthenticationService authService)
        {
            _encryption  = encryption;
            _authService = authService;
        }

        // ==============================================================
        //  SAVE (Encrypted CSV / Encrypted JSON)
        // ==============================================================

        public (bool Success, string Message) SaveCsv(List<Client> clients,
            string filePath, string password)
        {
            if (!_authService.CanSaveLoad())
                return (false, "Access denied: only Admin users can save files.");

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Please enter an encryption key/password.");

            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(CsvHeader);

                foreach (Client c in clients)
                {
                    sb.AppendLine(
                        $"\"{EscapeCsv(c.ClientId)}\"," +
                        $"\"{EscapeCsv(c.Name)}\"," +
                        $"\"{EscapeCsv(c.Address)}\"," +
                        $"\"{EscapeCsv(c.Phone)}\"," +
                        $"\"{EscapeCsv(c.Email)}\"," +
                        $"\"{EscapeCsv(c.Category)}\"," +
                        $"\"{c.RegisteredDate:yyyy-MM-dd HH:mm:ss}\"");
                }

                // Encrypt before writing – never write plain text to disk
                string encrypted = _encryption.Encrypt(sb.ToString(), password);
                File.WriteAllText(filePath, encrypted, Encoding.UTF8);

                return (true, $"Saved {clients.Count} encrypted record(s) to CSV file.");
            }
            catch (Exception ex)
            {
                return (false, $"Error saving CSV: {ex.Message}");
            }
        }

        public (bool Success, string Message) SaveJson(List<Client> clients,
            string filePath, string password)
        {
            if (!_authService.CanSaveLoad())
                return (false, "Access denied: only Admin users can save files.");

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Please enter an encryption key/password.");

            try
            {
                string json = JsonSerializer.Serialize(clients,
                    new JsonSerializerOptions { WriteIndented = true });

                // Encrypt before writing – never write plain text to disk
                string encrypted = _encryption.Encrypt(json, password);
                File.WriteAllText(filePath, encrypted, Encoding.UTF8);

                return (true, $"Saved {clients.Count} encrypted record(s) to JSON file.");
            }
            catch (Exception ex)
            {
                return (false, $"Error saving JSON: {ex.Message}");
            }
        }

        // ==============================================================
        //  LOAD (Decrypt first, then parse CSV / JSON)
        // ==============================================================

        public (bool Success, string Message, List<Client> Clients) LoadCsv(
            string filePath, string password)
        {
            if (!_authService.CanSaveLoad())
                return (false, "Access denied: only Admin users can load files.", new List<Client>());

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Please enter the decryption key/password.", new List<Client>());

            try
            {
                string encrypted = File.ReadAllText(filePath, Encoding.UTF8);
                string csvText   = _encryption.Decrypt(encrypted, password);

                var clients = new List<Client>();
                string[] lines = csvText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                if (lines.Length == 0 || !lines[0].Trim().Equals(CsvHeader, StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Invalid or corrupted CSV format (missing expected header).", new List<Client>());
                }

                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] fields = ParseCsvLine(line);
                    if (fields.Length < 7)
                        return (false, $"Corrupted CSV row at line {i + 1}.", new List<Client>());

                    var client = new Client
                    {
                        ClientId       = fields[0],
                        Name           = fields[1],
                        Address        = fields[2],
                        Phone          = fields[3],
                        Email          = fields[4],
                        Category       = fields[5],
                        RegisteredDate = DateTime.TryParse(fields[6], out DateTime dt) ? dt : DateTime.Now
                    };

                    clients.Add(client);
                }

                return (true, $"Loaded {clients.Count} record(s) from encrypted CSV file.", clients);
            }
            catch (FormatException)
            {
                return (false, "File is corrupted or not in valid encrypted format.", new List<Client>());
            }
            catch (CryptographicException)
            {
                return (false, "Decryption failed. The encryption key may be incorrect or the file is corrupted.", new List<Client>());
            }
            catch (Exception ex)
            {
                return (false, $"Error loading CSV: {ex.Message}", new List<Client>());
            }
        }

        public (bool Success, string Message, List<Client> Clients) LoadJson(
            string filePath, string password)
        {
            if (!_authService.CanSaveLoad())
                return (false, "Access denied: only Admin users can load files.", new List<Client>());

            if (string.IsNullOrWhiteSpace(password))
                return (false, "Please enter the decryption key/password.", new List<Client>());

            try
            {
                string encrypted = File.ReadAllText(filePath, Encoding.UTF8);
                string json      = _encryption.Decrypt(encrypted, password);

                var clients = JsonSerializer.Deserialize<List<Client>>(json);
                if (clients == null)
                    return (false, "The JSON file is empty or corrupted.", new List<Client>());

                return (true, $"Loaded {clients.Count} record(s) from encrypted JSON file.", clients);
            }
            catch (FormatException)
            {
                return (false, "File is corrupted or not in valid encrypted format.", new List<Client>());
            }
            catch (CryptographicException)
            {
                return (false, "Decryption failed. The encryption key may be incorrect or the file is corrupted.", new List<Client>());
            }
            catch (JsonException)
            {
                return (false, "The file is corrupted or does not contain valid JSON client data.", new List<Client>());
            }
            catch (Exception ex)
            {
                return (false, $"Error loading JSON: {ex.Message}", new List<Client>());
            }
        }

        // ==============================================================
        //  Private Helpers
        // ==============================================================

        private string EscapeCsv(string value)
        {
            return value?.Replace("\"", "\"\"") ?? string.Empty;
        }

        private string[] ParseCsvLine(string line)
        {
            var fields = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];

                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == ',' && !inQuotes)
                {
                    fields.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(ch);
                }
            }

            fields.Add(current.ToString());
            return fields.ToArray();
        }
    }
}
