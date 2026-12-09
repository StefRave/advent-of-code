using CommandLine;

namespace AdventOfCode2026;
public class Day06 : IAdvent
{
    public V2[] allDirs = { new V2(1, 0), new V2(0, 1), new V2(-1, 0), new V2(0, -1) };
    
    public void Run()
    {
        var input = Advent.ReadInputLines()
            .Select(line => Regex.Matches(line, @"\d+").Select(m => int.Parse(m.Value)).ToArray())
            .ToArray();
        
        var connectionsPerPoint = GetConnectionsPerPoint(input);
        
        var pointsReduced = connectionsPerPoint.ToDictionary(p => p.Key, p => p.Value.ToHashSet());
        while (pointsReduced.Count > 1)
            pointsReduced = RemoveWithLessThanFourConnections(pointsReduced);

        
        int answer1 = pointsReduced.First().Key;
        Advent.AssertAnswer1(answer1, expected: 987, sampleExpected: 6);

        var con4 = connectionsPerPoint.Where(kv => kv.Value.Count == 4).ToArray();


        var twoAway = GetTwoAway(connectionsPerPoint);
        
        var corners = connectionsPerPoint.Where(kv => kv.Value.Count == 2).ToArray();;

        var pointPos = new Dictionary<int, V2>();
        var coordsKey = new Dictionary<V2, int>();
        int dirIndex = 0;
        var point = corners[0].Key;
        var pos = V2.V0;
        int? prevPoint = null;

        int index = 0;
        do
        {
            var pointConnections = connectionsPerPoint[point];

            pointPos[point] = pos;
            coordsKey[pos] = point;

            var horVert = pointConnections
                .Where(p => !pointPos.ContainsKey(p))
                .ToArray();
            if (horVert.Length == 0)
                break;
            var straight = prevPoint == null ? horVert : horVert
                .Where(p => !connectionsPerPoint[p].Any(n => n != point && connectionsPerPoint[prevPoint.Value].Contains(n)))
                .ToArray();
            if (straight.Length > 0)
                horVert = straight;
            else
            {
                dirIndex = (dirIndex + 1) % allDirs.Length;
                index = 0;
            }

            index++;
            prevPoint = point;
            point = horVert[0];
            pos = pos + allDirs[dirIndex];
        }
        while (true);
        
        var targets = Advent.UseSampleData
            ? new Dictionary<int, V2> { [1] = (11, 20), [2] = (10, 22), [3] = (12, 20) }
            : new Dictionary<int, V2> { [1] = (47, 30), [2] = (29, 59), [3] = (56, 35) };
        int queryId = Advent.UseSampleData ? 7 : 2026;

        Func<V2, V2>[] transforms =
        [
            p => new V2(p.x, p.y),
            p => new V2(-p.y, p.x),
            p => new V2(-p.x, -p.y),
            p => new V2(p.y, -p.x),
            p => new V2(-p.x, p.y),
            p => new V2(p.y, p.x),
            p => new V2(p.x, -p.y),
            p => new V2(-p.y, -p.x),
        ];

        V2 answer2 = V2.V0;
        foreach (var t in transforms)
        {
            var offset = targets[1] - t(pointPos[1]);
            if (targets.All(kv => t(pointPos[kv.Key]) + offset == kv.Value))
            {
                answer2 = t(pointPos[queryId]) + offset;
                break;
            }
        }

        Advent.AssertAnswer2($"{answer2.x},{answer2.y}", expected: "31,53", sampleExpected: "12,22");
    }

    private Dictionary<int, HashSet<int>> RemoveWithLessThanFourConnections(Dictionary<int, HashSet<int>> connectionsPerPoint)
    {
        var toRemove = connectionsPerPoint.Where(kv => kv.Value.Count < 4).Select(kv => kv.Key).ToHashSet();
        connectionsPerPoint = connectionsPerPoint.Where(kv => kv.Value.Count >= 4).ToDictionary(kv => kv.Key, kv => kv.Value);
        
        foreach (var hash in connectionsPerPoint.Values)        
            hash.RemoveWhere(toRemove.Contains);
        
        return connectionsPerPoint;
    }

    private static Dictionary<int, HashSet<int>> GetConnectionsPerPoint(int[][] input)
    {
        var connectionsPerPoint = new Dictionary<int, HashSet<int>>();
        foreach (var line in input)
        {
            var from = line[0];
            foreach (var to in line.Skip(1))
            {
                if (!connectionsPerPoint.ContainsKey(to))
                    connectionsPerPoint[to] = new HashSet<int>();
                connectionsPerPoint[to].Add(from);
                
                if (!connectionsPerPoint.ContainsKey(from))
                    connectionsPerPoint[from] = new HashSet<int>();
                connectionsPerPoint[from].Add(to);
            }
        }

        return connectionsPerPoint;
    }

    private static Dictionary<int, HashSet<int>> GetTwoAway(Dictionary<int, HashSet<int>> connectionsPerPoint)
    {
        var clone = connectionsPerPoint.ToDictionary(pair => pair.Key, pair => pair.Value.ToHashSet());
        var twoAway = clone.Keys.ToDictionary(key => key, key => new HashSet<int>());
        foreach (var kv in clone)
        {
            var key = kv.Key;
            var directConnections = kv.Value;
            foreach (var direct in directConnections)
            {
                twoAway[key].UnionWith(clone[direct]);
            }
            twoAway[key].Remove(key);
        }

        return twoAway;
    }
}

public record V2(int x, int y)
{
    public readonly static V2 V0 = (0, 0);
    public static V2 operator -(V2 a, V2 b) => new V2(a.x - b.x, a.y - b.y);
    public static V2 operator +(V2 a, V2 b) => new V2(a.x + b.x, a.y + b.y);

    public static implicit operator V2((int x, int y) t) => new V2(t.x, t.y);
    public int ManhattanDistance => Math.Abs(x) + Math.Abs(y);
}
