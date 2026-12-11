# Adventure Game — course materials

This directory documents the course assignments supplied for COMP2400. The source files in `src/AdventureGame` are a simplified, independent C# implementation covering the main gameplay concepts. They should not be mistaken for an exact step-by-step transcription or formally validated submission of every lesson.

## Topics covered

- Lesson 00: Game Design Document
- Lesson 01: Rooms and player movement
- Lesson 02: Items and inventory
- Lesson 03: Darkness and Grue
- Lesson 04: Command organization
- Lesson 05: Lamp
- Lesson 06: Doors and keys
- Lesson 07: Levers and world state
- Lesson 08: Goblins
- Lesson 09: Potions and weapons
- Lesson 10: Treasure chests and victory

To run with .NET 8 SDK:

```sh
dotnet run --project src/AdventureGame/AdventureGame.csproj
```

The environment used to publish this initial version did not provide a .NET SDK, so compilation and automated tests were not run.
