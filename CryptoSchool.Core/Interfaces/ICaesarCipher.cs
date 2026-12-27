namespace CryptoSchool.Core.Interfaces;

public interface ICaesarCipher
{
    string Encrypt(string message);

    string Decrypt(string message);
}
