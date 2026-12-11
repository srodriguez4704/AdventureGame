# Adventure Game

A text-based dungeon exploration game implemented in **C# / .NET 8** for an object-oriented programming course.

Explore rooms, collect and drop items, illuminate dark passages, open locked doors, activate levers, recover from Goblin encounters, and locate the Treasure to win.

## Requirements
- .NET 8 SDK

## Run

```bash
dotnet run --project src/AdventureGame/AdventureGame.csproj
```

## Test

```bash
dotnet test tests/AdventureGame.Tests/AdventureGame.Tests.csproj
```

Tests cover the dungeon connections, inventory and identity, Grue precedence, room illumination, door keys, lever persistence, Goblin outcomes, Potion healing, chest unlocking, victory, and QUIT. GitHub Actions also runs the build and tests on every push.

## Commands

| Command | Purpose |
| --- | --- |
| `LOOK` | Inspect the visible room |
| `GO NORTH/SOUTH/EAST/WEST` | Try to move |
| `TAKE <item>` | Pick up an item |
| `DROP <item>` | Leave an item in the current room |
| `INVENTORY` | List carried items |
| `USE LAMP` | Toggle a carried Lamp |
| `USE POTION` | Restore health if wounded |
| `USE WEAPON ON GOBLIN` | Defeat a Goblin in the current room |
| `OPEN <object>` | Try to open a Door or Treasure Chest |
| `INTERACT LEVER` | Enable a previously unavailable passage |
| `QUIT` | Leave the game |

Commands ignore letter case. Multiword item/object names are supported.

## Gameplay notes

The player starts at Entrance. Gallery contains a Lamp and collectible objects. Archive is dark and has an Iron Key for the locked Iron Door. Storage contains the Lever and Weapon. Workshop contains a Goblin guarding the route to Inner Hall and a Potion. An optional, unlocked Wooden Door leads from Storage to a Supply Closet. Inner Hall contains the Chest Key and a locked Treasure Chest holding the Treasure. Victory occurs only when the Treasure is **taken**, not merely when the chest is opened.

A room with no light is dangerous: a well-formed gameplay attempt invokes the Grue hazard even if the requested action would otherwise fail. Returning along the actual entry route and turning on a carried, switched-off Lamp are safe exceptions. `QUIT` is safe too.

## Project layout

```text
src/AdventureGame/
  AdventureGame.csproj
  Program.cs
  Game.cs
  Commands.cs
tests/AdventureGame.Tests/
  AdventureGame.Tests.csproj
  GameplayTests.cs
docs/
  README.md
.github/workflows/
  dotnet.yml
```

## Scope and verification

The implementation covers the main behaviors of the supplied COMP2400 Adventure Game GDD and Lessons 01–10. The original course lessons are not republished; the repository contains independently authored implementation code and tests.

**Verification status:** Code and xUnit tests have been committed, but the authoring environment does not have the .NET SDK. Confirm a green GitHub Actions build and test run before calling this version fully validated. Follow-up revisions may be required based on CI results and any instructor-specific rubric.
