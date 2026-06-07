# RPower

RPower is our game development project built with .NET. We are three passionate junior developers:
- Quentin Cheze
- Axel de Gouyon
- Rayane Briki

The goal of this project is to improve our software development skills (architecture, UI, business logic, teamwork) while creating a playable and scalable game.

## Application Context

RPower is a customized version of the classic **Connect Four** game.

The game follows the traditional rules while introducing additional mechanics designed by the team to make matches more strategic and engaging.

The application was designed as an evolving project:
- first, a console version (business logic)
- then, a graphical interface integration
- finally, a persistence and advanced improvements phase

### Educational Objectives

- Apply OOP principles
- Design a clean and scalable software architecture
- Work as a team on a long-term project
- Implement a CI/CD pipeline
- Manage a complete project from design to delivery

### Project Schedule

- **Milestone 1 (March 28)**: design documents
- **Milestone 2 (May 16)**: console application + complete design
- **Milestone 3 (May 30)**: persistence + custom features
- **Milestone 4 (June 06)**: final functional application

## Development Context

### Technologies Used

- **Language:** C#
- **Framework:** .NET
- **UI:** XAML / MAUI

## Launch

### Prerequisites

- .NET SDK
- MAUI workload
- Git

### Useful Commands

Clone the project:
```bash
git clone link of the project
```

Restore dependencies:

```bash
dotnet restore "Sources/RPower/RPower.csproj"
```

Build the project:

```bash
dotnet build "Sources/RPower/RPower.csproj"
```

Run the application:

```bash
dotnet run --project "Sources/RPower/RPower.csproj"
```
