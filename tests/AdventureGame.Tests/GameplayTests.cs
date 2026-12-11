using AdventureGame;
using Xunit;

namespace AdventureGame.Tests;

public class GameplayTests
{
    private static void MoveToGallery(Game g) =>
        Assert.Contains("Gallery", g.Execute("GO EAST"));
    private static void EquipLamp(Game g)
    {
        MoveToGallery(g);
        Assert.Contains("take", g.Execute("TAKE LAMP"), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("on", g.Execute("USE LAMP"), StringComparison.OrdinalIgnoreCase);
    }
    private static void ReachStorage(Game g)
    {
        EquipLamp(g);
        g.Execute("GO NORTH");
        g.Execute("TAKE IRON KEY");
        g.Execute("GO SOUTH");
        Assert.Contains("open", g.Execute("OPEN IRON DOOR"), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Storage", g.Execute("GO EAST"));
        Assert.Contains("take", g.Execute("TAKE WEAPON"), StringComparison.OrdinalIgnoreCase);
    }
    private static void ReachWorkshop(Game g)
    {
        ReachStorage(g);
        Assert.Contains("passage", g.Execute("INTERACT LEVER"), StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Workshop", g.Execute("GO NORTH"));
    }
    private static void ReachInnerHall(Game g)
    {
        ReachWorkshop(g);
        g.Execute("GO EAST"); // Wounded by goblin, location does not change.
        g.Execute("USE WEAPON ON GOBLIN");
        g.Execute("OPEN HALL DOOR");
        Assert.Contains("Inner Hall", g.Execute("GO EAST"));
    }

    [Fact]
    public void StartsAtEntranceWithEmptyInventory()
    {
        var g = new Game();
        Assert.Equal("Entrance", g.Player.Room.Name);
        Assert.Empty(g.Player.Inventory);
        Assert.Contains("Gallery", g.Look());
    }

    [Fact]
    public void RoomsHaveReciprocalReferences()
    {
        var g = new Game();
        var entrance = g.Player.Room;
        g.Execute("GO EAST");
        Assert.Same(entrance, g.Player.Room.Exits["WEST"]);
        g.Execute("GO WEST");
        Assert.Same(entrance, g.Player.Room);
    }

    [Fact]
    public void TakeAndDropPreserveItemIdentity()
    {
        var g = new Game();
        MoveToGallery(g);
        var coin = Assert.Single(g.Player.Room.Items.Where(i => i.Name == "Old Coin"));
        g.Execute("TAKE OLD COIN");
        Assert.Contains(g.Player.Inventory, i => ReferenceEquals(i, coin));
        Assert.DoesNotContain(g.Player.Room.Items, i => ReferenceEquals(i, coin));
        g.Execute("DROP OLD COIN");
        Assert.Contains(g.Player.Room.Items, i => ReferenceEquals(i, coin));
    }

    [Fact]
    public void MalformedCommandsDoNotTriggerGrue()
    {
        var g = new Game();
        MoveToGallery(g);
        g.Execute("GO NORTH");
        Assert.False(g.IsLit);
        Assert.Contains("Unknown", g.Execute("FLY NORTH"));
        Assert.Contains("Usage", g.Execute("LOOK EXTRA"));
        Assert.Contains("Usage", g.Execute("USE WEAPON ON ON GOBLIN"));
        Assert.False(g.Finished);
        Assert.Equal(Health.Healthy, g.Player.Health);
    }

    [Theory]
    [InlineData("GO UP")]
    [InlineData("GO EAST")]
    [InlineData("DROP MICROPHONE")]
    [InlineData("INVENTORY")]
    public void WellFormedDarknessAttemptsTriggerGrue(string command)
    {
        var g = new Game();
        MoveToGallery(g);
        g.Execute("GO NORTH");
        var itemCount = g.Player.Room.Items.Count;
        var result = g.Execute(command);
        Assert.Contains("Grue", result);
        Assert.True(g.Finished);
        Assert.Equal(Health.Defeated, g.Player.Health);
        Assert.Equal(itemCount, g.Player.Room.Items.Count);
    }

    [Fact]
    public void ActualEntryRetreatIsSafe()
    {
        var g = new Game();
        MoveToGallery(g);
        g.Execute("GO NORTH");
        Assert.False(g.IsLit);
        Assert.Contains("Gallery", g.Execute("GO SOUTH"));
        Assert.Equal(Health.Healthy, g.Player.Health);
    }

    [Fact]
    public void LampLightsDarkRoomAndCanBeReactivated()
    {
        var g = new Game();
        EquipLamp(g);
        g.Execute("GO NORTH");
        Assert.True(g.IsLit);
        g.Execute("USE LAMP");
        Assert.False(g.IsLit);
        Assert.False(g.Finished);
        g.Execute("USE LAMP");
        Assert.True(g.IsLit);
        Assert.False(g.Finished);
        Assert.Contains("Archive", g.Execute("LOOK"));
    }

    [Fact]
    public void DroppedActiveLampStillLightsItsRoom()
    {
        var g = new Game();
        EquipLamp(g);
        g.Execute("GO NORTH");
        g.Execute("DROP LAMP");
        Assert.True(g.IsLit);
        Assert.False(g.Player.Inventory.OfType<Lamp>().Any());
        Assert.Contains("Archive", g.Execute("LOOK"));
        g.Execute("TAKE LAMP");
        Assert.True(g.IsLit);
    }

    [Fact]
    public void LockedDoorRequiresExactKeyAndPersists()
    {
        var g = new Game();
        MoveToGallery(g);
        Assert.Contains("locked", g.Execute("OPEN IRON DOOR"));
        Assert.Contains("closed", g.Execute("GO EAST"));
        g.Execute("TAKE LAMP");
        g.Execute("USE LAMP");
        g.Execute("GO NORTH");
        g.Execute("TAKE IRON KEY");
        g.Execute("GO SOUTH");
        Assert.Contains("open", g.Execute("OPEN IRON DOOR"));
        Assert.Contains(g.Player.Inventory, i => i.Name == "Iron Key");
        Assert.Contains("Storage", g.Execute("GO EAST"));
        Assert.Contains("Gallery", g.Execute("GO WEST"));
    }

    [Fact]
    public void LeverEnablesPersistentPassageOnlyOnce()
    {
        var g = new Game();
        ReachStorage(g);
        Assert.Contains("no exit", g.Execute("GO NORTH"));
        Assert.Contains("passage", g.Execute("INTERACT LEVER"));
        Assert.Contains("already", g.Execute("INTERACT LEVER"));
        Assert.Contains("Workshop", g.Execute("GO NORTH"));
        Assert.Contains("Storage", g.Execute("GO SOUTH"));
    }

    [Fact]
    public void GoblinBlocksExitAndCanBeRemoved()
    {
        var g = new Game();
        ReachWorkshop(g);
        Assert.Contains("wounds", g.Execute("GO EAST"));
        Assert.Equal(Health.Wounded, g.Player.Health);
        Assert.Equal("Workshop", g.Player.Room.Name);
        Assert.Contains("defeat", g.Execute("USE WEAPON ON GOBLIN"));
        Assert.Equal(Health.Wounded, g.Player.Health);
        Assert.False(g.Player.Room.Goblin);
        Assert.Contains("closed", g.Execute("GO EAST"));
        g.Execute("OPEN HALL DOOR");
        Assert.Contains("Inner Hall", g.Execute("GO EAST"));
    }

    [Fact]
    public void SecondGoblinAttemptDefeatsWoundedPlayer()
    {
        var g = new Game();
        ReachWorkshop(g);
        g.Execute("GO EAST");
        Assert.Contains("Game over", g.Execute("GO EAST"));
        Assert.True(g.Finished);
        Assert.Equal(Health.Defeated, g.Player.Health);
    }

    [Fact]
    public void PotionHealsAndIsConsumedOnlyWhenNeeded()
    {
        var g = new Game();
        ReachWorkshop(g);
        g.Execute("TAKE POTION");
        Assert.Contains("do not need", g.Execute("USE POTION"));
        Assert.NotNull(g.Player.FindItem("Potion"));
        g.Execute("GO EAST");
        Assert.Equal(Health.Wounded, g.Player.Health);
        Assert.Contains("recover", g.Execute("USE POTION"));
        Assert.Equal(Health.Healthy, g.Player.Health);
        Assert.Null(g.Player.FindItem("Potion"));
    }

    [Fact]
    public void TreasureNeedsChestKeyAndTakeForVictory()
    {
        var g = new Game();
        ReachInnerHall(g);
        Assert.Contains("locked", g.Execute("OPEN TREASURE CHEST"));
        Assert.Contains("no Treasure", g.Execute("TAKE TREASURE"), StringComparison.OrdinalIgnoreCase);
        g.Execute("TAKE CHEST KEY");
        Assert.Contains("Treasure", g.Execute("OPEN TREASURE CHEST"));
        Assert.Contains("already", g.Execute("OPEN TREASURE CHEST"));
        Assert.False(g.Won);
        Assert.Single(g.Player.Room.Items.Where(i => i.Name == "Treasure"));
        Assert.Contains("Victory", g.Execute("TAKE TREASURE"));
        Assert.True(g.Finished);
        Assert.True(g.Won);
        Assert.Same(g.Treasure, g.Player.FindItem("Treasure"));
    }

    [Fact]
    public void QuitCanEndWithoutVictory()
    {
        var g = new Game();
        Assert.Contains("Goodbye", g.Execute("QUIT"));
        Assert.True(g.Finished);
        Assert.False(g.Won);
    }
}
