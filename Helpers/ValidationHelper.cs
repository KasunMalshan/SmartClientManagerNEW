// ============================================================
// File: Helpers/ValidationHelper.cs
// Purpose: Validates user inputs before saving client records.
// OOP Concept: Abstraction – hides regex/validation rules
//              behind simple boolean methods.
// ============================================================

using System.Text.RegularExpressions;
using SmartClientManager.Models;

namespace SmartClientManager.Helpers
{
    public static class ValidationHelper
    {
        // Client ID must start with "CRS" followed by at least 3 digits (e.g. CRS001)
        public static bool IsValidClientId(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId)) return false;
            return Regex.IsMatch(clientId.Trim(), @"^CRS\d{3,}$", RegexOptions.IgnoreCase);
        }

        // Name must be at least 2 characters
        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Trim().Length >= 2;
        }

        // Address must be at least 5 characters
        public static bool IsValidAddress(string address)
        {
            return !string.IsNullOrWhiteSpace(address) && address.Trim().Length >= 5;
        }

        // Phone: 7-15 digits, optional leading +
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            return Regex.IsMatch(phone.Trim(), @"^\+?\d{7,15}$");
        }

        // Simple email check: something@something.something
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        }

        // Category must match one of the allowed product categories
        public static bool IsValidCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category)) return false;
            foreach (string allowed in Client.ProductCategories)
            {
                if (allowed.Equals(category.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Returns a list of error messages. Empty list means all inputs are valid.
        public static List<string> ValidateClient(string clientId, string name,
            string address, string phone, string email, string category)
        {
            var errors = new List<string>();

            if (!IsValidClientId(clientId))
                errors.Add("Client ID must start with 'CRS' followed by at least 3 numbers (e.g. CRS001).");

            if (!IsValidName(name))
                errors.Add("Name must be at least 2 characters long.");

            if (!IsValidAddress(address))
                errors.Add("Address must be at least 5 characters long.");

            if (!IsValidPhone(phone))
                errors.Add("Phone number must be 7-15 digits (optionally starting with +).");

            if (!IsValidEmail(email))
                errors.Add("Please enter a valid email address.");

            if (!IsValidCategory(category))
                errors.Add("Please select a valid product category.");

            return errors;
        }
    }
}
