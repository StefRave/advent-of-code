#nullable enable
namespace AdventOfCode2026;

public class Day11 : IAdvent
{
    record Item(bool PlusAcc, long Number, bool Conditional, bool Gt, long ConditionalNumber);

    public void Run()
    {
        var input = Advent.ReadInputLines()
            .Select(line =>
            {
                var parts = line[6..].Split(' ');
                bool plusacc;
                long number;
                bool conditional;
                bool gt = false;
                long conditionalNumber = 0;
                if (!long.TryParse(parts[0], out number))
                    number = long.Parse(parts[2]);
                plusacc = parts[1] == "+";
                conditional = parts.Length > 3;
                if (conditional)
                {
                    gt = parts[5] == ">";
                    conditionalNumber = long.Parse(parts[6]);
                }
                return new Item(plusacc, number, conditional, gt, conditionalNumber);
            })
            .ToArray();

        var answer1 = Calc(2026, input);
        Advent.AssertAnswer1(answer1, expected: 14149136, sampleExpected: 3545);

        var results = new List<Range>([new Range(2026, 2026)]);
        foreach (var item in input.Reverse())
        {
            var newResults = new List<Range>();
            foreach (var range in results)
            {
                var calc = item.PlusAcc
                    ? new Range(range.Min - item.Number, range.Max - item.Number)
                    : new Range(item.Number - range.Max, item.Number - range.Min);

                if (!item.Conditional)
                {
                    newResults.Add(calc);
                }
                else
                {
                    var (skip, execute) = item.Gt
                        ? (new Range(long.MinValue, item.ConditionalNumber), new Range(item.ConditionalNumber + 1, long.MaxValue))
                        : (new Range(item.ConditionalNumber, long.MaxValue), new Range(long.MinValue, item.ConditionalNumber - 1));
                    if (range.Intersect(skip) is { } unchanged)
                        newResults.Add(unchanged);
                    if (calc.Intersect(execute) is { } executed)
                        newResults.Add(executed);
                }
            }

            results = Merge(newResults);
        }

        long answer2 = results.Sum(r => r.Max - r.Min + 1);
        Advent.AssertAnswer2(answer2, expected: 128582293467940, sampleExpected: 40);

        long Calc(long n, Item[] items)
        {
            foreach (var item in items)
            {
                if (item.Conditional)
                {
                    if (CantExecuteCondition(item, n))
                        continue;
                }
                n = item.PlusAcc ? item.Number + n : item.Number - n;
            }

            return n;
        }
    }

    record Range(long Min, long Max)
    {
        public Range? Intersect(Range other)
        {
            var r = new Range(Math.Max(Min, other.Min), Math.Min(Max, other.Max));
            return r.Min <= r.Max ? r : null;
        }

        public override string ToString() => Min == Max ? $"{Min}" : $"{Min}..{Max}";
    }

    private static List<Range> Merge(List<Range> ranges)
    {
        var merged = new List<Range>();
        foreach (var r in ranges.OrderBy(r => r.Min))
        {
            if (merged.Count > 0 && r.Min <= merged[^1].Max + 1)
                merged[^1] = merged[^1] with { Max = Math.Max(merged[^1].Max, r.Max) };
            else
                merged.Add(r);
        }
        return merged;
    }

    private static bool CantExecuteCondition(Item item, long n)
    {
        if (item.Gt && n <= item.ConditionalNumber)
            return true;
        else if (!item.Gt && n >= item.ConditionalNumber)
            return true;
        return false;
    }
}