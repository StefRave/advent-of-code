namespace AdventOfCode2026;

public class Day10 : IAdvent
{
    public void Run()
    {
        var input = Advent.ReadInput().SplitByDoubleNewLine();
        
        
        long answer1 = 1;
        foreach (var maze in input)
        {
            int count = Solve1(maze);
            Console.WriteLine($"1: {count} maze is {count}.");
            answer1 *= count;
        }
        Advent.AssertAnswer1(answer1, expected: 27845836800, sampleExpected: 48384);

        long answer2 = 1;
        foreach (var maze in input)
        {
            int count = Solve2(maze);
            Console.WriteLine($"2: {count} maze is {count}.");
            answer2 *= count;
        }
        Advent.AssertAnswer2(answer2, expected: 684968400, sampleExpected: 11424);
    }
    
    
    private int Solve2(string mazeInput)
    {
        var directions = new (int dy, int dx)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };

        var maze = mazeInput.SplitByNewLine();
        var starts = FindInMaze(maze, '@').ToArray();

        return Solve2Part(starts);

        int Solve2Part((int y, int x)[] starts)
        {
            var visited = new HashSet<(int y, int x)[]>(new ArrayComparer()) { starts };
            var queue = new Queue<((int y, int x)[] poses, int distance)>();
            queue.Enqueue((starts, 1));
            while (queue.Count > 0)
            {
                var (poses, distance) = queue.Dequeue();
                if (poses.All(pos => maze[pos.y][pos.x] == 'S'))
                    return distance - 1;
                foreach (var (dy, dx) in directions)
                {
                    var newPoses = new (int y, int x)[poses.Length];
                    bool canMove = false;
                    for (int i = 0; i < poses.Length; i++)
                    {
                        var pos = poses[i];
                        newPoses[i] = pos;
                        var newPos = (y: pos.y + dy, x: pos.x + dx);

                        if (newPos.y >= 0 && newPos.y < maze.Length &&
                            newPos.x >= 0 && newPos.x < maze[newPos.y].Length &&
                            maze[newPos.y][newPos.x] != '#')
                        {
                            canMove = true;
                            newPoses[i] = newPos;
                        }
                    }

                    if (canMove)
                        if (visited.Add(newPoses))
                            queue.Enqueue((newPoses, distance + 1));
                }
            }
            throw new Exception("No path found from start to end.");
        }
    }

    private sealed class ArrayComparer : IEqualityComparer<(int y, int x)[]>
    {
        public bool Equals((int y, int x)[] x, (int y, int x)[] y) =>
            ReferenceEquals(x, y) ||
            (x is not null && y is not null && x.AsSpan().SequenceEqual(y));

        public int GetHashCode((int y, int x)[] positions)
        {
            var hash = new HashCode();
            foreach (var position in positions)
                hash.Add(position);
            return hash.ToHashCode();
        }
    }
    
    private int Solve1(string mazeInput)
    {
        var directions = new (int dy, int dx)[] { (-1, 0), (1, 0), (0, -1), (0, 1) };

        var maze = mazeInput.SplitByNewLine();
        var mazeDistance = new int[maze.Length, maze[0].Length];
        var starts = FindInMaze(maze, '@');
        
        
        return starts.Sum(start => SolvePart(start));

        int SolvePart((int y, int x) start)
        {
            var queue = new Queue<((int y, int x) pos, int distance)>();
            queue.Enqueue((start, 1));
            while (queue.Count > 0)
            {
                var (pos, distance) = queue.Dequeue();
                if (maze[pos.y][pos.x] == 'S')
                    return distance - 1;
                foreach (var (dy, dx) in directions)
                {
                    var newPos = (y: pos.y + dy, x: pos.x + dx);
                    if (newPos.y >= 0 && newPos.y < maze.Length && newPos.x >= 0 && newPos.x < maze[0].Length && maze[newPos.y][newPos.x] != '#' && mazeDistance[newPos.y, newPos.x] == 0)
                    {
                        if (maze[newPos.y][newPos.x] == '#')
                            continue;
                        if (mazeDistance[newPos.y, newPos.x] != 0)
                            continue;
                        mazeDistance[newPos.y, newPos.x] = distance + 1;
                        queue.Enqueue((newPos, distance + 1));
                    }
                }
            }
            throw new Exception("No path found from start to end.");
        }
    }

    private IEnumerable<(int y, int x)> FindInMaze(string[] maze, char c)
    {
        for (int y = 0; y < maze.Length; y++)
            for (int x = 0; x < maze[y].Length; x++)
                if (maze[y][x] == c)
                    yield return (y, x);
    }
}
