namespace AdventOfCode2025
{
    [Day(2025, 2)]
    public sealed class Day2 : Day<IEnumerable<string>>.WithParser<CsvParser>
    {
        override public object ExecutePart1()
        {
            List<long> results = [];

            foreach (var rawRange in Input)
            {
                Console.WriteLine($"Range: {rawRange}");
                var range = rawRange.Split('-');

                if (range[0].IsOddLength() && range[1].IsOddLength())
                {
                    // This will never have invalid ID's due to it's odd lenght                    
                    continue;
                }

                if (!long.TryParse(range[0], out long start))
                {
                    // Whoops, something went wrong with the range start
                    Console.WriteLine($"Failed to parse '{range[0]}' to a long start value");
                    continue;
                }

                if (!int.TryParse(range[0].AsSpan(0, range[0].Length / 2), out int shortStart))
                {
                    if (range[0].Length > 1)
                    {
                        // Whoops, something went wrong with the range start
                        Console.WriteLine($"Failed to parse '{range[0]}' to an int start value");
                        continue;
                    }
                    // Weird exception in case the start of the range is < 10
                    shortStart = 0;
                }

                if (!long.TryParse(range[1], out long end))
                {
                    // Whoops, something went wrong with the range end
                    Console.WriteLine($"Failed to parse '{range[1]}' to a long end value");
                    continue;
                }

                if (!int.TryParse(range[1].AsSpan(0, (range[1].Length + 1) / 2), out int shortEnd))
                {
                    // Whoops, something went wrong with the range start
                    Console.WriteLine($"Failed to parse '{range[1]}' to an int end value");
                    continue;
                }

                var invalidIds = Enumerable.Range(shortStart, (shortEnd - shortStart) + 1)
                                           .Select(id => long.Parse($"{id}{id}"))
                                           .Where(invalidId => invalidId >= start && invalidId <= end);

                // The invalid ID is in range
                results.AddRange(invalidIds);
            }

            return results.Sum();
        }

        public override object ExecutePart2()
        {
            List<long> results = [];

            foreach (var rawRange in Input)
            {
                var range = rawRange.Split('-');
            }

            return results.Sum();
        }
    }
}

public class CsvParser : IParser<IEnumerable<string>>
{
    public IEnumerable<string> Parse(string rawInput)
    {
        return rawInput.Split(',');
    }
}

public static class StringExtentions
{
    public static bool IsEvenLength(this string input)
    {
        return (input.Length % 2 == 0);
    }

    public static bool IsOddLength(this string input)
    {
        return !input.IsEvenLength();
    }
}