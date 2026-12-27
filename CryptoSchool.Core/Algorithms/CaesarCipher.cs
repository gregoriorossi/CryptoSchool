using CryptoSchool.Core.Interfaces;
using System.Text;

namespace CryptoSchool.Core.Algorithms;

public class CaesarCipher : ICaesarCipher
{
    public static string Id => "caesar";

    private readonly int _shiftBy;
    private readonly int _alphabetLength;

    public CaesarCipher(int shiftBy, int alphabetLength)
    {
        _shiftBy = shiftBy;
        _alphabetLength = alphabetLength;
    }

    public string Encrypt(string message)
    {
        var charsToIndeces = message
            .ToUpperInvariant()
            .ToArray()
            .Select((c) =>
            {
                int idx = AlphabetHelper.GetCharacterIndex(c);
                return (idx + _shiftBy) % _alphabetLength;
            });

        var sb = new StringBuilder();
        foreach(var idx in charsToIndeces)
        {
            sb.Append(AlphabetHelper.GetCharacterByIndex(idx));
        }

        return sb.ToString();
    }

    public string Decrypt(string message)
    {
        throw new NotImplementedException();
    }
}
