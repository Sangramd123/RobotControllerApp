using RobotController.Core.Models;
using RobotController.Core.Robots;

namespace RobotController.Core.Obstacles;

public class Hole : IObstacle
{
    public Position Position { get; }
    private readonly Position _connectedPosition;

    public Hole(Position position, Position connectedPosition)
    {
        Position = position;
        _connectedPosition = connectedPosition;
    }

    public bool CanEnter(Robot robot) => true;

    public void OnEnter(Robot robot)
    {
        robot.MoveTo(_connectedPosition);
    }
}