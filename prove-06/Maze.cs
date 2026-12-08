namespace prove_06;

/// <summary>
/// Defines a maze using a dictionary mapping each (x,y) coordinate to
/// valid movements in the order left, right, up, down.
/// </summary>
public class Maze
{
    private readonly Dictionary<ValueTuple<int, int>, bool[]> _mazeMap;
    private int _currX = 1;
    private int _currY = 1;

    private Maze(Dictionary<ValueTuple<int, int>, bool[]> mazeMap)
    {
        _mazeMap = mazeMap;
    }

    public static Maze Build()
    {
        return new Maze(new()
        {
            { (1, 1), [false, true, false, true] },
            { (1, 2), [false, true, true, false] },
            { (1, 3), [false, false, false, false] },
            { (1, 4), [false, true, false, true] },
            { (1, 5), [false, false, true, true] },
            { (1, 6), [false, false, true, false] },
            { (2, 1), [true, false, false, true] },
            { (2, 2), [true, false, true, true] },
            { (2, 3), [false, false, true, true] },
            { (2, 4), [true, true, true, false] },
            { (2, 5), [false, false, false, false] },
            { (2, 6), [false, false, false, false] },
            { (3, 1), [false, false, false, false] },
            { (3, 2), [false, false, false, false] },
            { (3, 3), [false, false, false, false] },
            { (3, 4), [true, true, false, true] },
            { (3, 5), [false, false, true, true] },
            { (3, 6), [false, false, true, false] },
            { (4, 1), [false, true, false, false] },
            { (4, 2), [false, false, false, false] },
            { (4, 3), [false, true, false, true] },
            { (4, 4), [true, true, true, false] },
            { (4, 5), [false, false, false, false] },
            { (4, 6), [false, false, false, false] },
            { (5, 1), [true, true, false, true] },
            { (5, 2), [false, false, true, true] },
            { (5, 3), [true, true, true, true] },
            { (5, 4), [true, false, true, true] },
            { (5, 5), [false, false, true, true] },
            { (5, 6), [false, true, true, false] },
            { (6, 1), [true, false, false, false] },
            { (6, 2), [false, false, false, false] },
            { (6, 3), [true, false, false, false] },
            { (6, 4), [false, false, false, false] },
            { (6, 5), [false, false, false, false] },
            { (6, 6), [true, false, false, false] }
        });
    }

    public bool MoveLeft() => TryMove(0, -1, 0);
    public bool MoveRight() => TryMove(1, 1, 0);
    public bool MoveUp() => TryMove(2, 0, -1);
    public bool MoveDown() => TryMove(3, 0, 1);

    private bool TryMove(int direction, int changeX, int changeY)
    {
        if (!_mazeMap.TryGetValue((_currX, _currY), out var movements) ||
            !movements[direction])
            return false;

        _currX += changeX;
        _currY += changeY;
        return true;
    }

    public (int, int) GetStatus()
    {
        Console.WriteLine($"Current location (x={_currX}, y={_currY})");
        return (_currX, _currY);
    }
}
