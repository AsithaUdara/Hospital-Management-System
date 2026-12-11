using System.Security.Cryptography;
using System.Text;

namespace Dataaccess.Security
{
    /// <summary>
    /// AES-256-GCM with unique 96-bit nonce and 128-bit auth tag (TH-C01, TH-C05).
    /// Wire format (Base64): nonce (12) | ciphertext | tag (16).
    /// Key comes from user-secrets / env: Encryption:AesKey (SC-C04).
    /// </summary>
    public sealed class AesEncryptionProvider : IAesEncryptionProvider
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;
        private readonly byte[] _key;

        public AesEncryptionProvider(string keyBase64)
        {
            if (string.IsNullOrWhiteSpace(keyBase64) ||
                keyBase64.StartsWith("REPLACE_", StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Encryption:AesKey is missing. Set a Base64-encoded 32-byte key via user-secrets. See docs/MemberC-LocalSecrets.md.");
            }

            try
            {
                _key = Convert.FromBase64String(keyBase64);
            }
            catch (FormatException ex)
            {
                throw new InvalidOperationException("Encryption:AesKey must be valid Base64.", ex);
            }

            if (_key.Length != 32)
            {
                throw new InvalidOperationException(
                    "Encryption:AesKey must decode to exactly 32 bytes (AES-256).");
            }
        }

        public string Encrypt(string? plaintext)
        {
            if (string.IsNullOrEmpty(plaintext))
            {
                return plaintext ?? string.Empty;
            }

            var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            var nonce = new byte[NonceSize];
            RandomNumberGenerator.Fill(nonce);

            var ciphertext = new byte[plaintextBytes.Length];
            var tag = new byte[TagSize];

            using (var aes = new AesGcm(_key, TagSize))
            {
                aes.Encrypt(nonce, plaintextBytes, ciphertext, tag);
            }

            var payload = new byte[NonceSize + ciphertext.Length + TagSize];
            Buffer.BlockCopy(nonce, 0, payload, 0, NonceSize);
            Buffer.BlockCopy(ciphertext, 0, payload, NonceSize, ciphertext.Length);
            Buffer.BlockCopy(tag, 0, payload, NonceSize + ciphertext.Length, TagSize);

            return Convert.ToBase64String(payload);
        }

        public string Decrypt(string? ciphertext)
        {
            if (string.IsNullOrEmpty(ciphertext))
            {
                return ciphertext ?? string.Empty;
            }

            byte[] payload;
            try
            {
                payload = Convert.FromBase64String(ciphertext);
            }
            catch (FormatException)
            {
                // Legacy plaintext rows written before SC-C01 — re-save patient to encrypt.
                return ciphertext;
            }

            if (payload.Length < NonceSize + TagSize)
            {
                return ciphertext;
            }

            var nonce = new byte[NonceSize];
            var tag = new byte[TagSize];
            var encrypted = new byte[payload.Length - NonceSize - TagSize];

            Buffer.BlockCopy(payload, 0, nonce, 0, NonceSize);
            Buffer.BlockCopy(payload, NonceSize, encrypted, 0, encrypted.Length);
            Buffer.BlockCopy(payload, NonceSize + encrypted.Length, tag, 0, TagSize);

            var plaintextBytes = new byte[encrypted.Length];
            using (var aes = new AesGcm(_key, TagSize))
            {
                // VT-C05 / TH-C05: throws CryptographicException if auth tag fails.
                aes.Decrypt(nonce, encrypted, tag, plaintextBytes);
            }

            return Encoding.UTF8.GetString(plaintextBytes);
        }
    }
}
