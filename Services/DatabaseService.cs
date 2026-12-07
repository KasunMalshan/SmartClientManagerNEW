// ============================================================
// File: Services/DatabaseService.cs
// Purpose: Handles all MySQL database operations (CRUD) for
//          client records using parameterized SQL queries.
// OOP Concept: Encapsulation & Abstraction – hides SQL syntax
//              and connection details behind simple methods.
// ============================================================

using MySqlConnector;
using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    public class DatabaseService
    {
        // Default XAMPP / Local MySQL connection strings
        private const string ServerConnectionString =
            "Server=localhost;Port=3306;Uid=root;Pwd=;";

        private const string DbConnectionString =
            "Server=localhost;Port=3306;Database=smart_client_manager;Uid=root;Pwd=;";

        public bool IsConnected { get; private set; }
        public string StatusMessage { get; private set; } = "Not connected yet.";

        // ---- Create database and clients table if they do not exist ----
        public (bool Success, string Message) InitializeDatabase()
        {
            try
            {
                // Step 1: Connect to MySQL server and create database if missing
                using (MySqlConnection serverConn = new MySqlConnection(ServerConnectionString))
                {
                    serverConn.Open();
                    using MySqlCommand createDbCmd = new MySqlCommand(
                        "CREATE DATABASE IF NOT EXISTS smart_client_manager;", serverConn);
                    createDbCmd.ExecuteNonQuery();
                }

                // Step 2: Connect to the database and create clients table if missing
                using (MySqlConnection dbConn = new MySqlConnection(DbConnectionString))
                {
                    dbConn.Open();
                    // Matches the existing XAMPP table (snake_case columns).
                    string createTableSql = @"
                        CREATE TABLE IF NOT EXISTS clients (
                            storage_order  INT          NOT NULL AUTO_INCREMENT PRIMARY KEY,
                            client_id      VARCHAR(20)  NOT NULL UNIQUE,
                            client_name    VARCHAR(100) NOT NULL,
                            address        VARCHAR(250) NOT NULL,
                            phone_number   VARCHAR(30)  NOT NULL,
                            email          VARCHAR(150) NOT NULL,
                            category       VARCHAR(40)  NOT NULL,
                            registered_at  DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
                            updated_at     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
                        );";

                    using MySqlCommand createTableCmd = new MySqlCommand(createTableSql, dbConn);
                    createTableCmd.ExecuteNonQuery();
                }

                IsConnected = true;
                StatusMessage = "Connected (smart_client_manager)";
                return (true, StatusMessage);
            }
            catch (Exception ex)
            {
                IsConnected = false;
                StatusMessage = $"Offline: {ex.Message}";
                return (false, $"Could not connect to MySQL: {ex.Message}");
            }
        }

        // ---- Load all clients from MySQL ----
        public (bool Success, string Message, List<Client> Clients) GetAllClients()
        {
            var clients = new List<Client>();

            try
            {
                using MySqlConnection conn = new MySqlConnection(DbConnectionString);
                conn.Open();

                string sql = @"
                    SELECT client_id AS ClientId,
                           client_name AS Name,
                           address AS Address,
                           phone_number AS Phone,
                           email AS Email,
                           category AS Category,
                           registered_at AS RegisteredDate
                    FROM clients
                    ORDER BY registered_at ASC, client_id ASC;";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                using MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Client client = new Client
                    {
                        ClientId       = reader.GetString("ClientId"),
                        Name           = reader.GetString("Name"),
                        Address        = reader.GetString("Address"),
                        Phone          = reader.GetString("Phone"),
                        Email          = reader.GetString("Email"),
                        Category       = reader.GetString("Category"),
                        RegisteredDate = reader.GetDateTime("RegisteredDate")
                    };
                    clients.Add(client);
                }

                IsConnected = true;
                StatusMessage = "Connected (smart_client_manager)";
                return (true, $"Loaded {clients.Count} client(s) from MySQL.", clients);
            }
            catch (Exception ex)
            {
                IsConnected = false;
                StatusMessage = $"Offline: {ex.Message}";
                return (false, $"Error loading from MySQL: {ex.Message}", clients);
            }
        }

        // ---- Insert a new client into MySQL ----
        public (bool Success, string Message) InsertClient(Client client)
        {
            try
            {
                using MySqlConnection conn = new MySqlConnection(DbConnectionString);
                conn.Open();

                string sql = @"
                    INSERT INTO clients
                        (client_id, client_name, address, phone_number, email, category, registered_at, updated_at)
                    VALUES
                        (@ClientId, @Name, @Address, @Phone, @Email, @Category, @RegisteredDate, @RegisteredDate);";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                AddClientParameters(cmd, client);
                cmd.ExecuteNonQuery();

                return (true, "Client saved to MySQL database.");
            }
            catch (Exception ex)
            {
                return (false, $"MySQL insert error: {ex.Message}");
            }
        }

        // ---- Update an existing client in MySQL ----
        public (bool Success, string Message) UpdateClient(Client client)
        {
            try
            {
                using MySqlConnection conn = new MySqlConnection(DbConnectionString);
                conn.Open();

                string sql = @"
                    UPDATE clients
                    SET client_name = @Name,
                        address = @Address,
                        phone_number = @Phone,
                        email = @Email,
                        category = @Category,
                        updated_at = NOW()
                    WHERE client_id = @ClientId;";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ClientId", client.ClientId);
                cmd.Parameters.AddWithValue("@Name", client.Name);
                cmd.Parameters.AddWithValue("@Address", client.Address);
                cmd.Parameters.AddWithValue("@Phone", client.Phone);
                cmd.Parameters.AddWithValue("@Email", client.Email);
                cmd.Parameters.AddWithValue("@Category", client.Category);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0
                    ? (true, "Client updated in MySQL database.")
                    : (false, $"Client ID '{client.ClientId}' was not found in MySQL.");
            }
            catch (Exception ex)
            {
                return (false, $"MySQL update error: {ex.Message}");
            }
        }

        // ---- Delete a client from MySQL ----
        public (bool Success, string Message) DeleteClient(string clientId)
        {
            try
            {
                using MySqlConnection conn = new MySqlConnection(DbConnectionString);
                conn.Open();

                string sql = "DELETE FROM clients WHERE client_id = @ClientId;";
                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ClientId", clientId);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0
                    ? (true, "Client deleted from MySQL database.")
                    : (false, $"Client ID '{clientId}' was not found in MySQL.");
            }
            catch (Exception ex)
            {
                return (false, $"MySQL delete error: {ex.Message}");
            }
        }

        // ---- Replace all rows in MySQL (used after importing encrypted CSV/JSON) ----
        public (bool Success, string Message) ReplaceAllClients(List<Client> clients)
        {
            try
            {
                using MySqlConnection conn = new MySqlConnection(DbConnectionString);
                conn.Open();

                using MySqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    using (MySqlCommand clearCmd = new MySqlCommand("DELETE FROM clients;", conn, transaction))
                    {
                        clearCmd.ExecuteNonQuery();
                    }

                    string insertSql = @"
                        INSERT INTO clients
                            (client_id, client_name, address, phone_number, email, category, registered_at, updated_at)
                        VALUES
                            (@ClientId, @Name, @Address, @Phone, @Email, @Category, @RegisteredDate, @RegisteredDate);";

                    foreach (Client client in clients)
                    {
                        using MySqlCommand insertCmd = new MySqlCommand(insertSql, conn, transaction);
                        AddClientParameters(insertCmd, client);
                        insertCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return (true, $"Synced {clients.Count} client(s) to MySQL database.");
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return (false, $"MySQL sync error: {ex.Message}");
            }
        }

        // Helper to bind parameters safely (prevents SQL Injection)
        private void AddClientParameters(MySqlCommand cmd, Client client)
        {
            cmd.Parameters.AddWithValue("@ClientId", client.ClientId);
            cmd.Parameters.AddWithValue("@Name", client.Name);
            cmd.Parameters.AddWithValue("@Address", client.Address);
            cmd.Parameters.AddWithValue("@Phone", client.Phone);
            cmd.Parameters.AddWithValue("@Email", client.Email);
            cmd.Parameters.AddWithValue("@Category", client.Category);
            cmd.Parameters.AddWithValue("@RegisteredDate", client.RegisteredDate);
        }
    }
}
