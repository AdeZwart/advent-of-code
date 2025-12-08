


namespace AdventOfCode2025
{
    [Day(2025, 5)]
    public sealed class Day5 : Day.NewLineSplitParsed<string>
    {
        public override object ExecutePart1()
        {
            var ranges = ExtractFreshIdRanges();
            var ingredients = ExtractIngredientIds();

            return FindFreshIngredientCount(ranges, ingredients);
        }

        public override object ExecutePart2()
        {
            var ranges = ExtractFreshIdRanges();

            //Console.WriteLine($"{ranges.Count} raw ranges found");

            var total =  GetTotalFreshIdCount(ranges);

            return total;
        }

        public List<(long, long)> ExtractFreshIdRanges()
        {
            var freshIdRanges = new List<(long, long)>();

            foreach (var line in Input)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    return freshIdRanges;
                }

                var range = line.Split('-');

                freshIdRanges.Add((long.Parse(range[0]), long.Parse(range[1])));
            }

            return freshIdRanges;
        }

        public List<long> ExtractIngredientIds()
        {
            var ingredientIds = new List<long>();
            var split = Input.ToList().FindIndex(string.IsNullOrWhiteSpace);

            foreach (var line in Input.Skip(split + 1))
            {
                ingredientIds.Add(long.Parse(line));
            }
            return ingredientIds;
        }

        public static int FindFreshIngredientCount(IEnumerable<(long, long)> freshIdRanges, IEnumerable<long> ingredients)
        {
            var freshIngredients = new HashSet<long>();

            foreach (var ingredient in ingredients)
            {
                foreach (var range in freshIdRanges)
                {
                    if (ingredient >= range.Item1 && ingredient <= range.Item2)
                    {
                        freshIngredients.Add(ingredient);
                    }
                }
            }

            return freshIngredients.Count;
        }

        public static long GetTotalFreshIdCount(IEnumerable<(long, long)> ranges)
        {
            var orderedRanges = ranges.OrderBy(x => x.Item1)
                                      .ThenBy(x => x.Item2)
                                      .ToList();

            var mergedRanges = GetMergedRanges(orderedRanges);

            //Console.WriteLine($"{mergedRanges.Count} merged ranges found");

            long totalCount = 0;

            foreach (var range in mergedRanges)
            {
                //Console.WriteLine(range);
                totalCount += (range.Item2 - range.Item1) + 1;
            }

            return totalCount;
        }

        public static List<(long, long)> GetMergedRanges(List<(long Start, long End)> ranges)
        {
            var mergedRanges = new List<(long Start, long End)>();
            var current = ranges[0];

            for (int i = 1; i < ranges.Count; i++)
            {
                var next = ranges[i];

                if (next.Start <= current.End)
                {
                    current = (current.Start, Math.Max(current.End, next.End));
                }
                else
                {
                    mergedRanges.Add(current);
                    current = next;
                }
            }

            mergedRanges.Add(current);

            return mergedRanges;
        }
    }
}
