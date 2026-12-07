// ============================================================
// File: Models/Client.cs
// Purpose: Defines the Client data structure used throughout
//          the application.
// OOP Concept: Encapsulation – properties group client data
//              together inside one class.
//              Polymorphism – overrides ToString().
// ============================================================

namespace SmartClientManager.Models
{
    public class Client
    {
        // ---- Allowed Product Categories (Task 1) ----
        public static readonly string[] ProductCategories =
        {
            "Software",
            "Laptops & PC",
            "Games",
            "Office Tools",
            "Accessories"
        };

        // ---- Properties ----
        public string ClientId { get; set; } = string.Empty;       // Unique ID, e.g. "CRS001"
        public string Name { get; set; } = string.Empty;           // Full name of the client
        public string Address { get; set; } = string.Empty;        // Street / postal address
        public string Phone { get; set; } = string.Empty;          // Contact phone number
        public string Email { get; set; } = string.Empty;          // Email address
        public string Category { get; set; } = string.Empty;       // Product category
        public DateTime RegisteredDate { get; set; }               // Date the client was added

        // ---- Constructor ----
        public Client(string clientId, string name, string address,
                      string phone, string email, string category)
        {
            ClientId       = clientId;
            Name           = name;
            Address        = address;
            Phone          = phone;
            Email          = email;
            Category       = category;
            RegisteredDate = DateTime.Now;
        }

        // ---- Parameterless constructor ----
        // Required by JsonSerializer when loading records from a JSON file.
        public Client()
        {
            RegisteredDate = DateTime.Now;
        }

        // ---- Override ToString ----
        // OOP Concept: Polymorphism – custom string representation of a Client
        public override string ToString()
        {
            return $"[{ClientId}] {Name} | {Category} | {Phone}";
        }
    }
}
