namespace Markwardt.LingeringSky;

/// <summary>
/// The command menu: Attack, Magic, Items and Surge, of which the last three open a page of their own. The attack button confirms
/// the chosen row, so it only attacks while the cursor rests on Attack.
/// </summary>
/// <param name="content">The game content.</param>
internal sealed class CommandMenu(IGameContent content)
{
    private readonly List<CommandRow> rows = [];
    private readonly Dictionary<MenuPage, int> cursors = [];
    private PlayerState state = new();

    /// <summary>The page that is open.</summary>
    public MenuPage Page { get; private set; }

    /// <summary>Whether it is the menu of the story, where there is no magic and what heals is bread and jam.</summary>
    public bool IsStory { get; set; }

    /// <summary>The chosen row.</summary>
    public int Cursor { get; private set; }

    /// <summary>The rows of the open page.</summary>
    public IReadOnlyList<CommandRow> Rows => rows;

    /// <summary>Whether the attack button attacks rather than confirms something else.</summary>
    public bool IsAttackChosen => Page == MenuPage.Root && Cursor == 0;

    /// <summary>Brings the rows up to date with what the player has.</summary>
    /// <param name="player">The player.</param>
    public void Refresh(PlayerState player)
    {
        state = player;
        rows.Clear();
        FormDefinition form = content.Forms[player.Form];

        switch (Page)
        {
            case MenuPage.Magic:
                foreach (SpellDefinition spell in content.Spells.All)
                {
                    int cost = CostOf(spell, form);
                    rows.Add(new CommandRow(spell.Name, spell.Cost < 0 ? "All" : cost.ToString(CultureInfo.InvariantCulture), (CommandCode)(int)spell.Id, MenuPage.Root, IsAllowed((CommandCode)(int)spell.Id)));
                }

                break;

            case MenuPage.Items when IsStory:
                rows.Add(new CommandRow("Bread", $"x{player.Bread}", CommandCode.Bread, MenuPage.Root, IsAllowed(CommandCode.Bread)));
                rows.Add(new CommandRow("Jam", $"x{player.Jam}", CommandCode.Jam, MenuPage.Root, IsAllowed(CommandCode.Jam)));
                break;

            case MenuPage.Items:
                rows.Add(new CommandRow("Tonic", $"x{player.Tonics}", CommandCode.Tonic, MenuPage.Root, IsAllowed(CommandCode.Tonic)));
                rows.Add(new CommandRow("Ether", $"x{player.Ethers}", CommandCode.Ether, MenuPage.Root, IsAllowed(CommandCode.Ether)));
                break;

            case MenuPage.Surge:
                foreach (FormDefinition other in content.Forms.All.Where(other => other.Id != FormId.Base))
                {
                    CommandCode code = other.Id == FormId.Ember ? CommandCode.Ember : CommandCode.Tide;
                    rows.Add(new CommandRow(other.Name, (other.Cost / Tuning.SurgeBar).ToString(CultureInfo.InvariantCulture), code, MenuPage.Root, IsAllowed(code)));
                }

                break;

            default:
                rows.Add(new CommandRow("Attack", "", CommandCode.None, MenuPage.Root, !IsStory || player.Weapon != WeaponId.Bare));

                if (IsStory)
                {
                    rows.Add(new CommandRow("Items", "", CommandCode.None, MenuPage.Items, player.Bread + player.Jam > 0));
                    break;
                }

                rows.Add(new CommandRow("Magic", "", CommandCode.None, MenuPage.Magic, form.CanCast && !player.IsCharging));
                rows.Add(new CommandRow("Items", "", CommandCode.None, MenuPage.Items, player.Tonics + player.Ethers > 0));
                rows.Add(player.Form == FormId.Base
                    ? new CommandRow("Surge", "", CommandCode.None, MenuPage.Surge, content.Forms.All.Any(other => other.Id != FormId.Base && player.Surge >= other.Cost))
                    : new CommandRow("Revert", "", CommandCode.Revert, MenuPage.Root, true));
                break;
        }

        Cursor = Math.Clamp(Cursor, 0, rows.Count - 1);
    }

    /// <summary>Moves the cursor, around the ends.</summary>
    /// <param name="step">How many rows down, or up when negative.</param>
    public void Move(int step)
    {
        if (rows.Count > 0)
        {
            Cursor = ((Cursor + step) % rows.Count + rows.Count) % rows.Count;
        }
    }

    /// <summary>Confirms the chosen row.</summary>
    /// <returns>The command to give, or none when the row opened a page, is the attack or cannot be confirmed.</returns>
    public CommandCode Confirm()
    {
        if (Cursor >= rows.Count || !rows[Cursor].IsEnabled)
        {
            return CommandCode.None;
        }

        CommandRow row = rows[Cursor];

        if (row.Opens != MenuPage.Root)
        {
            Open(row.Opens);
            return CommandCode.None;
        }

        if (row.Code != CommandCode.None)
        {
            // Once a command is given the cursor rests on Attack again, so that the next press of the button strikes instead of opening a page.
            cursors[MenuPage.Root] = 0;

            if (Page == MenuPage.Root)
            {
                Cursor = 0;
            }
            else
            {
                Open(MenuPage.Root);
            }
        }

        return row.Code;
    }

    /// <summary>Closes the open page.</summary>
    /// <returns>Whether a page was open.</returns>
    public bool Back()
    {
        if (Page == MenuPage.Root)
        {
            return false;
        }

        Open(MenuPage.Root);
        return true;
    }

    /// <summary>Tells whether the player could carry a command out right now, by the rules the simulation applies.</summary>
    /// <param name="code">The command.</param>
    /// <returns>Whether it would be obeyed.</returns>
    public bool IsAllowed(CommandCode code)
    {
        FormDefinition form = content.Forms[state.Form];

        if (!IsStory && content.Spells.Find((SpellId)(int)code) is { } spell)
        {
            return form.CanCast && !state.IsCharging && state.Magic > 0 && state.Magic >= CostOf(spell, form);
        }

        return code switch
        {
            CommandCode.Bread => IsStory && state.Bread > 0 && state.Health < state.MaxHealth,
            CommandCode.Jam => IsStory && state.Jam > 0 && state.Health < state.MaxHealth,
            _ when IsStory => false,
            CommandCode.Tonic => state.Tonics > 0 && state.Health < state.MaxHealth,
            CommandCode.Ether => state.Ethers > 0 && (state.Magic < Tuning.MaxMagic || state.IsCharging),
            CommandCode.Ember => state.Form == FormId.Base && state.Surge >= content.Forms[FormId.Ember].Cost,
            CommandCode.Tide => state.Form == FormId.Base && state.Surge >= content.Forms[FormId.Tide].Cost,
            CommandCode.Revert => state.Form != FormId.Base,
            _ => false
        };
    }

    private int CostOf(SpellDefinition spell, FormDefinition form)
        => spell.Cost < 0 ? state.Magic : (int)MathF.Ceiling(spell.Cost * form.CostScale);

    private void Open(MenuPage page)
    {
        cursors[Page] = Cursor;
        Page = page;
        Cursor = page == MenuPage.Root ? cursors.GetValueOrDefault(MenuPage.Root) : cursors.GetValueOrDefault(page);
        Refresh(state);
    }
}
