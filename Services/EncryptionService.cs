// ============================================================
// File: Services/EncryptionService.cs
// Purpose: Provides AES-256 encryption and decryption for file data.
//          Task 6 – All saved files are encrypted before writing
//          and decrypted after loading.
// OOP Concept: Encapsulation – internal crypto details are hidden
//              behind simple Encrypt / Decrypt methods.
// ============================================================

using System.Security.Cryptography;
using System.Text;

namespace SmartClientManager.Services
{
    public class EncryptionService
    {
        private const int KeySize    = 256;    // AES-256
        private const int BlockSize  = 128;    // 16-byte block / IV
        private const int Iterations = 10000;  // PBKDF2 iterations

        // Fixed salt for deterministic key derivation across save/load
        private static readonly byte[] Salt = Encoding.UTF8.GetBytes("CRS_SALT_2024!@#");

        // ---- Encrypt plain text to a Base64-encoded cipher string ----
        public string Encrypt(string plainText, string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Encryption password cannot be empty.");

            byte[] key = DeriveKey(password);

            using (Aes aes = Aes.Create())
            {
                aes.KeySize   = KeySize;
                aes.BlockSize = BlockSize;
                aes.Key       = key;
                aes.GenerateIV();
                aes.Mode      = CipherMode.CBC;
                aes.Padding   = PaddingMode.PKCS7;

                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    // Prepend the 16-byte IV to the ciphertext
                    byte[] result = new byte[aes.IV.Length + cipherBytes.Length];
                    Array.Copy(aes.IV, 0, result, 0, aes.IV.Length);
                    Array.Copy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

                    return Convert.ToBase64String(result);
                }
            }
        }

        // ---- Decrypt a Base64-encoded cipher string back to plain text ----
        public string Decrypt(string cipherText, string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Decryption password cannot be empty.");

            if (string.IsNullOrWhiteSpace(cipherText))
                throw new CryptographicException("The file is empty or corrupted.");

            byte[] key      = DeriveKey(password);
            byte[] allBytes = Convert.FromBase64String(cipherText.Trim());

            int ivLength = BlockSize / 8; // 16 bytes
            if (allBytes.Length <= ivLength)
                throw new CryptographicException("The file is too short or corrupted.");

            using (Aes aes = Aes.Create())
            {
                aes.KeySize   = KeySize;
                aes.BlockSize = BlockSize;
                aes.Key       = key;
                aes.Mode      = CipherMode.CBC;
                aes.Padding   = PaddingMode.PKCS7;

                byte[] iv          = new byte[ivLength];
                byte[] cipherBytes = new byte[allBytes.Length - ivLength];

                Array.Copy(allBytes, 0, iv, 0, ivLength);
                Array.Copy(allBytes, ivLength, cipherBytes, 0, cipherBytes.Length);
                aes.IV = iv;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
        }

        // ---- Derive a 32-byte (256-bit) key from password using PBKDF2 ----
        private byte[] DeriveKey(string password)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                       password, Salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }
    }
}
