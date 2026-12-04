namespace AdventOfCode2026.Parsers;

public class GridParser : IParser<List<List<char>>>
{
    public List<List<char>> Parse(string rawInput)
    {
        var result = new List<List<char>>();

        var lines = rawInput.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        foreach (var line in lines)
        {
            result.Add([.. line.ToCharArray()]);
        }

        return result;
    }
}
