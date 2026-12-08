namespace AdventOfCode2026.Parsers;

public sealed class InstructionParser : IParser<Dictionary<string, string>>
{
    public Dictionary<string, string> Parse(string rawInput)
    {
        var result = new Dictionary<string, string>();

        var lines = rawInput.Split(["\r\n", "\n", "\r"], StringSplitOptions.None);
        foreach (var line in lines)
        {
            var instruction = line.Split(" is ");
            if (!result.TryAdd(instruction.First(), instruction.Last()))
            {
                Console.WriteLine($"WARN: A duplicate instruction with key {instruction.First()} was found");
            }
        }

        return result;
    }
}
