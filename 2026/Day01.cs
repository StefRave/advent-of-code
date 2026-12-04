using FluentAssertions;

namespace AdventOfCode2026;

public class Day01 : IAdvent
{
    public void Run()
    {
        var input = Advent.ReadInputLines().Select(long.Parse).ToArray();
        var grouped = input
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Select(g => g.Key)
            .ToArray();
        var answer1 = grouped
            .Take(3)
            .Aggregate(1L, (x, y) => x * y);

        Advent.AssertAnswer1(answer1, expected: 689672100, sampleExpected: 186276);

        var answer2 = grouped
            .Reverse()
            .Take(3)
            .Aggregate(1L, (x, y) => x * y);
        Advent.AssertAnswer2(answer2, expected: 157068288, sampleExpected: 193050);
    }
}
