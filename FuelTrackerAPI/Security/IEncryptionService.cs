namespace FuelTrackerAPI.Security;

public interface IEncryptionService
{
    string Encrypt(string value);
    string Decrypt(string encryptedValue);
}
