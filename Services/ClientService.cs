// ============================================================
// File: Services/ClientService.cs
// Purpose: Manages the in-memory List<Client>, enforces role
//          permissions in the service layer, and synchronizes
//          changes with MySQL via DatabaseService.
//          Tasks 1, 2, 3, 5 – Registration, Search, Delete, Roles.
// OOP Concept: Encapsulation – _clients is private and can only
//              be modified through validated, authorized methods.
// ============================================================

using SmartClientManager.Helpers;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    public class ClientService
    {
        private List<Client> _clients;
        private readonly AuthenticationService _authService;
        private readonly DatabaseService? _databaseService;

        public ClientService(AuthenticationService authService, DatabaseService? databaseService = null)
        {
            _clients         = new List<Client>();
            _authService     = authService;
            _databaseService = databaseService;
        }

        public bool IsDatabaseConnected => _databaseService != null && _databaseService.IsConnected;

        public string DatabaseStatus => _databaseService != null
            ? _databaseService.StatusMessage
            : "Database disabled (In-Memory mode)";

        // ---- Initialize MySQL and load stored clients into memory ----
        public (bool Success, string Message) SyncFromDatabase()
        {
            if (_databaseService == null)
                return (false, "Database service is not configured.");

            var initResult = _databaseService.InitializeDatabase();
            if (!initResult.Success)
                return initResult;

            var loadResult = _databaseService.GetAllClients();
            if (loadResult.Success)
            {
                _clients = loadResult.Clients;
            }
            return (loadResult.Success, loadResult.Message);
        }

        // Read-only copy so external code cannot mutate _clients directly
        public List<Client> GetAllClients()
        {
            return new List<Client>(_clients);
        }

        public int Count => _clients.Count;

        // ---- Add Client (Admin & Staff) ----
        public (bool Success, string Message) AddClient(Client client)
        {
            if (!_authService.CanAddClient())
                return (false, "Access denied: you must be logged in to add clients.");

            List<string> errors = ValidationHelper.ValidateClient(
                client.ClientId, client.Name, client.Address,
                client.Phone, client.Email, client.Category);

            if (errors.Count > 0)
                return (false, string.Join(Environment.NewLine, errors));

            client.ClientId = client.ClientId.Trim().ToUpper();
            client.Name     = client.Name.Trim();
            client.Address  = client.Address.Trim();
            client.Phone    = client.Phone.Trim();
            client.Email    = client.Email.Trim();
            client.Category = client.Category.Trim();

            if (ClientIdExists(client.ClientId))
                return (false, $"Client ID '{client.ClientId}' already exists.");

            if (_databaseService != null && _databaseService.IsConnected)
            {
                var dbResult = _databaseService.InsertClient(client);
                if (!dbResult.Success)
                    return dbResult;
            }

            _clients.Add(client);
            string suffix = IsDatabaseConnected ? " and saved to MySQL." : " (in-memory only; MySQL offline).";
            return (true, "Client added successfully" + suffix);
        }

        // ---- Update Client (Admin only – enforced in service layer) ----
        public (bool Success, string Message) UpdateClient(Client updatedClient)
        {
            if (!_authService.CanUpdateClient())
                return (false, "Access denied: only Admin users can update client records.");

            List<string> errors = ValidationHelper.ValidateClient(
                updatedClient.ClientId, updatedClient.Name, updatedClient.Address,
                updatedClient.Phone, updatedClient.Email, updatedClient.Category);

            if (errors.Count > 0)
                return (false, string.Join(Environment.NewLine, errors));

            Client? existing = FindById(updatedClient.ClientId);
            if (existing == null)
                return (false, $"Client ID '{updatedClient.ClientId}' not found.");

            Client prepared = new Client(
                existing.ClientId,
                updatedClient.Name.Trim(),
                updatedClient.Address.Trim(),
                updatedClient.Phone.Trim(),
                updatedClient.Email.Trim(),
                updatedClient.Category.Trim())
            {
                RegisteredDate = existing.RegisteredDate
            };

            if (_databaseService != null && _databaseService.IsConnected)
            {
                var dbResult = _databaseService.UpdateClient(prepared);
                if (!dbResult.Success)
                    return dbResult;
            }

            existing.Name     = prepared.Name;
            existing.Address  = prepared.Address;
            existing.Phone    = prepared.Phone;
            existing.Email    = prepared.Email;
            existing.Category = prepared.Category;

            string suffix = IsDatabaseConnected ? " and updated in MySQL." : " (in-memory only; MySQL offline).";
            return (true, "Client updated successfully" + suffix);
        }

        // ---- Delete Client (Admin only – enforced in service layer) ----
        public (bool Success, string Message) DeleteClient(string clientId)
        {
            if (!_authService.CanDeleteClient())
                return (false, "Access denied: Staff users are not permitted to delete client records.");

            Client? client = FindById(clientId);
            if (client == null)
                return (false, $"Client ID '{clientId}' not found.");

            if (_databaseService != null && _databaseService.IsConnected)
            {
                var dbResult = _databaseService.DeleteClient(client.ClientId);
                if (!dbResult.Success)
                    return dbResult;
            }

            _clients.Remove(client);
            string suffix = IsDatabaseConnected ? " and removed from MySQL." : " (in-memory only; MySQL offline).";
            return (true, "Client deleted successfully" + suffix);
        }

        // ---- Search by Client ID (exact match) ----
        public Client? FindById(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId)) return null;

            foreach (Client c in _clients)
            {
                if (c.ClientId.Equals(clientId.Trim(), StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return null;
        }

        // ---- Search by Name (partial, case-insensitive) ----
        public List<Client> SearchByName(string partialName)
        {
            var results = new List<Client>();
            if (!_authService.CanSearchClients()) return results;
            if (string.IsNullOrWhiteSpace(partialName)) return GetAllClients();

            string search = partialName.Trim().ToLower();
            foreach (Client c in _clients)
            {
                if (c.Name.ToLower().Contains(search))
                    results.Add(c);
            }

            return results;
        }

        // ---- Search by Category (exact match) ----
        public List<Client> SearchByCategory(string category)
        {
            var results = new List<Client>();
            if (!_authService.CanSearchClients()) return results;
            if (string.IsNullOrWhiteSpace(category)) return GetAllClients();

            foreach (Client c in _clients)
            {
                if (c.Category.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase))
                    results.Add(c);
            }

            return results;
        }

        public bool ClientIdExists(string clientId)
        {
            return FindById(clientId) != null;
        }

        // ---- Generate next available Client ID (e.g. CRS001, CRS002) ----
        public string GenerateNextClientId()
        {
            int max = 0;

            foreach (Client c in _clients)
            {
                if (c.ClientId.Length > 3 &&
                    c.ClientId.StartsWith("CRS", StringComparison.OrdinalIgnoreCase))
                {
                    string numPart = c.ClientId.Substring(3);
                    if (int.TryParse(numPart, out int num) && num > max)
                        max = num;
                }
            }

            return $"CRS{(max + 1):D3}";
        }

        // ---- Replace entire client list (Admin only – used after loading encrypted file) ----
        public (bool Success, string Message) LoadClients(List<Client> clients)
        {
            if (!_authService.CanSaveLoad())
                return (false, "Access denied: only Admin users can load client records.");

            List<Client> newList = clients ?? new List<Client>();

            if (_databaseService != null && _databaseService.IsConnected)
            {
                var dbResult = _databaseService.ReplaceAllClients(newList);
                if (!dbResult.Success)
                    return dbResult;
            }

            _clients = newList;
            string suffix = IsDatabaseConnected ? " and synced to MySQL." : " (loaded in memory; MySQL offline).";
            return (true, $"Loaded {_clients.Count} client(s)" + suffix);
        }

        // ---- Sort clients alphabetically by name (used for ordered printing) ----
        public List<Client> GetClientsSortedByName()
        {
            var sorted = new List<Client>(_clients);
            sorted.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            return sorted;
        }
    }
}
