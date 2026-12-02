namespace AdventOfCode2026;

[Day(2026, 1)]
public sealed class Day1 : Day.NewLineSplitParsed<int>
{
    public override object ExecutePart1()
    {
        var IDs = new int[1000];

        foreach(var i in Input)
        {
            IDs[i] += 1;
        }

        var top = new List<int>();
        foreach(var _ in Enumerable.Range(1, 3))
        {
            var mostCommonId = IDs.ToList().IndexOf(IDs.Max());
            top.Add(mostCommonId);
            IDs[mostCommonId] = int.MinValue;
        }

        return top[0] * top[1] * top[2];
    }

    public override object ExecutePart2()
    {
        var IDs = new int[1000];

        foreach (var i in Input)
        {
            IDs[i] += 1;
        }

        foreach (var i in Enumerable.Range(0, IDs.Length - 1))
        {
            if (IDs[i] == 0)
            {
                IDs[i] = int.MaxValue;
            }
        }

        var bottom = new List<int>();
        foreach (var _ in Enumerable.Range(1, 3))
        {
            var mostCommonId = IDs.ToList().IndexOf(IDs.Min());
            bottom.Add(mostCommonId);
            IDs[mostCommonId] = int.MaxValue;
        }

        return bottom[0] * bottom[1] * bottom[2];
    }
}
