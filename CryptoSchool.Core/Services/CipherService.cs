using CryptoSchool.Core.Interfaces;
using CryptoSchool.Protocol.Models;

namespace CryptoSchool.Core.Services;

public class CipherService : ICipherService
{
    private readonly ICaesarCipher _caesarCipher;

    public CipherService(ICaesarCipher caesarCipher)
    {
        _caesarCipher = caesarCipher;
    }

    public string Decrypt(EncryptedMessageDto message)
    {
       return _caesarCipher.Encrypt(message.message);
    }

    public string Encrypt(string message)
    {
        return _caesarCipher.Encrypt(message);
    }
}
