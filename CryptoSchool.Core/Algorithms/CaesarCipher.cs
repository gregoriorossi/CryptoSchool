using CryptoSchool.Core.Interfaces;
using System.Text;

namespace CryptoSchool.Core.Algorithms;

public class CaesarCipher : ICaesarCipher
{
    private readonly int _alphabetLength;

    public CaesarCipher(int alphabetLength)
    {
        _alphabetLength = alphabetLength;
    }

    public string Encrypt(string message, int shiftBy)
    {
        var encryptedMessageSB = new StringBuilder();
        foreach (var character in message)
        {
            int idx = AlphabetHelper.GetCharacterIndex(character);

            if (idx == AlphabetHelper.WHITE_SPACE)
            {
                encryptedMessageSB.Append(' ');
                continue;
            }

            int shiftedIdx = (idx + shiftBy) % _alphabetLength;
            char encryptedCharacter = AlphabetHelper.GetCharacterByIndex(shiftedIdx);
            encryptedMessageSB.Append(encryptedCharacter);
        }
        

        return encryptedMessageSB.ToString();
    }

    public string Decrypt(string message, int shiftBy)
    {
        var decryptedMessageSB = new StringBuilder();
        foreach (var character in message)
        {
            int idx = AlphabetHelper.GetCharacterIndex(character);

            if (idx == AlphabetHelper.WHITE_SPACE)
            {
                decryptedMessageSB.Append(' ');
                continue;
            }

            int shiftedIdx = (((idx - shiftBy) % _alphabetLength)+ _alphabetLength) % _alphabetLength;
            char encryptedCharacter = AlphabetHelper.GetCharacterByIndex(shiftedIdx);
            decryptedMessageSB.Append(encryptedCharacter);
        }


        return decryptedMessageSB.ToString();
    }
}
