namespace AdventureGame;

public enum Health { Healthy, Wounded, Defeated }

public class Item
{
    public string Name { get; }
    public string Description { get; }
    public Item(string name, string description) { Name = name; Description = description; }
    public virtual string Use(Game game, string? target) => $"You cannot use {Name} that way.";
}
public sealed class Lamp : Item
{
    public bool IsOn { get; private set; }
    public Lamp() : base("Lamp", "An old oil lamp.") { }
    public override string Use(Game game, string? target)
    {
        if (target is not null) return "The Lamp needs no target.";
        IsOn = !IsOn;
        return IsOn ? "The Lamp is now on." : "The Lamp is now off.";
    }
}
public sealed class Potion : Item
{
    public Potion() : base("Potion", "A restorative potion.") { }
    public override string Use(Game game, string? target)
    {
        if (target is not null) return "The Potion needs no target.";
        if (game.Player.Health != Health.Wounded) return "You do not need healing.";
        game.Player.Health = Health.Healthy;
        game.Player.Inventory.Remove(this);
        return "You drink the Potion and recover.";
    }
}
public sealed class Weapon : Item
{
    public Weapon() : base("Weapon", "A sword for defending yourself.") { }
    public override string Use(Game game, string? target)
    {
        if (string.IsNullOrWhiteSpace(target)) return "Specify a target: USE WEAPON ON GOBLIN.";
        if (!target.Equals("Goblin", StringComparison.OrdinalIgnoreCase) || !game.Player.Room.Goblin)
            return $"There is no {target} here.";
        game.Player.Room.Goblin = false;
        return "You defeat the Goblin. Its guarded passage is now clear.";
    }
}
public sealed class Room
{
    public string Name { get; }
    public string Description { get; }
    public bool NaturallyLit { get; }
    public Dictionary<string, Room> Exits { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<Item> Items { get; } = new();
    public Door? Door { get; set; }
    public string? DoorDirection { get; set; }
    public bool Goblin { get; set; }
    public string? GuardedDirection { get; set; }
    public Lever? Lever { get; set; }
    public Chest? Chest { get; set; }
    public Room(string name, string description, bool naturallyLit = true)
    { Name = name; Description = description; NaturallyLit = naturallyLit; }
    public void Connect(string direction, Room other)
    {
        var opposite = direction.ToUpperInvariant() switch
        { "NORTH" => "SOUTH", "SOUTH" => "NORTH", "EAST" => "WEST", "WEST" => "EAST",
          _ => throw new ArgumentException("Invalid direction") };
        if (Exits.ContainsKey(direction) || other.Exits.ContainsKey(opposite))
            throw new InvalidOperationException("Passage already exists.");
        Exits.Add(direction, other);
        other.Exits.Add(opposite, this);
    }
}
public sealed class Door
{
    public string Name { get; }
    public Item? Key { get; }
    public bool IsOpen { get; private set; }
    public Door(string name, Item? key) { Name = name; Key = key; }
    public string Open(Player player)
    {
        if (IsOpen) return "The door is already open.";
        if (Key is not null && !player.Inventory.Contains(Key)) return "The door is locked. You need its key.";
        IsOpen = true;
        return $"You open the {Name}.";
    }
}
public sealed class Lever
{
    public string Name { get; } = "Lever";
    public Room From { get; }
    public Room To { get; }
    public bool IsActive { get; private set; }
    public Lever(Room from, Room to) { From = from; To = to; }
    public string Activate()
    {
        if (IsActive) return "The Lever has already been pulled.";
        From.Connect("NORTH", To);
        IsActive = true;
        return "You pull the Lever. A passage opens to the NORTH.";
    }
}
public sealed class Chest
{
    public string Name { get; } = "Treasure Chest";
    public Item Key { get; }
    public Item Treasure { get; }
    public bool IsOpen { get; private set; }
    public Chest(Item key, Item treasure) { Key = key; Treasure = treasure; }
    public string Open(Player player)
    {
        if (IsOpen) return "The Treasure Chest is already open.";
        if (!player.Inventory.Contains(Key)) return "The Treasure Chest is locked. Find its key.";
        IsOpen = true;
        player.Room.Items.Add(Treasure);
        return "You open the Treasure Chest. The Treasure is now on the floor!";
    }
}
public sealed class Player
{
    public Room Room { get; set; }
    public List<Item> Inventory { get; } = new();
    public Health Health { get; set; } = Health.Healthy;
    public string? ReturnDirection { get; set; }
    public Player(Room start) { Room = start; }
    public Item? FindItem(string name) => Inventory.FirstOrDefault(i =>
        i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
public sealed class Game
{
    public Player Player { get; }
    public Item Treasure { get; }
    public bool Finished { get; private set; }
    public bool Won => Player.Inventory.Contains(Treasure);
    public bool IsLit => Player.Room.NaturallyLit ||
        Player.Inventory.OfType<Lamp>().Any(l => l.IsOn) ||
        Player.Room.Items.OfType<Lamp>().Any(l => l.IsOn);
    private static bool Same(string a, string b) =>
        a.Equals(b, StringComparison.OrdinalIgnoreCase);
    public Game()
    {
        var entrance = new Room("Entrance", "A dry stone chamber with daylight at the entrance.");
        var gallery = new Room("Gallery", "A long gallery lined with faded banners.");
        var archive = new Room("Archive", "A dusty archive full of old records.", false);
        var storage = new Room("Storage", "A room full of crates and forgotten equipment.");
        var workshop = new Room("Workshop", "An abandoned workshop with a guarded exit.");
        var innerHall = new Room("Inner Hall", "The final chamber. A locked chest rests here.");
        entrance.Connect("EAST", gallery);
        gallery.Connect("NORTH", archive);
        gallery.Connect("EAST", storage);
        var ironKey = new Item("Iron Key", "An iron key.");
        archive.Items.Add(ironKey);
        gallery.Items.Add(new Lamp());
        gallery.Items.Add(new Item("Old Coin", "A tarnished old coin."));
        gallery.Items.Add(new Item("Copper Ring", "A plain copper ring."));
        archive.Items.Add(new Item("Brass Token", "An old brass token."));
        var ironDoor = new Door("Iron Door", ironKey);
        gallery.Door = ironDoor; gallery.DoorDirection = "EAST";
        storage.Door = ironDoor; storage.DoorDirection = "WEST";
        storage.Lever = new Lever(storage, workshop);
        storage.Items.Add(new Weapon());
        workshop.Items.Add(new Potion());
        workshop.Connect("EAST", innerHall);
        var hallDoor = new Door("Hall Door", null);
        workshop.Door = hallDoor; workshop.DoorDirection = "EAST";
        innerHall.Door = hallDoor; innerHall.DoorDirection = "WEST";
        workshop.Goblin = true; workshop.GuardedDirection = "EAST";
        var chestKey = new Item("Chest Key", "A key engraved with a treasure symbol.");
        innerHall.Items.Add(chestKey);
        Treasure = new Item("Treasure", "The long-lost treasure of the dungeon.");
        innerHall.Chest = new Chest(chestKey, Treasure);
        Player = new Player(entrance);
    }
    public string Look()
    {
        if (!IsLit) return "It is too dark to see anything.";
        var room = Player.Room;
        var lines = new List<string> { $"{room.Name}: {room.Description}" };
        foreach (var direction in new[] { "NORTH", "SOUTH", "EAST", "WEST" })
            lines.Add($"  {direction}: {(room.Exits.TryGetValue(direction, out var next) ? next.Name : "(none)")}");
        if (room.Items.Count > 0) lines.Add("Items: " + string.Join(", ", room.Items.Select(i => i.Name)));
        if (room.Door is not null) lines.Add($"{room.Door.Name}: {(room.Door.IsOpen ? "open" : "closed")}");
        if (room.Lever is not null) lines.Add("A Lever is here.");
        if (room.Goblin) lines.Add("A Goblin is guarding an exit.");
        if (room.Chest is not null) lines.Add("A Treasure Chest is here.");
        return string.Join(Environment.NewLine, lines);
    }
    public string Execute(string input)
    {
        var words = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) return "Enter a command.";
        var command = words[0].ToUpperInvariant();
        if (command == "QUIT" && words.Length == 1) { Finished = true; return "You leave the dungeon. Goodbye."; }
        if (Finished) return "This adventure has ended.";
        bool noArgument = command is "LOOK" or "INVENTORY";
        bool oneArgument = command is "GO" or "TAKE" or "DROP" or "OPEN" or "INTERACT";
        if (noArgument && words.Length != 1) return $"Usage: {command}";
        if (oneArgument && words.Length < 2) return $"Usage: {command} <name or direction>";
        if (command == "QUIT" && words.Length != 1) return "Usage: QUIT";
        if (command == "USE" && words.Length < 2) return "Usage: USE <item> [ON <target>]";
        if (command is not ("LOOK" or "GO" or "TAKE" or "DROP" or "INVENTORY" or "USE" or "OPEN" or "INTERACT"))
            return "Unknown command.";
        string argument = words.Length > 1 ? string.Join(' ', words.Skip(1)) : "";
        string? target = null;
        if (command == "USE")
        {
            int onIndex = Array.FindIndex(words, 2, w => Same(w, "ON"));
            if (onIndex >= 0)
            {
                if (words.Skip(onIndex + 1).Any(w => Same(w, "ON"))) return "Usage: USE <item> [ON <target>]";
                if (onIndex == 1 || onIndex == words.Length - 1) return "Usage: USE <item> ON <target>";
                argument = string.Join(' ', words.Skip(1).Take(onIndex - 1));
                target = string.Join(' ', words.Skip(onIndex + 1));
            }
        }
        if (command == "GO" && words.Length != 2) return "Usage: GO <direction>";
        bool safeRetreat = command == "GO" && Same(argument, Player.ReturnDirection ?? "");
        bool lampRestart = command == "USE" && target is null &&
            Same(argument, "Lamp") && Player.FindItem("Lamp") is Lamp { IsOn: false };
        if (!IsLit && !safeRetreat && !lampRestart)
        {
            Player.Health = Health.Defeated;
            Finished = true;
            return $"A Grue finds you in the darkness as you attempt {command}. Game over.";
        }
        switch (command)
        {
            case "LOOK": return Look();
            case "INVENTORY":
                return "Inventory: " + (Player.Inventory.Count == 0 ? "(empty)" : string.Join(", ", Player.Inventory.Select(i => i.Name)));
            case "GO": return Move(argument);
            case "TAKE":
            {
                var item = Player.Room.Items.FirstOrDefault(i => Same(i.Name, argument));
                if (item is null) return $"There is no {argument} here.";
                Player.Room.Items.Remove(item);
                Player.Inventory.Add(item);
                if (Won) { Finished = true; return "You take the Treasure. Victory!"; }
                return $"You take the {item.Name}.";
            }
            case "DROP":
            {
                var item = Player.FindItem(argument);
                if (item is null) return $"You are not carrying {argument}.";
                Player.Inventory.Remove(item); Player.Room.Items.Add(item);
                return $"You drop the {item.Name}.";
            }
            case "USE":
            {
                var item = Player.FindItem(argument);
                return item is null ? $"You are not carrying {argument}." : item.Use(this, target);
            }
            case "OPEN":
            {
                if (Player.Room.Door is not null && Same(argument, Player.Room.Door.Name))
                    return Player.Room.Door.Open(Player);
                if (Player.Room.Chest is not null && Same(argument, Player.Room.Chest.Name))
                    return Player.Room.Chest.Open(Player);
                return $"There is no {argument} to open here.";
            }
            case "INTERACT":
                return Player.Room.Lever is not null && Same(argument, Player.Room.Lever.Name)
                    ? Player.Room.Lever.Activate() : $"There is no {argument} to interact with here.";
            default: return "Unknown command.";
        }
    }
    private string Move(string direction)
    {
        var room = Player.Room;
        if (!new[] { "NORTH", "SOUTH", "EAST", "WEST" }.Contains(direction.ToUpperInvariant())) return "Unknown direction. Use NORTH, SOUTH, EAST, or WEST.";
        if (!room.Exits.TryGetValue(direction, out var next)) return $"There is no exit {direction} from {room.Name}.";
        if (room.Door is not null && Same(room.DoorDirection ?? "", direction) && !room.Door.IsOpen)
            return $"The {room.Door.Name} is closed.";
        if (room.Goblin && Same(room.GuardedDirection ?? "", direction))
        {
            if (Player.Health == Health.Wounded)
            { Player.Health = Health.Defeated; Finished = true; return "The Goblin defeats you. Game over."; }
            Player.Health = Health.Wounded;
            return "The Goblin blocks your path and wounds you.";
        }
        Player.Room = next;
        Player.ReturnDirection = direction.ToUpperInvariant() switch
        { "NORTH" => "SOUTH", "SOUTH" => "NORTH", "EAST" => "WEST", _ => "EAST" };
        return $"You move {direction} to {next.Name}.{Environment.NewLine}{Look()}";
    }
}
