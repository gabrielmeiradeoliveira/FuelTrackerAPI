using System.Security.Cryptography;
using System.Text;

namespace FuelTrackerAPI.Security;

public sealed class AesEncryptionService(IConfiguration configuration) : IEncryptionService
{
    public string Encrypt(string value)
    {
        var key = GetKey();
        var nonce = RandomNumberGenerator.GetBytes(AesGcm.NonceByteSizes.MaxSize);
        var plainText = Encoding.UTF8.GetBytes(value);
        var cipherText = new byte[plainText.Length];
        var tag = new byte[AesGcm.TagByteSizes.MaxSize];

        using var aes = new AesGcm(key, tag.Length);
        aes.Encrypt(nonce, plainText, cipherText, tag);

        return Convert.ToBase64String(nonce.Concat(tag).Concat(cipherText).ToArray());
    }

    public string Decrypt(string encryptedValue)
    {
        var payload = Convert.FromBase64String(encryptedValue);
        var nonceSize = AesGcm.NonceByteSizes.MaxSize;
        var tagSize = AesGcm.TagByteSizes.MaxSize;

        var nonce = payload[..nonceSize];
        var tag = payload[nonceSize..(nonceSize + tagSize)];
        var cipherText = payload[(nonceSize + tagSize)..];
        var plainText = new byte[cipherText.Length];

        using var aes = new AesGcm(GetKey(), tag.Length);
        aes.Decrypt(nonce, cipherText, tag, plainText);

        return Encoding.UTF8.GetString(plainText);
    }

    private byte[] GetKey()
    {
        var configuredKey = configuration["Encryption:Key"];

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            throw new InvalidOperationException("Encryption key was not configured. Set 'Encryption:Key'.");
        }

        try
        {
            var bytes = Convert.FromBase64String(configuredKey);
            if (bytes.Length is 16 or 24 or 32)
            {
                return bytes;
            }
        }
        catch (FormatException)
        {
            // Non-base64 keys are derived below.
        }

        return SHA256.HashData(Encoding.UTF8.GetBytes(configuredKey));
    }
}
