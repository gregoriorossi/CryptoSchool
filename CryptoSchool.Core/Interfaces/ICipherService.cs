using CryptoSchool.Protocol.Models;

namespace CryptoSchool.Core.Interfaces;

public interface ICipherService
{
    string Encode(string message);

    string Decode(EncryptedMessageDto message);
}
