namespace AdventOfCode2026;

public class Day08 : IAdvent
{
    public void Run()
    {
        var input = Advent.ReadInputLines()
            .Select(line => line.Split(" ").Last())
            .ToArray();
        string seed = input[0];
        int passwordStart = int.Parse(input[1]);
        int passwordLength = int.Parse(input[2]);

        var answer1 = GetPassword(passwordStart);
        Advent.AssertAnswer1(answer1, expected: "wsqgsvgdwsvmtdws", sampleExpected: "dceacbed");

        var answer2 = GetPassword(passwordStart + 100000000000000);
        Advent.AssertAnswer2(answer2, expected: "qgmtddgvmtdwsqgm", sampleExpected: "edebcaac");
    

        string GetPassword(long startIndex)
        {
            string result = "";
            for (int i = 0; i < passwordLength; i++)
                result += GetSeedChar(i + startIndex - 1);

            return result;
        }

        long GetPrevIndex(long i)
        {
            long discriminant = 1 + 8L * i;
            long root = (long)(Math.Sqrt(discriminant) - 1) / 2;
            var rootIndex = i - (root * (root + 1) / 2);

            long result = root + root - rootIndex;
            return (result < seed.Length) ? result : GetPrevIndex(result - seed.Length);
        }

        char GetSeedChar(long index)
        {
            return seed[(int)GetPrevIndex(index - seed.Length)];
        }
    }
}
