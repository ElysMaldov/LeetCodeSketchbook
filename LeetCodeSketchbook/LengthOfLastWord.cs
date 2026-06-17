using System.Text;

namespace LeetCodeSketchbook;

public class LengthOfLastWord
{
    [Theory]
    [InlineData("fly me    to the     moon    ", 4)]
    [InlineData("", 0)]
    [InlineData("            ", 0)]
    [InlineData("  f", 1)]
    [InlineData(" 22r3@3 1@23fe   ", 6)]
    public void Test1(string s, int expected)
    {
        int res = Program.Solution(s);

        Assert.Equal(expected, res);
    }
}

public class Program
{
    public static int Solution(string s)
    {
        StringBuilder lastWord = new();

        for (int i = s.Length - 1; i >= 0; i--)
        {
            char currChar = s[i];
            bool isWhitespace = char.IsWhiteSpace(currChar);

            // Encountering a whitespace after collecting any char indicates the stop of that word
            if (lastWord.Length > 0 && isWhitespace) break;

            if (isWhitespace) continue;

            // We prepend the char to correctly acquire the final word because we iterate in reverse
            lastWord.Insert(0, currChar);
        }

        return lastWord.Length;
    }
}