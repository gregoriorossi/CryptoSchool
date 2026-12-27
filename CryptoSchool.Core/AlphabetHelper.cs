namespace CryptoSchool.Core;

public static class AlphabetHelper
{
    public static int CHAR_NOT_FOUND = -2;
    public static int WHITE_SPACE = -1;

    public static bool IsValidCharacter(char c)
    {
        int idx = GetCharacterIndex(c);
        return idx != CHAR_NOT_FOUND;
    }

    public static int GetCharacterIndex(char character)
    {
        if (char.IsWhiteSpace(character))
        {
            return WHITE_SPACE;
        }

        bool result = AlphabetConsts.AlphabetToIndex.TryGetValue(character, out int index);
        return result ? index : CHAR_NOT_FOUND;
    }

    public static char GetCharacterByIndex(int index)
    {
        if (index == WHITE_SPACE)
        {
            return ' ';
        }

        char result = AlphabetConsts.AlphabetToIndex.FirstOrDefault(c => c.Value == index).Key;
        return result;
    }
}
