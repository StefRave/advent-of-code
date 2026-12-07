using System.Collections;

namespace AdventOfCode2026;

public class Day07 : IAdvent
{
    abstract record Instr(string Name);
    record AtInstr(string Name, V2 Pos) : Instr(Name);
    record FromInstr(string Name, V2 Delta, string From) : Instr(Name);
    record BetweenInstr(string Name, string A, string B) : Instr(Name);
    
    public void Run()
    {
        var input = Advent.ReadInputLines();

        var vars = new Dictionary<string, V2>();
        var notYet = Parse(input);

        V2 shovelPos = V2.V0;
        int diff = -1;
        while (true)
        {
            int startInstructions = notYet.Count;
            var toGo = notYet;
            notYet = new Queue<Instr>();
                
            while (toGo.Count > 0)
            {
                switch (toGo.Dequeue())
                {
                    case AtInstr at: vars[at.Name] = at.Pos; break;
                    case FromInstr from:
                        V2 pos;
                        if (vars.TryGetValue(from.From, out pos))
                            vars[from.Name] = pos + from.Delta;
                        else if (vars.TryGetValue(from.Name, out pos))
                            vars[from.From] = pos - from.Delta;
                        else
                            notYet.Enqueue(from);
                        break;
                    case BetweenInstr between:
                        bool hasA = vars.TryGetValue(between.A, out var posA);
                        bool hasB = vars.TryGetValue(between.B, out var posB);
                        bool hasF = vars.TryGetValue(between.Name, out var posF);
                        if (hasA && hasB && hasF)
                            ;
                        if (hasA && hasB)
                            vars[between.Name] = new V2((posA.x + posB.x) / 2, (posA.y + posB.y) / 2);
                        else if (hasF && hasB)
                            vars[between.A] = new V2(2 * posF.x - posB.x, 2 * posF.y - posB.y);
                        else if (hasF && hasA)
                            vars[between.B] = new V2(2 * posF.x - posA.x, 2 * posF.y - posA.y);
                        else
                            notYet.Enqueue(between);
                        break;
                }
            }

            if (notYet.Count == startInstructions)
                break;
        }
        
        if (vars.TryGetValue("SHOVEL", out shovelPos))
        {
            string answer1 = $"{shovelPos.x},{shovelPos.y}";
            Advent.AssertAnswer1(answer1, expected: "13254,10308", sampleExpected: "10185,13797");
        }
        if (vars.TryGetValue("X", out var xPos))
        {
            string answer2 = $"{xPos.x},{xPos.y}";
            Advent.AssertAnswer2(answer2, expected: "1", sampleExpected: "");
        }
    }

    private static Queue<Instr> Parse(string[] input)
    {
        var notYet = new Queue<Instr>();

        foreach (var line in input)
        {
            var match = Regex.Match(line, @"(\w+) is at (\w+),(\w+)");
            if (match.Success)
            {
                notYet.Enqueue(new AtInstr(match.Groups[1].Value,
                    new V2(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value))));
                continue;
            }
            match = Regex.Match(line, @"(\w+) is ([+-]\d+),([+-]\d+) from (\w+)");
            if (match.Success)
            {
                notYet.Enqueue(new FromInstr(match.Groups[1].Value,
                    new V2(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)),
                    match.Groups[4].Value));
                continue;
            }
            match = Regex.Match(line, @"(\w+) is between (\w+) and (\w+)");
            if (match.Success)
            {
                notYet.Enqueue(new BetweenInstr(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value));
                continue;
            }
            throw new Exception($"Unrecognized line: {line}");
        }

        return notYet;
    }
}
