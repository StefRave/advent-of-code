namespace AdventOfCode2026;

public class Day03 : IAdvent
{
    public void Run()
    {
        var input = Advent.ReadInputLines();
        int answer1 = 0;
        int answer2 = 0;
        for (int y = 0; y < input.Length; y++)
        {
            var line = input[y];
            for (int x = 0; x < line.Length; x++)
            {
                for (int r = 1; r < Math.Min(input.Length - y, line.Length - x); r++)
                {
                    int maxDev = Math.Min(x, input.Length - 1 - y - r);
                    for (int ry = 0; ry <= maxDev; ry++)
                    {
                        bool tl = input[y][x] == '#';
                        bool tr = input[y + ry][x + r] == '#';
                        bool br = input[y + ry + r][x + r - ry] == '#';
                        bool bl = input[y + r][x - ry] == '#';
                        if (tl && tr && bl && br)
                        {
                            if (ry == 0)
                                answer1++;
                            answer2++;
                        }
                    }
                }
            }
        }
        Advent.AssertAnswer1(answer1, expected: 270, sampleExpected: 30);
        Advent.AssertAnswer2(answer2, expected: 821, sampleExpected: 50);
    }
}
