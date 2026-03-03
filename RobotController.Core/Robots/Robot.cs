using RobotController.Core.Models;

namespace RobotController.Core.Robots;

public class Robot
{
    public Position Position { get; private set; }
    public Direction Direction { get; private set; }

    public List<Position> Path { get; } = new();

    public Robot(Position start, Direction direction)
    {
        Position = start;
        Direction = direction;
        Path.Add(start);
    }

    public void TurnLeft()
    {
        Direction = Direction switch
        {
            Direction.North => Direction.West,
            Direction.West => Direction.South,
            Direction.South => Direction.East,
            Direction.East => Direction.North,
            _ => Direction
        };
    }

    public void TurnRight()
    {
        Direction = Direction switch
        {
            Direction.North => Direction.East,
            Direction.East => Direction.South,
            Direction.South => Direction.West,
            Direction.West => Direction.North,
            _ => Direction
        };
    }

    public Position GetNextPosition()
    {
        return Direction switch
        {
            Direction.North => new Position(Position.X, Position.Y + 1),
            Direction.South => new Position(Position.X, Position.Y - 1),
            Direction.East => new Position(Position.X + 1, Position.Y),
            Direction.West => new Position(Position.X - 1, Position.Y),
            _ => Position
        };
    }

    public void MoveTo(Position newPosition)
    {
        Position = newPosition;
        Path.Add(newPosition);
    }
}