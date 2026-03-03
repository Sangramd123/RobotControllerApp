using RobotController.Core.World;
using RobotController.Core.Models;
using RobotController.Core.Obstacles;

namespace RobotController.Core.Robots;

public class NavigationController
{
    private readonly Grid _grid;
    private readonly Robot _robot;

    public NavigationController(Grid grid, Robot robot)
    {
        _grid = grid;
        _robot = robot;
    }

    public void Execute(string commands)
    {
        foreach (var command in commands)
        {
            switch (command)
            {
                case 'F':
                    MoveForward();
                    break;
                case 'L':
                    _robot.TurnLeft();
                    break;
                case 'R':
                    _robot.TurnRight();
                    break;
                default:
                    throw new InvalidOperationException($"Invalid command: {command}");
            }
        }
    }

    private void MoveForward()
    {
        var nextPosition = _robot.GetNextPosition();

        if (!_grid.IsInside(nextPosition))
            return;

        var obstacle = _grid.GetObstacle(nextPosition);

        if (obstacle == null)
        {
            _robot.MoveTo(nextPosition);
            return;
        }

        if (!obstacle.CanEnter(_robot))
            return;

        _robot.MoveTo(nextPosition);
        obstacle.OnEnter(_robot);
    }
}