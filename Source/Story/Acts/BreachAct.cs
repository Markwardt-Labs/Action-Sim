namespace Markwardt.ActionSim;

/// <summary>The evening of the fair, the airship, the way through the town and the fight that cannot be won.</summary>
/// <param name="stage">What the scripts set scenes with.</param>
internal sealed class BreachAct(Stage stage) : Act(stage)
{
    private readonly int longestStand = SimTime.Ticks(80);
    private readonly Signs evening = Signs.NoDoor | Signs.LateReflections | Signs.Rings | Signs.Cracks;
    private readonly Signs broken = Signs.NoDoor | Signs.Cracks | Signs.Break | Signs.MillStopped | Signs.Gauges;

    private TownGuide Town => field ??= new TownGuide(Stage.World.Content.Places.Plan(SceneId.Town)!, Stage.World.Content.Places.Ground(SceneId.Town));

    private Heirlooms Heirlooms => field ??= new Heirlooms(Stage, Town);

    /// <inheritdoc />
    public override IEnumerable<Cue>? Play(StoryBeat beat, int mark)
        => beat switch
        {
            StoryBeat.Fair => Fair(),
            StoryBeat.Breach => Breach(mark),
            StoryBeat.Crossing => Crossing(mark),
            StoryBeat.Defeat => Defeat(),
            _ => null
        };

    private IEnumerable<Cue> Fair()
    {
        Stage.Go(SceneId.Town, Town.Home, Town.HomeYaw);
        Stage.Weather(17.4f, TownMood.Fair, evening);
        Stage.Hear(MusicTrack.Fair, AmbienceKind.Evening);
        Stage.Lend(null);
        Vector3 posyPlace = Town.On(-34.8f, -23.4f);
        HashSet<Townsfolk> greeted = [];
        Stage.Set(() =>
        {
            Crowd();
            Stage.Cast(Townsfolk.Posy, posyPlace, 1.4f, FolkGesture.LookUp);
            Stage.Cast(Townsfolk.Orrin, Town.WaitingRoom.Doorstep(1.5f, 1.4f), Town.WaitingRoom.FacingYaw, FolkGesture.Sweep);
            Stage.Hide(Town.On(-27.6f, -34.2f), Kit.None, 1);
            Stage.Hide(Town.On(14.4f, 6.8f), Kit.None, 0, 1);
        });
        Stage.Lighten();
        Stage.Title(TitleId.ThirdDay);
        yield return Stage.Shot(ShotId.SkyCracks);
        Stage.Ask(ObjectiveId.EnjoyFair, posyPlace, 3);

        foreach ((Townsfolk who, TalkId talk) in Greetings)
        {
            if (Stage.Find(who) is { } somebody)
            {
                somebody.Use = player => Stage.Tell(player, talk, somebody, _ =>
                {
                    greeted.Add(who);
                    Stage.State.Count = Math.Min(greeted.Count, 3);
                });
            }
        }

        int start = Stage.Tick;
        yield return Stage.Until(() =>
        {
            if ((Stage.Tick - start) % SimTime.Ticks(21) == SimTime.Ticks(9))
            {
                Stage.Sound(SoundKind.SkyKnock);
            }

            return greeted.Count >= 3;
        });
        Stage.Done();
        Stage.Ask(ObjectiveId.FindPosyCrook, posyPlace);
        yield return Stage.Run(Stage.Meet(Townsfolk.Posy, TalkId.PosyFair, TalkId.PosyDay));
        Stage.Ask(ObjectiveId.WindBox, Town.Box);
        Vector3 door = Town.WaitingRoom.Doorstep(1.5f);
        yield return Stage.Until(() => Stage.IsNear(door, 5.5f));
        yield return Stage.Talk(TalkId.OrrinForgets);
        bool isWound = false;
        Prop box = Heirlooms.Box(Verb.Wind, _ => isWound = true);
        yield return Stage.Until(() => isWound);
        box.State.Verb = Verb.None;
        box.Turn(1, Stage.Tick);
        Stage.Sound(SoundKind.BoxWind, Town.Box);
        Stage.Hear(MusicTrack.Box, AmbienceKind.Evening);
        Stage.Sign(Signs.BoxPlays);
        yield return Stage.Talk(TalkId.BoxLid);
        Stage.Done();
        Stage.Ask(ObjectiveId.BackToFair, Town.Crook);
        yield return Stage.Until(() =>
        {
            Stage.State.Hour = MathF.Min(Stage.State.Hour + (SimTime.Delta / 40), 18.8f);
            return Stage.IsNear(Town.Crook, 9);
        });
        Stage.Sign(Signs.MillStopped);
        Stage.Sound(SoundKind.MillStop);
        yield return Stage.Talk(TalkId.FairReturn);
        Stage.Done();
    }

    private IEnumerable<Cue> Breach(int mark)
    {
        Stage.Lend(null);

        if (mark == 0)
        {
            if (Stage.World.Scene != SceneId.Town || Stage.Find(Townsfolk.Osk) is null)
            {
                Stage.Go(SceneId.Town, Town.Crook, 1.4f);
                Stage.Set(() =>
                {
                    Crowd();
                    Stage.Cast(Townsfolk.Posy, Town.On(-34.8f, -23.4f), 1.4f, FolkGesture.LookUp);
                });
            }

            Stage.Weather(18.8f, TownMood.Fair, evening | Signs.MillStopped);
            Stage.Hear(MusicTrack.None, AmbienceKind.Evening);
            Stage.Sound(SoundKind.SkyCrack);
            Prop airship = Stage.Put(PropKind.Airship, Hover, HoverYaw);
            ShotCourse course = Stage.World.Content.Shots[ShotId.SkyBreaks];
            airship.State.Shown = false;
            yield return Stage.Shot(ShotId.SkyBreaks, passed =>
            {
                if (passed == 0)
                {
                    // Not before the shot, which waits until everybody sees the town: a ship timed from when it was put there would come through a sky that is still whole, and then once more as it breaks.
                    airship.State.Shown = true;
                    airship.State.Since = Stage.Tick + course.Reveal;
                }
                else if (course.Blows.Contains(passed))
                {
                    Stage.Sound(SoundKind.SkyRam);
                }
                else if (passed == course.Reveal)
                {
                    Burst(airship);
                }
                else if (passed == course.Reveal + SimTime.Ticks(2.5f))
                {
                    Stage.State.Track = MusicTrack.Breach;
                }
            });

            // Whoever cuts it short before has not seen the sky break yet.
            if (!Stage.State.Signs.HasFlag(Signs.Break))
            {
                Burst(airship);
            }

            Stage.State.Track = MusicTrack.Breach;
            Flee();
            airship.State.Stage = 1;
            List<Prop> tools = [];
            yield return Stage.Shot(ShotId.Descent, passed =>
            {
                // Late enough that the last of the crowd is out of the way, and early enough that nobody sees it.
                if (passed == SimTime.Ticks(4))
                {
                    tools = Barrels();
                }
            });

            // Whoever cuts the shot short is moved all the same.
            tools = tools.Count > 0 ? tools : Barrels();
            yield return Stage.Talk(TalkId.SkyBroken);

            // They have turned to Posy, and are to see the barrels first of all when the shot is over.
            Assemble();
            yield return Stage.Run(Stage.Listen(ShotId.Tools, TalkId.PickTool));
            yield return Stage.Run(Choice(tools));
            Stage.Reach(1);
        }
        else
        {
            Ruin(mark switch { 1 => Town.Crook, 2 => Town.On(-22, -13), _ => Town.On(9.5f, 0) }, mark switch { 1 => 1.4f, 2 => 0.9f, _ => 1.2f });
        }

        if (mark <= 1)
        {
            Stage.Ask(ObjectiveId.FightCrook);
            Stage.Hint(HintId.Lock);
            Stage.State.Track = MusicTrack.Breach;
            yield return Stage.Run(Stage.Fight("Crook", [EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote]));

            if (mark == 0)
            {
                yield return Stage.Talk(TalkId.PosyTools);
            }

            Stage.Hint(HintId.Gear);
            yield return Stage.Run(Stage.Fight("Crook", [EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote], [EnemyKind.Darter, EnemyKind.Mote, EnemyKind.Mote]));
            Stage.Done();
            Stage.Reach(2);
        }

        if (mark <= 2)
        {
            Vector3 bend = Town.On(-14, -6.6f);
            Stage.Ask(ObjectiveId.GoDownLane, bend);
            Stage.Hint(HintId.Eat);
            Stage.Find(Townsfolk.Posy)?.Walk(6.2f, Town.On(-29, -26.2f), Town.On(-24.5f, -21.2f), Town.On(-22.4f, -15));
            yield return Stage.Until(() => Stage.IsNear(bend, 7));
            Stage.Point(null);
            Stage.Bark(Townsfolk.Posy, BarkId.BehindYou, true);
            yield return Stage.Run(Stage.Fight("Lane", [EnemyKind.Darter, EnemyKind.Mote, EnemyKind.Mote], [EnemyKind.Darter, EnemyKind.Darter, EnemyKind.Mote, EnemyKind.Mote]));
            Stage.Reach(3);
        }

        Vector3 quay = Town.On(17, 8);
        Stage.Ask(ObjectiveId.GoDownLane, quay);
        Stage.Hint(Stage.Friends > 0 ? HintId.Raise : HintId.None);
        Stage.Find(Townsfolk.Posy)?.Walk(6.2f, Town.On(-15.7f, -7.5f), Town.On(-6, -2.5f), Town.OnPlanks(4, -1.5f), Town.OnPlanks(9.4f, -0.1f), Town.On(12.6f, 3));
        yield return Stage.Until(() => Stage.IsNear(quay, 9));
        Stage.Point(null);
        yield return Stage.Run(Stage.Fight("Landing", [EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Darter], [EnemyKind.Brood, EnemyKind.Mote, EnemyKind.Mote]));
        Stage.Done();
    }

    // The sky, the ship, the noise and the evening all change in the same tick.
    private void Burst(Prop airship)
    {
        airship.State.Since = Stage.Tick;
        Stage.Sound(SoundKind.SkyBreak);
        Stage.Sound(SoundKind.Earthquake);
        Stage.Weather(18.9f, TownMood.Broken, broken);
        Stage.Hear(MusicTrack.None, AmbienceKind.Airship);
    }

    // Three barrels stand in a row in the open, a tool on each, and the party stands before them.
    private List<Prop> Barrels()
    {
        Assemble();
        Stage.Cast(Townsfolk.Posy, Town.On(-38.2f, -26.1f), 2.5f, FolkGesture.LookUp);
        List<Prop> tools = [];

        foreach ((PropKind kind, float z) in new[] { (PropKind.Knife, -27.3f), (PropKind.Pole, -29.3f), (PropKind.Mallet, -31.3f) })
        {
            Prop tool = Stage.Put(kind, Town.On(-39.6f, z), MathF.PI * 0.5f);
            tool.State.Stage = Stage.World.Content.Props.Offered;
            tools.Add(tool);
        }

        return tools;
    }

    private void Assemble()
        => Stage.Gather(Town.On(-35.9f, -29.3f), -MathF.PI * 0.5f);

    // What a hero has in hand when it begins. Everyone picks, two may well pick the same, and until the last one has picked anybody can change their mind.
    private IEnumerable<Cue> Choice(List<Prop> tools)
    {
        PropBook book = Stage.World.Content.Props;

        // What each hero has from here, since a guest may have brought a tool along that is theirs to keep.
        Dictionary<int, Kit> picked = [];
        Stage.Ask(ObjectiveId.TakeTool, tools[1].State.Position);
        Stage.Hint(HintId.None);

        foreach (Prop tool in tools)
        {
            WeaponId weapon = book[tool.State.Kind].Tool;
            tool.State.Verb = Verb.Take;
            tool.Can = player => player.Own != weapon;
            tool.Use = player =>
            {
                player.State.Kit &= ~picked.GetValueOrDefault(player.Id);
                picked[player.Id] = KitOf(weapon) & ~player.State.Kit;
                Stage.Give(player, KitOf(weapon));
                Stage.Choose(player, weapon);
                Stage.Sound(SoundKind.PickUp, tool.State.Position);
            };
        }

        yield return Stage.Until(() => Stage.Party.All(player => player.Own is { } own && own != WeaponId.Bare));

        foreach (Prop tool in tools)
        {
            bool isTaken = Stage.Party.Any(player => player.Own == book[tool.State.Kind].Tool);
            tool.State.Verb = Verb.None;
            tool.Use = null;
            tool.Turn(isTaken ? book.Taken : book.Left, Stage.Tick);
        }

        Stage.Done();
    }

    private Kit KitOf(WeaponId weapon)
        => weapon switch
        {
            WeaponId.Knife => Kit.Knife,
            WeaponId.Pole => Kit.Pole,
            WeaponId.Mallet => Kit.Mallet,
            _ => Kit.None
        };

    private IEnumerable<Cue> Crossing(int mark)
    {
        if (Stage.World.Scene != SceneId.Town || Stage.Find(Townsfolk.Posy) is null || mark > 0)
        {
            Ruin(mark == 0 ? Town.On(26, 11.6f) : Town.WalkMiddle, 1.7f);
        }

        Stage.Lend(null);
        Vector3 door = Town.WaitingRoom.Doorstep(5);

        if (mark == 0)
        {
            Stage.Ask(ObjectiveId.CrossWalk, Town.WalkMiddle);
            Stage.Bark(Townsfolk.Posy, BarkId.Bridge, true);
            Stage.Find(Townsfolk.Posy)?.Walk(6.2f, Town.On(22, 10.6f), Town.On(33, 13), Town.On(41, 13.6f));
            yield return Stage.Until(() => Stage.IsNear(Town.WalkMiddle, 7));
            Stage.Point(null);
            yield return Stage.Run(Stage.Fight("Walk", [EnemyKind.Darter, EnemyKind.Darter, EnemyKind.Mote], [EnemyKind.Darter, EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote]));
            Stage.Reach(1);
        }

        Stage.Ask(ObjectiveId.CrossWalk, door);
        Heirlooms.Lift();
        Stage.Cast(Townsfolk.Cas, Town.BoxFront, Town.WaitingRoom.Yaw, FolkGesture.Hold).State.Holds = PropKind.MusicBox;
        yield return Stage.Until(() => Stage.IsNear(Town.Along(6, 0), 8) || Stage.IsNear(door, 6));
        Stage.State.Track = MusicTrack.Box;
        yield return Stage.Run(Stage.Listen(ShotId.Window, TalkId.Thieves));
        Stage.Sound(SoundKind.BoxShut);
        Stage.Hear(MusicTrack.None, AmbienceKind.Airship);
        Stage.Sign(Signs.BoxPlays, false);
        Stage.Bark(Townsfolk.Posy, BarkId.BoxStopped, true);
        yield return Stage.Seconds(1.2f);
        Stage.Done();
    }

    private IEnumerable<Cue> Defeat()
    {
        if (Stage.World.Scene != SceneId.Town || Stage.Find(Townsfolk.Posy) is null)
        {
            Ruin(Town.Along(3, 0), Town.PlatformYaw);
        }

        Stage.Lend(null);
        Stage.Heal();
        Vector3 vell = Town.Along(20, -0.4f);
        Vector3 cas = Town.Along(23.5f, 0.6f);
        yield return Stage.Run(Stage.Dim(() =>
        {
            Stage.Set(() =>
            {
                Ship(1);
                Heirlooms.Shelf();
                float back = Town.Look(Town.Along(20, 0), Town.Along(8, 0));
                Stage.Cast(Townsfolk.Vell, vell, back);
                Stage.Cast(Townsfolk.Cas, cas, back, FolkGesture.Hold).State.Holds = PropKind.MusicBox;
                Stage.Cast(Townsfolk.Outsider, Town.Along(28, -0.6f), back);
                Stage.Cast(Townsfolk.Posy, Town.Along(4, 1.2f), back + MathF.PI);
            });
            Stage.Gather(Town.Along(9, 0), Town.Look(Town.Along(9, 0), vell));
        }));
        Stage.Ask(ObjectiveId.StopThem);
        yield return Stage.Talk(TalkId.OutsidersMeet);
        Stage.Hear(MusicTrack.Outsiders, AmbienceKind.Airship);
        Stage.Dismiss(Townsfolk.Vell);
        Stage.Dismiss(Townsfolk.Cas);
        Stage.Dismiss(Townsfolk.Outsider);
        Stage.MeanLoss(true);
        Stage.Enclose("Halt");
        Stage.Spawn(EnemyKind.Vell, vell);
        Stage.Spawn(EnemyKind.Cas, cas);

        for (int friend = 0; friend < Stage.Friends; friend++)
        {
            Stage.Spawn(EnemyKind.Outsider, Town.Along(28 + (friend * 2), -0.4f));
        }

        Stage.Hint(HintId.Guard);
        int start = Stage.Tick;
        yield return Stage.Until(() => Stage.Tick - start > longestStand || Stage.Party.All(player => !player.State.IsAlive));
        yield return Stage.Seconds(1.2f);
        yield return Stage.Run(Stage.Dim(() =>
        {
            Stage.World.Clear();
            Stage.World.Enclose(0);
            Stage.State.Objective = ObjectiveId.None;
            Stage.Heal();
            float back = Town.Look(Town.Along(20, 0), Town.Along(12, 0));
            Stage.Cast(Townsfolk.Vell, Town.Along(20, -0.8f), back + MathF.PI);
            Stage.Cast(Townsfolk.Cas, Town.Along(17, 0.2f), back, FolkGesture.Hold).State.Holds = PropKind.MusicBox;
            Stage.Gather(Town.Along(12.5f, 0.2f), back + MathF.PI);
        }));
        Stage.Hear(MusicTrack.None, AmbienceKind.Airship);
        yield return Stage.Talk(TalkId.OutsidersLeave);
        Ship(2);
        Stage.Dismiss(Townsfolk.Vell);
        Stage.Dismiss(Townsfolk.Cas);
        yield return Stage.Shot(ShotId.BoxTaken);
        Stage.Sign(Signs.Folding);
        Stage.Sound(SoundKind.Fold);
        Stage.Cast(Townsfolk.Posy, Town.Along(11, 1.4f), Town.PlatformYaw);
        yield return Stage.Run(Stage.Listen(ShotId.Folding, TalkId.PosyTook));
        Stage.MeanLoss(false);
        Stage.Darken();
        yield return Stage.Seconds(2);
    }

    // The town after the sky has broken, for a party that begins again on its way through it.
    private void Ruin(Vector3 place, float yaw)
    {
        Stage.Go(SceneId.Town, place, yaw);
        Stage.Weather(18.9f, TownMood.Broken, broken | Signs.BoxPlays);
        Stage.Hear(MusicTrack.Breach, AmbienceKind.Airship);
        Stage.Heal();
        Stage.Set(() =>
        {
            Ship(1);
            Heirlooms.Lay();
            Stage.Cast(Townsfolk.Posy, place + (Heading.Right(yaw) * 1.8f), yaw);
        });
        Stage.Lighten();
    }

    private Vector3 Hover => new(107, 27, -30);

    private float HoverYaw => 0.25f;

    private void Ship(int stage)
    {
        Prop airship = Stage.Props.FirstOrDefault(prop => prop.State.Kind == PropKind.Airship) ?? Stage.Put(PropKind.Airship, Hover, HoverYaw);
        airship.IsStale = false;

        airship.Turn(stage, Stage.Tick);
    }

    private void Flee()
    {
        foreach ((Townsfolk who, _) in Greetings)
        {
            if (Stage.Find(who) is { } somebody)
            {
                Vector3 from = somebody.State.Position;
                Building house = Stage.Plan.Buildings.Where(building => !building.IsOnStilts).MinBy(building => Heading.FlatDistance(building.Place, from))!;
                Stage.Prompt(who, TalkId.None);
                somebody.Walk(5.4f, house.Doorstep(0.5f));
            }
        }

        Stage.Bark(Townsfolk.Osk, BarkId.GetInside, true);
        Stage.Clear(SimTime.Ticks(5), [.. Greetings.Select(greeting => greeting.Who)]);
    }

    private IReadOnlyList<(Townsfolk Who, TalkId Talk)> Greetings =>
    [
        (Townsfolk.Dot, TalkId.DotFair), (Townsfolk.Ida, TalkId.IdaFair), (Townsfolk.Wystan, TalkId.IdaFair), (Townsfolk.Tace, TalkId.TaceFair), (Townsfolk.Jory, TalkId.JoryFair), (Townsfolk.Maud, TalkId.MaudFair), (Townsfolk.Nell, TalkId.NellFair),
        (Townsfolk.Chandler, TalkId.ChandlerFair), (Townsfolk.Hale, TalkId.HaleFair), (Townsfolk.Merrin, TalkId.MerrinFair), (Townsfolk.Osk, TalkId.OskFair)
    ];

    private void Crowd()
    {
        Heirlooms.Lay();
        Stage.Cast(Townsfolk.Dot, Town.On(-28.4f, -31.4f), -0.6f + MathF.PI, FolkGesture.Work, TalkId.DotFair);
        Stage.Cast(Townsfolk.Ida, Town.SeatOn(Town.FairBench, -0.45f), Town.FairBench.Yaw, FolkGesture.Sit, TalkId.IdaFair);
        Stage.Cast(Townsfolk.Wystan, Town.SeatOn(Town.FairBench, 0.45f), Town.FairBench.Yaw, FolkGesture.Sit, TalkId.IdaFair);
        Stage.Cast(Townsfolk.Tace, Town.On(-35.2f, -29.4f), 0.2f, FolkGesture.Fiddle, TalkId.TaceFair);
        Stage.Cast(Townsfolk.Jory, Town.On(-42, -28.6f), 0.9f, FolkGesture.Stand, TalkId.JoryFair);
        Stage.Cast(Townsfolk.Nell, Town.On(-41, -30.2f), 0.7f, FolkGesture.Fold, TalkId.NellFair);
        Stage.Cast(Townsfolk.Merrin, Town.On(-25.6f, -24.6f), -1.6f, FolkGesture.Stand, TalkId.MerrinFair);
        Stage.Cast(Townsfolk.Chandler, Town.On(-12, -6.4f), -0.9f, FolkGesture.Stand, TalkId.ChandlerFair);
        Stage.Cast(Townsfolk.Hale, Town.On(8.6f, 1.6f), -2, FolkGesture.Lantern, TalkId.HaleFair);
        Stage.Cast(Townsfolk.Osk, Town.On(23, 11), 2.4f, FolkGesture.LookUp, TalkId.OskFair);
        Stage.Cast(Townsfolk.Maud, Town.Slip, -0.8f, FolkGesture.Fold, TalkId.MaudFair);
    }
}
