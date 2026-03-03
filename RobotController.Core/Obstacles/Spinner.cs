using RobotController.Core.Models;
using RobotController.Core.Robots;

namespace RobotController.Core.Obstacles;

public class Spinner : IObstacle
{
    public Position Position { get; }
    private readonly int _rotationSteps;

    public Spinner(Position position, int rotationSteps)
    {
        Position = position;
        _rotationSteps = rotationSteps;
    }

    public bool CanEnter(Robot robot) => true;

    public void OnEnter(Robot robot)
    {
        for (int i = 0; i < _rotationSteps; i++)
        {
            robot.TurnRight();
        }
    }
}