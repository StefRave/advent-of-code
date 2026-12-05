namespace AdventOfCode2026;

public class Day04 : IAdvent
{
    public void Run()
    {
        var lines = Advent.ReadInputLines();
        int answer1 = 0;

        foreach (var untrimmed in lines)
            answer1 += DetectPatternSize(untrimmed);
        
        Advent.AssertAnswer1(answer1, expected: 7987, sampleExpected: 16);

        int answer2 = DetectPatternSize(string.Join("", lines));
        Advent.AssertAnswer2(answer2, expected: 2, sampleExpected: 16);
    }

    private int DetectPatternSize(string untrimmed)
    {
        var line = untrimmed.TrimStart('?').TrimEnd('?');
        for (int patternSize = 1; true; patternSize++)
        {
            bool success = IsPattern(patternSize, line);
            if (success)
            {
                Console.WriteLine($"{patternSize}: {untrimmed}");
                return patternSize;
            }
        }
    }

    private bool IsPattern(int patternSize, string line)
    {
        for (int i = 0; i < patternSize; i++)
        {
            char? c = null;
            for (int p = i; p < line.Length; p += patternSize)
            {
                if (line[p] == '?')
                    continue;
                if (c != null && c != line[p])
                    return false;
                c ??= line[p];
            }
        }

        return true;
    }
}
