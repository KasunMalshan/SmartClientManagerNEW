// ============================================================
// File: Program.cs
// Purpose: Application entry point. Initializes services and
//          MySQL database, then runs Login -> Dashboard loop.
// ============================================================

using SmartClientManager.Forms;
using SmartClientManager.Services;

namespace SmartClientManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Create shared service instances once
            AuthenticationService authService = new AuthenticationService();
            EncryptionService encryptionService = new EncryptionService();
            DatabaseService databaseService = new DatabaseService();
            ClientService clientService = new ClientService(authService, databaseService);
            FileService fileService = new FileService(encryptionService, authService);

            // Connect to MySQL (creates DB/table if needed) and load existing records
            clientService.SyncFromDatabase();

            // Loop allows logging out and signing in as another user (Admin / Staff)
            while (true)
            {
                using LoginForm loginForm = new LoginForm(authService);
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    break; // User clicked Exit or closed Login window
                }

                using DashboardForm dashboard = new DashboardForm(authService, clientService, fileService);
                Application.Run(dashboard);

                if (!dashboard.LoggedOut)
                {
                    break; // User closed the application window
                }
            }
        }
    }
}
