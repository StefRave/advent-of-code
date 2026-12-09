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
        if (Advent.UseSampleData)
            return;

        // X is only determined by all instructions together, so step-by-step propagation can't reach it
        var xPos = Relax(Parse(input))["X"];
        string answer2 = $"{Math.Round(xPos[0])},{Math.Round(xPos[1])}";
        Advent.AssertAnswer2(answer2, expected: "16192,19655");
    }

    private static Dictionary<string, double[]> Relax(IEnumerable<Instr> instrs)
    {
        var list = instrs.ToList();
        var fixedPos = list.OfType<AtInstr>().ToDictionary(a => a.Name, a => new double[] { a.Pos.x, a.Pos.y });
        var pos = new Dictionary<string, double[]>(fixedPos);
        double[] P(string n) => pos.TryGetValue(n, out var p) ? p : pos[n] = [15000, 15000];
        double maxErr = 0;

        // Nudge the non-fixed locations so that sum(w * pos) == target holds
        void Fix((string name, double w)[] terms, double[] target)
        {
            var movable = terms.Where(t => !fixedPos.ContainsKey(t.name)).ToArray();
            double norm = movable.Sum(t => t.w * t.w);
            for (int i = 0; i < 2; i++)
            {
                double err = terms.Sum(t => t.w * P(t.name)[i]) - target[i];
                maxErr = Math.Max(maxErr, Math.Abs(err));
                foreach (var t in movable)
                    P(t.name)[i] -= err * t.w / norm;
            }
        }

        do
        {
            maxErr = 0;
            foreach (var instr in list)
                switch (instr)
                {
                    case FromInstr f: Fix([(f.Name, 1), (f.From, -1)], [f.Delta.x, f.Delta.y]); break;
                    case BetweenInstr b: Fix([(b.Name, 2), (b.A, -1), (b.B, -1)], [0, 0]); break;
                }
        } while (maxErr > 1e-3);
        return pos;
    }

    private static List<Instr> RelevantFor(string target, IEnumerable<Instr> instrs, Dictionary<string, V2> vars)
    {
        IEnumerable<string> Unknowns(Instr instr) =>
            (instr switch
            {
                AtInstr a => [a.Name],
                FromInstr f => [f.Name, f.From],
                BetweenInstr b => new[] { b.Name, b.A, b.B },
            }).Where(n => !vars.ContainsKey(n)).Distinct();

        // An unknown used by only one instruction just absorbs that instruction, so it can't help find the target
        var list = instrs.ToList();
        int before;
        do
        {
            before = list.Count;
            var counts = list.SelectMany(Unknowns).CountBy(n => n).ToDictionary();
            list = list.Where(i => Unknowns(i).All(n => n == target || counts[n] > 1)).ToList();
        } while (list.Count != before);

        var reached = new HashSet<string> { target };
        var result = new List<Instr>();
        bool grew = true;
        while (grew)
        {
            grew = false;
            foreach (var instr in list.Where(i => !result.Contains(i) && Unknowns(i).Any(reached.Contains)).ToList())
            {
                result.Add(instr);
                reached.UnionWith(Unknowns(instr));
                grew = true;
            }
        }
        return list.Where(result.Contains).ToList();
    }

    private static string Format(Instr instr, Dictionary<string, V2> vars)
    {
        string N(string name) => vars.TryGetValue(name, out var p) ? $"{p.x},{p.y}" : name;
        return instr switch
        {
            AtInstr a => $"{a.Name} is at {a.Pos.x},{a.Pos.y}",
            FromInstr f => $"{N(f.Name)} is {f.Delta.x:+0;-0;+0},{f.Delta.y:+0;-0;+0} from {N(f.From)}",
            BetweenInstr b => $"{N(b.Name)} is between {N(b.A)} and {N(b.B)}",
        };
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
