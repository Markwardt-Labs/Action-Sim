namespace Markwardt.LingeringSky;

/// <summary>The command menu a player gives orders through.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class MenuTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;

    /// <summary>The menu opens on Attack, with the four commands that are always in reach.</summary>
    [Test]
    public void TheMenuStartsOnAttack()
    {
        CommandMenu menu = new(content);
        menu.Refresh(new PlayerState());
        menu.Page.ShouldBe(MenuPage.Root);
        menu.Cursor.ShouldBe(0);
        menu.IsAttackChosen.ShouldBeTrue();
        menu.Rows.Select(row => row.Label).ShouldBe(["Attack", "Magic", "Items", "Surge"]);
        menu.Rows[1].IsEnabled.ShouldBeTrue();
        menu.Rows[2].IsEnabled.ShouldBeTrue();
        menu.Rows[3].IsEnabled.ShouldBeFalse();
        menu.Confirm().ShouldBe(CommandCode.None);
        menu.Page.ShouldBe(MenuPage.Root);
    }

    /// <summary>The cursor goes around the ends of the page.</summary>
    [Test]
    public void TheCursorWraps()
    {
        CommandMenu menu = new(content);
        menu.Refresh(new PlayerState());
        menu.Move(-1);
        menu.Cursor.ShouldBe(3);
        menu.IsAttackChosen.ShouldBeFalse();
        menu.Move(1);
        menu.Cursor.ShouldBe(0);
        menu.Move(6);
        menu.Cursor.ShouldBe(2);
    }

    /// <summary>Confirming Magic opens the spells, and confirming a spell gives its command and brings the cursor back to Attack.</summary>
    [Test]
    public void ASpellIsChosenFromItsPage()
    {
        CommandMenu menu = new(content);
        menu.Refresh(new PlayerState());
        menu.Move(1);
        menu.Confirm().ShouldBe(CommandCode.None);
        menu.Page.ShouldBe(MenuPage.Magic);
        menu.IsAttackChosen.ShouldBeFalse();
        menu.Rows.Count.ShouldBe(content.Spells.All.Count);
        menu.Rows.Select(row => row.Label).ShouldBe(content.Spells.All.Select(spell => spell.Name));
        menu.Move(2);
        menu.Confirm().ShouldBe(CommandCode.Volt);
        menu.Page.ShouldBe(MenuPage.Root);
        menu.IsAttackChosen.ShouldBeTrue();

        // The page remembers which spell was chosen last.
        menu.Move(1);
        menu.Confirm();
        menu.Cursor.ShouldBe(2);
    }

    /// <summary>Backing out of a page returns to the row that opened it and gives no command.</summary>
    [Test]
    public void APageCanBeLeft()
    {
        CommandMenu menu = new(content);
        menu.Refresh(new PlayerState());
        menu.Back().ShouldBeFalse();
        menu.Move(2);
        menu.Confirm();
        menu.Page.ShouldBe(MenuPage.Items);
        menu.Rows.Select(row => row.Detail).ShouldBe([$"x{Tuning.Tonics}", $"x{Tuning.Ethers}"]);
        menu.Back().ShouldBeTrue();
        menu.Page.ShouldBe(MenuPage.Root);
        menu.Cursor.ShouldBe(2);
    }

    /// <summary>A row the player cannot pay for is shown but cannot be confirmed.</summary>
    [Test]
    public void WhatCannotBeDoneCannotBeConfirmed()
    {
        CommandMenu menu = new(content);
        menu.Refresh(new PlayerState { Surge = 0, Magic = 0, MagicChargeEnd = 500, Tonics = 0, Ethers = 0 });
        menu.Rows.Skip(1).ShouldAllBe(row => !row.IsEnabled);

        for (int row = 1; row < 4; row++)
        {
            menu.Move(1);
            menu.Confirm().ShouldBe(CommandCode.None);
            menu.Page.ShouldBe(MenuPage.Root);
        }

        // A tonic does nothing for someone in full health, and an ether nothing for a full gauge.
        menu.Refresh(new PlayerState());
        menu.IsAllowed(CommandCode.Tonic).ShouldBeFalse();
        menu.IsAllowed(CommandCode.Ether).ShouldBeFalse();
        menu.Refresh(new PlayerState { Health = 10, Magic = 5 });
        menu.IsAllowed(CommandCode.Tonic).ShouldBeTrue();
        menu.IsAllowed(CommandCode.Ether).ShouldBeTrue();
        menu.IsAllowed(CommandCode.Frost).ShouldBe(content.Spells[SpellId.Frost].Cost <= 5);
        menu.IsAllowed(CommandCode.None).ShouldBeFalse();
    }

    /// <summary>With a full gauge Surge opens the forms; in a form the row turns into Revert, which brings the cursor back to Attack.</summary>
    [Test]
    public void FormsAreTakenAndGivenUp()
    {
        CommandMenu menu = new(content);
        menu.Refresh(new PlayerState { Surge = Tuning.MaxSurge });
        menu.Move(3);
        menu.Confirm().ShouldBe(CommandCode.None);
        menu.Page.ShouldBe(MenuPage.Surge);
        menu.Rows.Select(row => row.Code).ShouldBe([CommandCode.Ember, CommandCode.Tide]);
        menu.Move(1);
        menu.Confirm().ShouldBe(CommandCode.Tide);
        menu.IsAttackChosen.ShouldBeTrue();

        PlayerState changed = new() { Form = FormId.Ember, Surge = 0 };
        menu.Refresh(changed);
        menu.Rows[3].Label.ShouldBe("Revert");
        menu.Rows[1].IsEnabled.ShouldBe(content.Forms[FormId.Ember].CanCast);
        menu.IsAllowed(CommandCode.Ember).ShouldBeFalse();
        menu.Move(3);
        menu.Confirm().ShouldBe(CommandCode.Revert);
        menu.IsAttackChosen.ShouldBeTrue();
    }

    /// <summary>What the menu offers is what the simulation obeys: every spell it enables is cast, and none it disables.</summary>
    [Test]
    public void TheMenuAgreesWithTheSimulation()
    {
        foreach (int magic in new[] { 0, 8, 30, Tuning.MaxMagic })
        {
            foreach (SpellDefinition spell in content.Spells.All)
            {
                TestWorld world = new();
                Player player = world.Join();
                player.State.Magic = magic;
                player.State.Health = 50;
                CommandMenu menu = new(content);
                menu.Refresh(player.State.Clone());
                bool offered = menu.IsAllowed((CommandCode)(int)spell.Id);
                world.Order(player, (CommandCode)(int)spell.Id);
                (player.State.Action == PlayerAction.Cast).ShouldBe(offered, $"{spell.Name} with {magic} magic");
            }
        }
    }
}
