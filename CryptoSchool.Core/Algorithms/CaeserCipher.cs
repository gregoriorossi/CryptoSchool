using CryptoSchool.Core.Interfaces;

namespace CryptoSchool.Core.Algorithms;

public class CaeserCipher : ICaesarCipher
{
    public static string Id => "caeser";

    public string Encrypt(string message)
    {
        throw new NotImplementedException();
    }
}
