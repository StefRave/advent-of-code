namespace AdventOfCode2026;

public class Day02 : IAdvent
{
    private string stations = "roygbv";
    public void Run()
    {
        string input = Advent.ReadInputLines()[0];

        var answer1 = CalculateDistance(input);
        Advent.AssertAnswer1(answer1, expected: 3415, sampleExpected: 21);

        var stationsIndexed = (stations[1..] + stations[0])
            .Index()
            .ToDictionary(i => i.Item, i => i.Index);
        string inputSorted = string.Join("", input
            .Select(c => (c, index: stationsIndexed[c]))
            .OrderByDescending(ci => ci.index)
            .Select(ci => ci.c));
        int answer2 = CalculateDistance(inputSorted);
        Advent.AssertAnswer2(answer2, expected: 5467, sampleExpected: 33);
    }

    private int CalculateDistance(string input)
    {
        int currentIndex = 0;
        int answer1 = 0;
        foreach (var station in input)
        {
            do
            {
                currentIndex = (currentIndex + 1) % stations.Length;
                answer1++;
            } while (stations[currentIndex] != station);
            
        }

        return answer1;
    }
}
