// ============================================================
// File: Models/User.cs
// Purpose: Represents system users and their role permissions.
// OOP Concepts:
//   - Abstraction: User is an abstract base class.
//   - Inheritance: AdminUser and StaffUser inherit from User.
//   - Polymorphism: Subclasses override permission methods and
//                   GetRoleDescription().
//   - Encapsulation: Role setter is protected.
// ============================================================

namespace SmartClientManager.Models
{
    // Enum for user roles
    public enum UserRole
    {
        Admin,
        Staff
    }

    // ---- Abstract Base Class ----
    public abstract class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; protected set; }

        protected User(string username, string password, UserRole role)
        {
            Username = username;
            Password = password;
            Role     = role;
        }

        public bool IsAdmin() => Role == UserRole.Admin;
        public bool IsStaff() => Role == UserRole.Staff;

        // ---- Virtual & Abstract Methods (Polymorphism) ----
        public virtual bool CanAddClient() => true;
        public virtual bool CanUpdateClient() => false;
        public virtual bool CanDeleteClient() => false;
        public virtual bool CanSearchClients() => true;
        public virtual bool CanPrintRecords() => true;
        public virtual bool CanSaveLoad() => false;

        public abstract string GetRoleDescription();

        public override string ToString()
        {
            return $"{Username} ({Role})";
        }
    }

    // ---- Admin Subclass (Inheritance) ----
    public class AdminUser : User
    {
        public AdminUser(string username, string password)
            : base(username, password, UserRole.Admin)
        {
        }

        public override bool CanUpdateClient() => true;
        public override bool CanDeleteClient() => true;
        public override bool CanSaveLoad() => true;

        public override string GetRoleDescription()
        {
            return "Administrator – Full Access (Add, Update, Search, Delete, Print, Save/Load)";
        }
    }

    // ---- Staff Subclass (Inheritance) ----
    public class StaffUser : User
    {
        public StaffUser(string username, string password)
            : base(username, password, UserRole.Staff)
        {
        }

        public override string GetRoleDescription()
        {
            return "Staff – Limited Access (Add, Search, Print)";
        }
    }
}
