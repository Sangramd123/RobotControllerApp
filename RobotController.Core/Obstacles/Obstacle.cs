using RobotController.Core.Models;
using RobotController.Core.Robots;

namespace RobotController.Core.Obstacles;

public interface IObstacle
{
    Position Position { get; }

    bool CanEnter(Robot robot);

    void OnEnter(Robot robot);
}