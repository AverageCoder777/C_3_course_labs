# God Class Game

## Overview
The God Class Game is a simple C# application that demonstrates the use of a "God Class" pattern through the implementation of a `GameEntity` class. This class encapsulates the logic and behavior of various game entities, including a Player, Loader, and Zombie. Each entity has its own attributes and behaviors, showcasing how they interact within the game.

## Project Structure
```
GodClassGame
├── src
│   ├── Program.cs
│   └── GameEntity.cs
├── GodClassGame.csproj
├── .gitignore
└── README.md
```

## Getting Started
To run the project, follow these steps:

1. **Clone the repository** (if applicable):
   ```
   git clone <repository-url>
   ```

2. **Navigate to the project directory**:
   ```
   cd GodClassGame
   ```

3. **Build the project**:
   ```
   dotnet build
   ```

4. **Run the application**:
   ```
   dotnet run --project src/GodClassGame.csproj
   ```

## Features
- **Player**: Represents the player character with attributes like health and the ability to talk and attack.
- **Loader**: Represents a game entity that can load resources or perform specific tasks.
- **Zombie**: Represents an enemy character with its own unique behaviors.

## Contributing
Contributions are welcome! Please feel free to submit a pull request or open an issue for any suggestions or improvements.

## License
This project is licensed under the MIT License. See the LICENSE file for more details.