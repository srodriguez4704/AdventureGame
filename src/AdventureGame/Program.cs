using AdventureGame;

var game = new Game();
Console.WriteLine("Adventure Game");
Console.WriteLine("Commands: LOOK, GO <direction>, TAKE <item>, DROP <item>, INVENTORY, USE <item> [ON <target>], OPEN <object>, INTERACT <object>, QUIT");
Console.WriteLine(game.Look());

while (!game.Finished)
{
    Console.Write("> ");
    string? input = Console.ReadLine();
    if (input is null) break;
    try
    {
        Console.WriteLine(game.Execute(input));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Command failed: {ex.Message}");
    }
}
