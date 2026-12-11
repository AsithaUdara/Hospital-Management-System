namespace Dataaccess.Security
{
    /// <summary>
    /// SC-C01 / POL-CRYP-01–02: AES-256-GCM authenticated encryption for patient PII.
    /// </summary>
    public interface IAesEncryptionProvider
    {
        string Encrypt(string? plaintext);
        string Decrypt(string? ciphertext);
    }
}
