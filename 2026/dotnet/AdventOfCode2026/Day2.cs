namespace AdventOfCode2026;

[Day(2026, 2)]

public sealed class Day2 : Day
{
    public override object ExecutePart1()
    {
        var pattern = "roygbvroygbv";

        var totalDistance = 0;

        var prev = 'r';
        foreach (char c in Input)
        {
            if (c == prev)
            {
                totalDistance += 6;
                continue;
            }

            var startIndex = pattern.IndexOf(prev);
            var targetIndex = pattern.IndexOf(c, startIndex);

            var instructionDistance = targetIndex - startIndex;

            totalDistance += instructionDistance;

            prev = c;
        }

        return totalDistance;
    }

    public override object ExecutePart2()
    {
        var pattern = "roygbv";

        Input = SortProgram(Input, pattern);
        
        return ExecutePart1();
    }

    private static string SortProgram(string input, string pattern)
    {
        var sortedInput = string.Empty;

        sortedInput = sortedInput.PadRight(sortedInput.Length + input.Count(c => c == 'r'), 'r');

        foreach(var instruction in pattern.Skip(1).Reverse())
        {
            sortedInput = sortedInput.PadRight(sortedInput.Length + input.Count(c => c == instruction), instruction);
        }

        return sortedInput;
    }
}
