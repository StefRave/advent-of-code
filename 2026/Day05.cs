using System.Collections;

namespace AdventOfCode2026;

public class Day05 : IAdvent
{
    public void Run()
    {
        string[] input = Regex.Matches(Advent.ReadInput(), @"\[.*?\]")
            .Select(m => m.Value[1..^1])
            .ToArray();
        var functions = new List<Func<string, string>>();

        foreach (var instr in input)
        {
            var ints = Regex.Matches(instr, @"\d+")
                .Select(m => int.Parse(m.Value))
                .ToArray();
            if (instr.Length == 1)
                functions.Add(value => ExecuteAppend(value, instr));
            else if (instr[0] == '*')
                functions.Add(value => ExcecuteMultiply(value, ints[0]));
            else if (instr[0] == '/')
                functions.Add(value => ExecuteDivide(value, ints[0]));
            else if (instr[1] == '-')
                functions.Add(value => ExecuteReplace(value, instr[0], instr[^1]));
            else if (instr == "oct")
                functions.Add(value => ExecuteToOctal(value));
            else if (instr == "bksp")
                functions.Add(value => ExecuteBackspace(value));
        }

        int answer1 = GetAllPosibleNumbers(3).Sum();
        Advent.AssertAnswer1(answer1, expected: 25131, sampleExpected: 4268);

        long answer2 = GetAllPosibleNumbers(1000).Select(v => (long)v).Sum();
        Advent.AssertAnswer2(answer2, expected: 40235559, sampleExpected: 35332647);


        int[] GetAllPosibleNumbers(int maxIterations)
        {
            var hashSet = new HashSet<int>();
            var queue = new Queue<(string Value, int Iteration)>();

            queue.Enqueue(("0", 0));

            while (queue.TryDequeue(out var state))
            {
                if (state.Iteration > maxIterations)
                    continue;
                if (!hashSet.Add(int.Parse(state.Value)))
                    continue;

                foreach (var func in functions)
                {
                    string newValue = func(state.Value);
                    if (newValue.Length > 4)
                        continue;
                    queue.Enqueue((newValue, state.Iteration + 1));
                }
            }

            return hashSet.ToArray();
        }
    }

    private string ExcecuteMultiply(string value, int i) => (long.Parse(value) * i).ToString();

    private string ExecuteDivide(string value, int i) => (long.Parse(value) / i).ToString();

    private string ExecuteReplace(string value, char c, char c1) => value.Replace(c, c1);

    private string ExecuteToOctal(string value) => Convert.ToString(long.Parse(value), 8);

    private string ExecuteBackspace(string value) => value.Length <= 1 ? "0" : value[..^1];

    string? ExecuteAppend(string value, string digit)
    {
        if (value == "0")
            value = digit;
        else
            value += digit;
        return value;
    }
}
