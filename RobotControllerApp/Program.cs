using RobotController.Core.World;
using RobotController.Core.Models;
using RobotController.Core.Obstacles;
using RobotController.Core.Robots;

var obstacles = new List<IObstacle>
{
    new Rock(new Position(2, 2)),
    new Hole(new Position(1, 1), new Position(4, 4)),
    new Spinner(new Position(3, 3), 1)
};

var grid = new Grid(5, 5, obstacles);
var robot = new Robot(new Position(0, 0), Direction.North);
var controller = new NavigationController(grid, robot);

controller.Execute("LFFFRFFLFFFFRLFFFR");

Console.WriteLine($"Final Position: ({robot.Position.X}, {robot.Position.Y})");
Console.WriteLine($"Final Direction: {robot.Direction}");
Console.WriteLine("\nTraversal Path:");
foreach (var pos in robot.Path)
{
    Console.WriteLine(pos);
}