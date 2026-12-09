using System.Threading.Channels;

namespace AdventOfCode2026;

public class Day09 : IAdvent
{
    enum State { Open, Close, Free}

    [Flags]
    enum TileOptions
    {
        Down = 1 << 0,
        Up = 1 << 1,
        Left = 1 << 2,
        Right = 1 << 3,
        All = Down | Up | Left | Right
    }

    public void Run()
    {
        var tileCost = new Dictionary<char, int>
        {
            ['.'] = 0,
            ['#'] = 0,
            ['|'] = 2,
            ['-'] = 3,
            ['F'] = 5,
            ['7'] = 7,
            ['L'] = 11,
            ['J'] = 13,
        };
        var input = Advent.ReadInputLines();
        var map = new Dictionary<(int x, int y), TileOptions>();
        for (int y = 0; y < input.Length; y++)
        for (int x = 0; x < input[y].Length; x++)
            map[(x, y)] = TileOptions.All;
        
        for (int y = 0; y < input.Length; y++)
        for (int x = 0; x < input[y].Length; x++)
        {
            var c = input[y][x];
            if (c == '#')
                RemoveOptions(x, y, TileOptions.All);
            else if (c == '|')
                RemoveOptions(x, y, TileOptions.Left | TileOptions.Right);
            else if (c == '-')
                RemoveOptions(x, y, TileOptions.Up | TileOptions.Down);
            else if (c == 'F')
                RemoveOptions(x, y, TileOptions.Up | TileOptions.Left);
            else if (c == '7')
                RemoveOptions(x, y, TileOptions.Up | TileOptions.Right);
            else if (c == 'L')
                RemoveOptions(x, y, TileOptions.Down | TileOptions.Left);
            else if (c == 'J')
                RemoveOptions(x, y, TileOptions.Down | TileOptions.Right);
        }

        RemoveOptionsLoop();
        
        void RemoveOptionsLoop()
        {
            bool changed = true;
            while (changed)
            {
                changed = false;
                CalculateCost(input, map, tileCost);
                Console.WriteLine();

                for (int y = 0; y < input.Length; y++)
                for (int x = 0; x < input[y].Length; x++)
                {
                    var c = Get(x, y);
                    TileOptions toRemove = 0;

                    if (!Get(x - 1, y).HasFlag(TileOptions.Right))
                        toRemove |= TileOptions.Left;
                    if (!Get(x + 1, y).HasFlag(TileOptions.Left))
                        toRemove |= TileOptions.Right;
                    if (!Get(x, y - 1).HasFlag(TileOptions.Down))
                        toRemove |= TileOptions.Up;
                    if (!Get(x, y + 1).HasFlag(TileOptions.Up))
                        toRemove |= TileOptions.Down;

                    toRemove |= RemoveUnknownAsNextAllows(x, y, TileOptions.Right | TileOptions.Left);
                    toRemove |= RemoveUnknownAsNextAllows(x, y, TileOptions.Up | TileOptions.Down);
                    toRemove |= RemoveUnknownAsNextAllows(x, y, TileOptions.Right | TileOptions.Up);
                    toRemove |= RemoveUnknownAsNextAllows(x, y, TileOptions.Right | TileOptions.Down);
                    toRemove |= RemoveUnknownAsNextAllows(x, y, TileOptions.Left | TileOptions.Up);
                    toRemove |= RemoveUnknownAsNextAllows(x, y, TileOptions.Left | TileOptions.Down);

                    changed |= RemoveOptions(x, y, toRemove);
                }
            }
        }

        bool RemoveOptions(int x, int y, TileOptions options)
        {
            if (x < 0 || y < 0 || y >= input.Length || x >= input[y].Length)
                return false;
            var c = map[(x, y)];
            var tileOptions = c & ~options;
            if (tileOptions == c)
                return false;

            map[(x, y)] = tileOptions;
            if ((options & TileOptions.Left) != 0)
                RemoveOptions(x - 1, y, TileOptions.Right);
            if ((options & TileOptions.Right) != 0)
                RemoveOptions(x + 1, y, TileOptions.Left);
            if ((options & TileOptions.Up) != 0)
                RemoveOptions(x, y - 1, TileOptions.Down);
            if ((options & TileOptions.Down) != 0)
                RemoveOptions(x, y + 1, TileOptions.Up);

            return true;
        }


        // Draw
        var answer1 = CalculateCost(input, map, tileCost);
        Advent.AssertAnswer1(answer1, expected: "7948364570", sampleExpected: 1853455);

        int totalLoopSize = input.SelectMany(x => x).Count(c => c != '#');

        void RemoveOptionsUsingLoop()
        {
            // find edges that may form a loop
            for (int y = 0; y < input.Length; y++)
            for (int x = 0; x < input[y].Length; x++)
            {
                var ta = Get(x, y);
                var tb = Get(x + 1, y);
                if (BitOperations.PopCount((uint)ta) >= 3 &&
                    BitOperations.PopCount((uint)tb) >= 3 &&
                    ta.HasFlag(TileOptions.Right) &&
                    tb.HasFlag(TileOptions.Left))
                {
                    var (ca, da) = GetDecidedCoord(x, y, ta & ~TileOptions.Right);
                    var (cb, db) = GetDecidedCoord(x + 1, y, tb & ~TileOptions.Left);
                    if (ca != default && cb != default)
                    {
                        int loopSize = WalkLoop(ca, da, cb);

                        if (loopSize < totalLoopSize && loopSize > 0)
                        {
                            RemoveOptions(x, y, TileOptions.Right);
                            RemoveOptions(x + 1, y, TileOptions.Left);
                        }
                    }
                }

                tb = Get(x, y + 1);
                if (BitOperations.PopCount((uint)ta) >= 3 &&
                    BitOperations.PopCount((uint)tb) >= 3 &&
                    ta.HasFlag(TileOptions.Down) &&
                    tb.HasFlag(TileOptions.Up))
                {
                    var (ca, da) = GetDecidedCoord(x, y, ta & ~TileOptions.Down);
                    var (cb, db) = GetDecidedCoord(x, y + 1, tb & ~TileOptions.Up);
                    if (ca != default && cb != default)
                    {
                        int loopSize = WalkLoop(ca, da, cb);

                        Console.WriteLine($"Found vertical edge at ({x}, {y}) {da}, {db} {loopSize}");
                        if (loopSize < totalLoopSize && loopSize > 0)
                        {
                            RemoveOptions(x, y, TileOptions.Down);
                            RemoveOptions(x, y + 1, TileOptions.Up);
                        }
                    }
                }
            }
        }

        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        RemoveOptionsUsingLoop();
        RemoveOptionsLoop();
        
        var answer2 = CalculateCost(input, map, tileCost);

        Advent.AssertAnswer2(answer2, expected: "8651487363", sampleExpected: "2663193");

        TileOptions Get(int x, int y) => map.GetValueOrDefault((x, y), (TileOptions)0);

        ((int x, int y) pos, TileOptions dir) GetDecidedCoord(int x, int y, TileOptions side)
        {
            for (var i = TileOptions.Down; i <= TileOptions.Right; i = (TileOptions)((int)i * 2))
            {
                if (!side.HasFlag(i))
                    continue;

                (int x, int y) pos = i switch
                {
                    TileOptions.Down => (x, y + 1),
                    TileOptions.Up => (x, y - 1),
                    TileOptions.Left => (x - 1, y),
                    TileOptions.Right => (x + 1, y),
                    _ => throw new NotImplementedException()
                };
                var c = Get(pos.x, pos.y);
                bool isDecided = BitOperations.PopCount((uint)c) == 2;
                if (isDecided)
                    return (pos, i);
            }

            return default;
        }
        
        bool IsDoneAndHas(int x, int y, TileOptions options)
        {
            var o = Get(x, y);
            return BitOperations.PopCount((uint)o) == 2 && o.HasFlag(options);
        }

        TileOptions RemoveUnknownAsNextAllows(int x, int y, TileOptions sides)
        {
            for (TileOptions i = TileOptions.Down; i <= TileOptions.Right; i = (TileOptions)((int)i * 2))
            {
                if (!sides.HasFlag(i))
                    continue;

                (int x, int y) pos = i switch
                {
                    TileOptions.Down => (x, y + 1),
                    TileOptions.Up => (x, y - 1),
                    TileOptions.Left => (x - 1, y),
                    TileOptions.Right => (x + 1, y),
                    _ => throw new NotImplementedException()
                };
                var c = Get(pos.x, pos.y);
                bool isDecided = BitOperations.PopCount((uint)c) == 2;
                if (!isDecided || !c.HasFlag(Swap(i)))
                    return 0;
            }
            return TileOptions.All ^ sides;
        }

        TileOptions Swap(TileOptions t)
        {
            return t switch
            {
                TileOptions.Down => TileOptions.Up,
                TileOptions.Up => TileOptions.Down,
                TileOptions.Left => TileOptions.Right,
                TileOptions.Right => TileOptions.Left,
                _ => throw new NotImplementedException()
            };
        }
        
        int WalkLoop((int x, int y) posA, TileOptions dirA, (int x, int y) posB)
        {
            int loopSize = 0;
            var p = posA;
            var d = dirA;
            while (p != posB)
            {
                var ta = Get(p.x, p.y);
                if (BitOperations.PopCount((uint)ta) != 2)
                    return 0;
                loopSize++;
                d = ta & ~Swap(d);
                p = d switch
                {
                    TileOptions.Down => (p.x, p.y + 1),
                    TileOptions.Up => (p.x, p.y - 1),
                    TileOptions.Left => (p.x - 1, p.y),
                    TileOptions.Right => (p.x + 1, p.y),
                    _ => throw new NotImplementedException()
                };
            }
            return loopSize;
        }
    }

    private static long CalculateCost(string[] input, Dictionary<(int x, int y), TileOptions> map, Dictionary<char, int> tileCost)
    {
        long answer1 = 0;
        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                var c = map[(x, y)];
                var d = '.';
                if (c == 0)
                    d = '#';
                else if (c == (TileOptions.Left | TileOptions.Right))
                    d = '-';
                else if (c == (TileOptions.Up | TileOptions.Down))
                    d = '|';
                else if (c == (TileOptions.Up | TileOptions.Left))
                    d = '┘';
                else if (c == (TileOptions.Up | TileOptions.Right))
                    d = '└';
                else if (c == (TileOptions.Down | TileOptions.Left))
                    d = '┐';
                else if (c == (TileOptions.Down | TileOptions.Right))
                    d = '┌';
                else if (c == TileOptions.All)
                    d = '.';
                else
                    d = Convert.ToString((int)c, 16)[0];

                var at = d switch
                {
                    '┘' => 'J',
                    '└' => 'L',
                    '┐' => '7',
                    '┌' => 'F',
                    '|' => '|',
                    '-' => '-',
                    '#' => '#',
                    _ => '.'
                };
                int tilePrice = tileCost[at];
                answer1 += tilePrice * (1 + y + 1000L * x);

                Console.Write(d);
            }    
            Console.WriteLine();
        }

        return answer1;
    }
}
