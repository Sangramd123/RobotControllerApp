using RobotController.Core.Models;
using RobotController.Core.Obstacles;

namespace RobotController.Core.World;

public class Grid
{
    private readonly int _width;
    private readonly int _height;
    private readonly Dictionary<Position, IObstacle> _obstacles;

    public Grid(int width, int height, IEnumerable<IObstacle> obstacles)
    {
        _width = width;
        _height = height;
        _obstacles = obstacles.ToDictionary(o => o.Position);
    }

    public bool IsInside(Position position)
    {
        return position.X >= 0 &&
               position.Y >= 0 &&
               position.X < _width &&
               position.Y < _height;
    }

    public IObstacle? GetObstacle(Position position)
    {
        return _obstacles.TryGetValue(position, out var obstacle)
            ? obstacle
            : null;
    }
}