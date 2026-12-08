namespace AdventOfCode2026;

[Day(2026, 8)]
public sealed class Day8 : Day.NewLineSplitParsed<string>
{
    public override object ExecutePart1()
    {
        var seed = Input[0].Split(':').Last().Trim();
        var passwordStart = int.Parse(Input[1].Split(':').Last().Trim());
        var passwordLength = int.Parse(Input[2].Split(':').Last().Trim());

        var passwordString = seed;
        foreach (var i in Enumerable.Range(1, passwordStart + passwordLength))
        {
            Console.WriteLine($"Step {i}:");
            Console.WriteLine(passwordString);

            var addition = passwordString.Substring(i - 1, i).Reverse();
            passwordString = $"{passwordString}{string.Join(null, addition)}";

            Console.WriteLine(passwordString);

            if (passwordString.Length > (passwordLength + passwordStart))
            {
                break;
            }
        }

        return passwordString.Substring(passwordStart - 1, passwordLength);
    }

    public override object ExecutePart2()
    {
        return base.ExecutePart2();
    }
}
