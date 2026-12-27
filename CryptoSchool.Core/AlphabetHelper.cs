namespace CryptoSchool.Core;

public static class AlphabetHelper
{
    public static int GetCharacterIndex(char character)
    {
        bool result = AlphabetConsts.AlphabetToIndex.TryGetValue(character, out int index);
        return result ? index : -1;
    }

    public static char GetCharacterByIndex(int index)
    {
        char result = AlphabetConsts.AlphabetToIndex.FirstOrDefault(c => c.Value == index).Key;
        return result;
    }
}
