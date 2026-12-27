namespace Markwardt.LingeringSky;

/// <summary>What the hero can do: the skills, once anything is known of them, and what comes with the tool in hand.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="content">The game content.</param>
internal sealed partial class SkillPage(Flourish art, IGameContent content) : HeroPage(art)
{
    private readonly GearWords gear = new();
    private readonly StoryWords words = new();
    private readonly ThingBook things = new(content);
    private readonly Rect2 plate = new(1010, 132, 530, 678);
    private readonly Color violet = new(0.72f, 0.6f, 1);
    private readonly List<(SkillId Skill, MedalTile Medal)> medals = [];
    private (WeaponId Tool, SkillId Skill, bool IsKnown, Kit Kept)? laid;
    private (IconId Icon, string Name, string Kind, string Text, string Use) told;

    /// <inheritdoc />
    public override void Begin()
        => (medals.Find(entry => entry.Medal.IsChosen).Medal ?? GetChildren().OfType<Tile>().FirstOrDefault())?.GrabFocus();

    /// <inheritdoc />
    public override void _Draw()
    {
        if (Now is not { } now || laid is not { } state)
        {
            return;
        }

        if (state.IsKnown)
        {
            Echo(now.Self);
        }

        Art.Heading(this, new Vector2(64, state.IsKnown ? 512 : 156), content.Weapons[now.Self.Weapon] is { Id: > WeaponId.Bare } tool ? $"With the {tool.Name}" : "With bare hands", 900);

        if (!state.IsKnown)
        {
            Art.Write(this, new Vector2(64, 760), "What you can do comes with what you hold. Another tool is another way to go about it.", 21, 880, Ui.Dim);
        }

        Art.Tell(this, plate, told.Icon, told.Name, told.Kind, told.Text, told.Use, Clock);
    }

    /// <inheritdoc />
    protected override void Update(HeroStanding now)
    {
        PlayerState self = now.Self;

        // Nobody has a word for any of it before the first energy is won.
        (WeaponId, SkillId, bool, Kit) wanted = (self.Weapon, self.Skill, self.Energy > 0, self.Kit & (Kit.Top | Kit.OarBlade | Kit.Doll));

        if (laid != wanted)
        {
            laid = wanted;
            Lay(self);
        }
    }

    // The energy as a light, from which a line runs to each skill it could go into.
    private void Echo(PlayerState self)
    {
        Rect2 box = new(60, 132, 920, 334);
        Art.Panel(this, box);
        Vector2 middle = new(196, 278);
        Color faint = Ui.Dim with { A = 0.4f };

        foreach ((SkillId skill, MedalTile medal) in medals)
        {
            Vector2 end = medal.Position + new Vector2(medal.Size.X * 0.5f, 74);
            bool isTrained = skill == self.Skill;
            float dip = (skill - SkillId.None) * 26;
            Vector2[] line = [.. Enumerable.Range(0, 25).Select(step => middle.Lerp(end, step / 24f) + new Vector2(0, (76 + dip) * MathF.Sin(step / 24f * MathF.PI)))];
            DrawPolyline(line, isTrained ? Ui.Gold : faint, isTrained ? 4 : 1.5f, true);

            for (int mote = 0; mote < 5 && isTrained; mote++)
            {
                float share = Mathf.PosMod((Clock * 0.22f) + (mote / 5f), 1) * 24;
                Art.Shine(this, line[(int)share].Lerp(line[Math.Min((int)share + 1, 24)], share % 1), Vector2.One * 30, Colors.White with { A = 0.9f });
            }
        }

        Art.Exhibit(this, IconId.Energy, middle, 116, Clock, violet);
        Ui.Write(this, Ui.Title, new Vector2(96, 402), $"{self.Energy}", 40, new Color(0.88f, 0.82f, 1), HorizontalAlignment.Center, 200, 6);
        Ui.Write(this, Ui.Bold, new Vector2(96, 430), "ECHO ENERGY", 15, violet, HorizontalAlignment.Center, 200, 3);
        Ui.Write(this, Ui.Text, new Vector2(330, 442), self.Skill == SkillId.None ? "Nothing is trained with it yet. The things off the shelf remember something." : "All of it is in one skill, and stays there.", 20, Ui.Dim, HorizontalAlignment.Center, 630, 3);
    }

    private void Lay(PlayerState self)
    {
        foreach (Node old in GetChildren())
        {
            RemoveChild(old);
            old.QueueFree();
        }

        medals.Clear();
        bool isKnown = self.Energy > 0;

        foreach ((SkillId skill, IconId icon, HintId lesson) in new[] { (SkillId.Roll, IconId.Roll, HintId.Roll), (SkillId.Riposte, IconId.Riposte, HintId.Riposte), (SkillId.SpringUp, IconId.SpringUp, HintId.SpringUp) }.Where(_ => isKnown))
        {
            bool isTrained = self.Skill == skill;
            bool isHeard = self.Kit.Teaches(skill);
            Thing? keepsake = things.Find(KitExtensions.KeepsakeOf(skill));
            MedalTile medal = Put(new MedalTile(Art, new Rect2(334 + (medals.Count * 212), 160, 200, 180), gear.Skill(skill).Name) { Emblem = icon, IsChosen = isTrained, IsFaint = !isTrained });
            medal.FocusEntered += () => told = (icon, gear.Skill(skill).Name, isTrained ? "Trained" : isHeard ? $"The {keepsake?.Name.ToLowerInvariant()} remembers it" : "Unheard", gear.Skill(skill).Text, isTrained ? words.Hint(lesson).Text : "");
            medals.Add((skill, medal));
        }

        int place = 0;
        float top = isKnown ? 532 : 184;
        float tall = isKnown ? 80 : 104;

        foreach ((IconId icon, string name, string kind, string text, string use) technique in Techniques(content.Weapons[self.Weapon]))
        {
            RowTile row = Put(new RowTile(Art, new Rect2(60 + (place % 2 * 462), top + (place / 2 * (tall + 12)), 458, tall), technique.name) { Emblem = technique.icon });
            row.FocusEntered += () => told = technique;
            place++;
        }

        if (GetChildren().OfType<Tile>().FirstOrDefault() is { } first && IsVisibleInTree())
        {
            first.GrabFocus();
        }
    }

    private IEnumerable<(IconId Icon, string Name, string Kind, string Text, string Use)> Techniques(WeaponDefinition weapon)
    {
        if (weapon.Style is { GroundChain.Count: > 0 } style)
        {
            HintId lesson = weapon.Id switch { WeaponId.Knife => HintId.Knife, WeaponId.Pole => HintId.Pole, WeaponId.Mallet => HintId.Mallet, _ => HintId.Strike };
            MoveId[] chain = [.. style.GroundChain, style.GroundFinisher];
            yield return (IconId.Combo, "Blow after blow", weapon.Name, words.Hint(HintId.Strike).Text, string.Join(", ", chain.Select(move => content.Moves[move].Name)));

            if (weapon.ChargeFrom != MoveId.None)
            {
                yield return (IconId.Charge, content.Moves[weapon.ChargeFull].Name, weapon.Name, words.Hint(HintId.Hold).Text, words.Hint(lesson).Text);
            }
            else if (style.FarOpener != MoveId.None)
            {
                yield return (IconId.Lunge, content.Moves[style.FarOpener].Name, weapon.Name, words.Hint(lesson).Text, "Strongest at the tip");
            }

            if (style.AirChain.Count > 0)
            {
                yield return (IconId.Fall, content.Moves[style.AirChain[0]].Name, weapon.Name, "{jump} and strike with {attack} before you come down.", "");
            }
        }

        yield return (IconId.Block, "Block", "Anybody can", words.Hint(HintId.Guard).Text, "");
        yield return (IconId.Step, "Side step", "Anybody can", words.Hint(HintId.Step).Text, "");
        yield return (IconId.Sprint, "Sprint", "Anybody can", words.Hint(HintId.Sprint).Text, "");
    }
}
