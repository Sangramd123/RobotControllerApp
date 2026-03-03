using RobotController.Core.World;
using RobotController.Core.Models;
using RobotController.Core.Obstacles;
using RobotController.Core.Robots;
using Xunit;

namespace RobotController.Tests;

public class RobotTests
{
    [Fact]
    public void Robot_Should_Not_Move_Into_Rock()
    {
        var obstacles = new List<IObstacle>
        {
            new Rock(new Position(0, 1))
        };

        var grid = new Grid(5, 5, obstacles);
        var robot = new Robot(new Position(0, 0), Direction.North);
        var controller = new NavigationController(grid, robot);

        controller.Execute("F");

        Assert.Equal(new Position(0, 0), robot.Position);
    }

    [Fact]
    public void Robot_Should_Teleport_When_Falling_Into_Hole()
    {
        var obstacles = new List<IObstacle>
        {
            new Hole(new Position(0, 1), new Position(4, 4))
        };

        var grid = new Grid(5, 5, obstacles);
        var robot = new Robot(new Position(0, 0), Direction.North);
        var controller = new NavigationController(grid, robot);

        controller.Execute("F");

        Assert.Equal(new Position(4, 4), robot.Position);
    }

    [Fact]
    public void Robot_Should_Rotate_When_Entering_Spinner()
    {
        var obstacles = new List<IObstacle>
    {
        new Spinner(new Position(0, 1), 1)
    };

        var grid = new Grid(5, 5, obstacles);
        var robot = new Robot(new Position(0, 0), Direction.North);
        var controller = new NavigationController(grid, robot);

        controller.Execute("F");

        Assert.Equal(Direction.East, robot.Direction);
    }

    [Fact]
    public void Robot_Should_Not_Move_Outside_Grid()
    {
        var obstacles = new List<IObstacle>();

        var grid = new Grid(5, 5, obstacles);
        var robot = new Robot(new Position(0, 0), Direction.West);
        var controller = new NavigationController(grid, robot);

        controller.Execute("F");

        Assert.Equal(new Position(0, 0), robot.Position);
    }

    [Fact]
    public void Robot_Should_Rotate_Correctly()
    {
        var grid = new Grid(5, 5, new List<IObstacle>());
        var robot = new Robot(new Position(0, 0), Direction.North);
        var controller = new NavigationController(grid, robot);

        controller.Execute("R");

        Assert.Equal(Direction.East, robot.Direction);
    }
}