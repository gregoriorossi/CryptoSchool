namespace CryptoSchool.Core.Interfaces;

public interface ICaesarCipher
{
    string Encrypt(string message, int shiftBy);

    string Decrypt(string message, int shiftBy);
}
