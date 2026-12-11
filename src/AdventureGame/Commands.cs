namespace AdventureGame;

// Each command knows its own syntax, ordinary effect, and interrupted-attempt narration.
public interface ICommand
{
    string Verb { get; }
    bool TryParse(string[] words, out string argument, out string? target, out string error);
    string Execute(Game game, string argument, string? target);
    string GrueNarration(string argument);
}
public abstract class CommandBase : ICommand
{
    public abstract string Verb { get; }
    public abstract string Execute(Game game, string argument, string? target);
    public virtual string GrueNarration(string argument) =>
        $"A Grue catches you in darkness while attempting {Verb}. Game over.";
    public virtual bool TryParse(string[] words, out string argument, out string? target, out string error)
    {
        argument = ""; target = null; error = "";
        if (words.Length == 1)
        {
            if (Verb is "LOOK" or "INVENTORY") return true;
            error = $"Usage: {Verb} <argument>";
            return false;
        }
        if (Verb is "LOOK" or "INVENTORY")
        {
            error = $"Usage: {Verb}";
            return false;
        }
        if (Verb == "GO" && words.Length != 2)
        {
            error = "Usage: GO <direction>";
            return false;
        }
        argument = string.Join(" ", words.Skip(1));
        return true;
    }
}
public sealed class GoCommand : CommandBase
{
    public override string Verb => "GO";
    public override string GrueNarration(string argument) =>
        $"You attempt to go {argument}, but a Grue finds you in the darkness. Game over.";
    public override string Execute(Game game, string argument, string? target) => game.Move(argument);
}
public sealed class LookCommand : CommandBase
{
    public override string Verb => "LOOK";
    public override string Execute(Game game, string argument, string? target) => game.Look();
}
public sealed class TakeCommand : CommandBase
{
    public override string Verb => "TAKE";
    public override string Execute(Game game, string argument, string? target) => game.Take(argument);
}
public sealed class DropCommand : CommandBase
{
    public override string Verb => "DROP";
    public override string Execute(Game game, string argument, string? target) => game.Drop(argument);
}
public sealed class InventoryCommand : CommandBase
{
    public override string Verb => "INVENTORY";
    public override string Execute(Game game, string argument, string? target) =>
        "Inventory: " + (game.Player.Inventory.Count == 0 ? "(empty)" :
            string.Join(", ", game.Player.Inventory.Select(item => item.Name)));
}
public sealed class UseCommand : CommandBase
{
    public override string Verb => "USE";
    public override bool TryParse(string[] words, out string argument, out string? target, out string error)
    {
        argument = ""; target = null; error = "Usage: USE <item> [ON <target>]";
        if (words.Length < 2 || words[1].Equals("ON", StringComparison.OrdinalIgnoreCase)) return false;
        var separators = Enumerable.Range(1, words.Length - 1)
            .Where(i => words[i].Equals("ON", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (separators.Length > 1) return false;
        if (separators.Length == 1)
        {
            int index = separators[0];
            if (index < 2 || index == words.Length - 1) return false;
            argument = string.Join(" ", words.Skip(1).Take(index - 1));
            target = string.Join(" ", words.Skip(index + 1));
        }
        else argument = string.Join(" ", words.Skip(1));
        error = "";
        return true;
    }
    public override string Execute(Game game, string argument, string? target) => game.Use(argument, target);
}
public sealed class OpenCommand : CommandBase
{
    public override string Verb => "OPEN";
    public override string Execute(Game game, string argument, string? target) => game.Open(argument);
}
public sealed class InteractCommand : CommandBase
{
    public override string Verb => "INTERACT";
    public override string Execute(Game game, string argument, string? target) => game.Interact(argument);
}
public static class CommandDispatcher
{
    private static readonly ICommand[] Commands =
    {
        new GoCommand(), new LookCommand(), new TakeCommand(), new DropCommand(),
        new InventoryCommand(), new UseCommand(), new OpenCommand(), new InteractCommand()
    };
    private static readonly Dictionary<string, ICommand> ByVerb =
        Commands.ToDictionary(command => command.Verb, StringComparer.OrdinalIgnoreCase);
    public static string Execute(Game game, string input)
    {
        string[] words = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "Enter a command.";
        if (words[0].Equals("QUIT", StringComparison.OrdinalIgnoreCase))
        {
            if (words.Length != 1) return "Usage: QUIT";
            game.End();
            return "You leave the dungeon. Goodbye.";
        }
        if (game.Finished) return "This adventure has ended.";
        if (!ByVerb.TryGetValue(words[0], out var command)) return "Unknown command.";
        if (!command.TryParse(words, out string argument, out string? target, out string error))
            return error;
        // Hazard precedence: no ordinary world lookup may run before this check.
        bool safeRetreat = command is GoCommand &&
            !string.IsNullOrWhiteSpace(game.Player.ReturnDirection) &&
            argument.Equals(game.Player.ReturnDirection, StringComparison.OrdinalIgnoreCase);
        bool safeReactivation = command is UseCommand && target is null &&
            argument.Equals("Lamp", StringComparison.OrdinalIgnoreCase) &&
            game.Player.FindItem("Lamp") is Lamp { IsOn: false };
        if (!game.IsLit && !safeRetreat && !safeReactivation)
        {
            game.Player.Health = Health.Defeated;
            game.End();
            return command.GrueNarration(argument);
        }
        return command.Execute(game, argument, target);
    }
}
