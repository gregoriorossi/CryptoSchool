using CryptoSchool.Protocol.Models;

namespace CryptoSchool.Core.Interfaces;

public interface ICipherService
{
    string Encrypt(string message);

    string Decrypt(EncryptedMessageDto message);
}
