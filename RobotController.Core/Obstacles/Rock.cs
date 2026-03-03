using RobotController.Core.Models;
using RobotController.Core.Robots;

namespace RobotController.Core.Obstacles;

public class Rock : IObstacle
{
    public Position Position { get; }

    public Rock(Position position)
    {
        Position = position;
    }

    public bool CanEnter(Robot robot) => false;

    public void OnEnter(Robot robot)
    {
        // Do nothing
    }
}