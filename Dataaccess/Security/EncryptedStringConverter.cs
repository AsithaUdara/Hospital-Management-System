using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Dataaccess.Security
{
    /// <summary>
    /// EF Core ValueConverter — transparent encrypt on save / decrypt on load (POL-CRYP-03).
    /// </summary>
    public sealed class EncryptedStringConverter : ValueConverter<string, string>
    {
        public EncryptedStringConverter(IAesEncryptionProvider encryption)
            : base(
                plaintext => encryption.Encrypt(plaintext),
                ciphertext => encryption.Decrypt(ciphertext))
        {
        }
    }
}
