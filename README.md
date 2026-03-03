# Robot Controller Programming Assignment

## Overview

This project implements a robot navigation system that operates on a 2D grid of configurable size.  
The robot is initialized with a starting position and direction and executes a sequence of movement commands.

The system is designed to be extensible, allowing new obstacle types and robot behaviors to be added easily.

---

## Features

- 2D Grid with boundary protection
- Command-based navigation (`L`, `R`, `F`)
- Configurable topographical obstacles
- Extensible obstacle system using `IObstacle`
- Unit tests using xUnit
- Simple console application demo
- Clean separation of concerns (Grid, Robot, Controller)

---

## Commands

| Command | Description |
|---------|-------------|
| L | Turn left (90°) |
| R | Turn right (90°) |
| F | Move forward one space |

---

## Obstacle Types

### Rock
- Blocks movement
- Robot cannot enter the location

### Hole
- Teleports robot to a connected location
- Robot keeps same direction

### Spinner
- Rotates robot by a specified amount
- Rotation is in 90-degree increments

### Unknown Obstacle
- Robot cannot enter the location

---

## Architecture & Design Decisions

The solution follows clean design principles:

### Separation of Responsibilities

- **Grid**
  - Manages boundaries and obstacle lookup
- **Robot**
  - Maintains position and direction
  - Handles turning and forward movement logic
- **NavigationController**
  - Orchestrates command execution
- **IObstacle**
  - Defines obstacle behavior
  - Enables Open/Closed Principle

### Extensibility

New obstacles can be added by implementing:

```csharp
public class CustomObstacle : IObstacle