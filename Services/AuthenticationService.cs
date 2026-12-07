// ============================================================
// File: Services/AuthenticationService.cs
// Purpose: Handles user login, logout and permission checks.
//          Task 5 – Login and User Roles.
// OOP Concept: Encapsulation & Polymorphism – delegates
//              permission checks to the CurrentUser object.
// ============================================================

using SmartClientManager.Models;

namespace SmartClientManager.Services
{
    public class AuthenticationService
    {
        // Pre-defined user accounts kept private inside the service
        private readonly List<User> _users;

        // Currently logged-in user (null when logged out)
        public User? CurrentUser { get; private set; }

        public AuthenticationService()
        {
            _users = new List<User>
            {
                new AdminUser("admin",  "admin123"),
                new StaffUser("staff",  "staff123"),
                new AdminUser("admin2", "pass1234"),
                new StaffUser("staff2", "pass5678")
            };
        }

        // ---- Login ----
        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                CurrentUser = null;
                return false;
            }

            foreach (User user in _users)
            {
                if (user.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase)
                    && user.Password == password)
                {
                    CurrentUser = user;
                    return true;
                }
            }

            CurrentUser = null;
            return false;
        }

        // ---- Logout ----
        public void Logout()
        {
            CurrentUser = null;
        }

        // ---- Permission checks (Polymorphic via CurrentUser) ----
        public bool CanAddClient()     => CurrentUser != null && CurrentUser.CanAddClient();
        public bool CanUpdateClient()  => CurrentUser != null && CurrentUser.CanUpdateClient();
        public bool CanDeleteClient()  => CurrentUser != null && CurrentUser.CanDeleteClient();
        public bool CanSearchClients() => CurrentUser != null && CurrentUser.CanSearchClients();
        public bool CanPrintRecords()  => CurrentUser != null && CurrentUser.CanPrintRecords();
        public bool CanSaveLoad()      => CurrentUser != null && CurrentUser.CanSaveLoad();

        public bool IsLoggedIn()       => CurrentUser != null;
    }
}
