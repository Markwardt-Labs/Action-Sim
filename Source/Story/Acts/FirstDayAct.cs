namespace Markwardt.ActionSim;

/// <summary>The first day: bread, parcels, reeds and pegs, the box at dusk and the evening at the hulk.</summary>
/// <param name="stage">What the scripts set scenes with.</param>
internal sealed class FirstDayAct(Stage stage) : Act(stage)
{
    private readonly float arrival = 6;

    private TownGuide Town => field ??= new TownGuide(Stage.World.Content.Places.Plan(SceneId.Town)!, Stage.World.Content.Places.Ground(SceneId.Town));

    /// <inheritdoc />
    public override IEnumerable<Cue>? Play(StoryBeat beat, int mark)
        => beat switch
        {
            StoryBeat.BreadRound => BreadRound(),
            StoryBeat.Parcels => Parcels(),
            StoryBeat.Reeds => Reeds(),
            StoryBeat.FirstDusk => FirstDusk(),
            StoryBeat.Shelf => Shelf(),
            _ => null
        };

    private IEnumerable<Cue> BreadRound()
    {
        Stage.Go(SceneId.Town, Town.Home, Town.HomeYaw);
        Stage.Weather(8, TownMood.Ordinary, Signs.None);
        Stage.Hear(MusicTrack.Town, AmbienceKind.Shore);
        Stage.Lend(null);
        Stage.Set(() =>
        {
            Daily();
            Stage.Cast(Townsfolk.Dot, Town.Bakery, Town.House(HouseUse.Bakery).FacingYaw, FolkGesture.Work);
            Stage.Cast(Townsfolk.Posy, Town.On(-30.6f, -23.4f), 2.2f, FolkGesture.Mend, TalkId.PosyDay);
        });
        Stage.Title(TitleId.Chapter);
        yield return Stage.Shot(ShotId.Arrival);
        Stage.Hint(HintId.Move);
        Stage.Ask(ObjectiveId.FindDot, Town.Bakery);
        yield return Stage.Until(() => Stage.IsNear(Town.Bakery, 7));
        Stage.Hint(HintId.Talk);
        yield return Stage.Run(Stage.Meet(Townsfolk.Dot, TalkId.DotMorning));

        foreach (Player player in Stage.Party)
        {
            player.State.Carry = PropKind.Basket;
        }

        (Townsfolk Who, TalkId Talk, TalkId Later)[] round =
        [
            (Townsfolk.Nell, TalkId.NellBread, TalkId.NellDay), (Townsfolk.Merrin, TalkId.MerrinBread, TalkId.MerrinDay), (Townsfolk.Osk, TalkId.OskBread, TalkId.OskDay), (Townsfolk.Orrin, TalkId.OrrinBread, TalkId.OrrinDay)
        ];
        HashSet<Townsfolk> open = [.. round.Select(stop => stop.Who)];
        Stage.Ask(ObjectiveId.CarryBread, null, round.Length);

        foreach ((Townsfolk who, TalkId talk, TalkId later) in round)
        {
            if (Stage.Find(who) is not { } somebody)
            {
                continue;
            }

            somebody.State.Verb = Verb.Give;
            somebody.Use = player => Stage.Tell(player, talk, somebody, _ =>
            {
                if (open.Remove(who))
                {
                    Stage.State.Count++;
                    Stage.Sound(SoundKind.HandOver, somebody.State.Position);
                    Stage.Prompt(who, later);
                }
            });
        }

        yield return Stage.Until(() =>
        {
            Point(open);
            return open.Count == 0;
        });

        foreach (Player player in Stage.Party)
        {
            player.State.Carry = PropKind.None;
        }

        Stage.Done();
        Stage.Ask(ObjectiveId.ReturnToDot, Town.Bakery);
        Stage.Hint(HintId.Sprint);
        yield return Stage.Run(Stage.Meet(Townsfolk.Dot, TalkId.DotDone, TalkId.DotDay));
        Stage.Done();
        Stage.FeedAll(1);
        Stage.GiveAll(Kit.BakersButton);
        Stage.GiveAll(Kit.Apron);
    }

    private IEnumerable<Cue> Parcels()
    {
        Begin(10.5f, Town.House(HouseUse.Bakery).Doorstep(1.6f), Town.House(HouseUse.Bakery).FacingYaw);
        Stage.Set(() =>
        {
            Daily();
            Punts();
            Stage.Cast(Townsfolk.Maud, Town.Slip, 0.6f, FolkGesture.Tar, TalkId.MaudDay);
            Stage.Cast(Townsfolk.Chandler, Town.Chandlery, Town.House(HouseUse.Chandlery).FacingYaw, FolkGesture.Work, TalkId.ChandlerDay).State.Holds = PropKind.Parcel;
            Stage.Show(PropKind.Drop, Town.Slip + new Vector3(2.3f, 0, -0.8f), TalkId.OarDrop, 0.7f);
        });
        Stage.Ask(ObjectiveId.FindMaud, Town.Slip);
        yield return Stage.Run(Stage.Meet(Townsfolk.Maud, TalkId.MaudParcels, TalkId.MaudDay));
        Stage.Ask(ObjectiveId.PoleParcels, Town.Stage);
        Stage.Hint(HintId.Punt);
        yield return Stage.Until(() => Stage.Party.Any(player => player.State.Riding == 0 && MathF.Min(player.State.Position.DistanceTo(Town.Stage), player.State.Position.DistanceTo(Town.Chandlery)) < 6));
        Stage.State.Hint = HintId.None;
        Stage.Ask(ObjectiveId.TalkChandler, Town.Chandlery);
        yield return Stage.Run(Stage.Meet(Townsfolk.Chandler, TalkId.ChandlerParcels, TalkId.ChandlerDay, Verb.Give));
        Stage.Lend(WeaponId.Pole);
        Stage.Ask(ObjectiveId.KnockFloats, Town.Floats[1], 3 + Stage.Friends);
        Stage.Hint(HintId.Pole);

        foreach (Vector3 place in Town.Floats.Take(Stage.State.Goal))
        {
            Prop post = Stage.Put(PropKind.Float, place, 0, health: 3);
            post.Harm = (_, move) => move.Id is MoveId.PoleLunge or MoveId.PoleAir ? 3 : 1;
            post.Broken = _ =>
            {
                Stage.State.Count++;
                Stage.Sound(SoundKind.TaskDone, place);
                Stage.Bark(Townsfolk.Chandler, BarkId.FloatDown);
            };
        }

        yield return Stage.Until(() => Stage.State.Count >= Stage.State.Goal);
        yield return Stage.Seconds(0.8f);
        Stage.Done();
        Stage.Lend(null);
        Stage.Ask(ObjectiveId.TalkChandler, Town.Chandlery);
        yield return Stage.Run(Stage.Meet(Townsfolk.Chandler, TalkId.ChandlerDone, TalkId.ChandlerDay));
        Stage.Done();
        Stage.FeedAll(1, 1);
        Stage.GiveAll(Kit.CorkFloat);
    }

    private IEnumerable<Cue> Reeds()
    {
        Begin(13.5f, Town.Chandlery, Town.House(HouseUse.Chandlery).FacingYaw);
        Stage.Set(() =>
        {
            Daily();
            Punts();
            Stage.Cast(Townsfolk.Maud, Town.Slip, 0.6f, FolkGesture.Tar, TalkId.MaudDay);
            Stage.Cast(Townsfolk.Chandler, Town.Chandlery, Town.House(HouseUse.Chandlery).FacingYaw, FolkGesture.Work, TalkId.ChandlerDay).State.Holds = PropKind.Parcel;
            Stage.Cast(Townsfolk.Posy, Town.Boards, -1.2f, FolkGesture.Wave);
            Stage.Put(PropKind.Punt, new Vector3(-29.4f, 0, 87), 1.2f, Verb.Board, Board);
        });
        Prop[] pegs = [.. Town.Pegs.Take(3 + Stage.Friends).Select(place => Stage.Put(PropKind.Peg, place))];
        Prop[] reeds = [.. Town.Reeds.Take(5 + Stage.Friends).Select(place => Stage.Put(PropKind.Reeds, place, 0, health: 3))];
        Stage.Ask(ObjectiveId.FindPosy, Town.Boards);
        yield return Stage.Until(() => Stage.IsNear(Town.Boards, 12));
        yield return Stage.Run(Stage.Meet(Townsfolk.Posy, TalkId.PosyReeds));
        Stage.Lend(WeaponId.Knife);
        Stage.Ask(ObjectiveId.CutReeds, null, reeds.Length);
        Stage.Hint(HintId.Knife);

        foreach (Prop reed in reeds)
        {
            reed.Broken = _ =>
            {
                Stage.State.Count++;
                Stage.Sound(SoundKind.TaskDone, reed.State.Position);
                Stage.Bark(Townsfolk.Posy, BarkId.GoodSwing);
            };
        }

        yield return Stage.Until(() =>
        {
            Stage.Point(reeds.FirstOrDefault(reed => reed.State.Health > 0)?.State.Position);
            Follow(Townsfolk.Posy, 3.4f);
            return Stage.State.Count >= Stage.State.Goal;
        });
        Stage.Done();
        yield return Stage.Seconds(0.6f);
        yield return Stage.Run(Stage.Await(Townsfolk.Posy));
        yield return Stage.Talk(TalkId.PosyPegs);
        Stage.Lend(WeaponId.Mallet);
        Stage.Ask(ObjectiveId.KnockPegs, null, pegs.Length);
        Stage.Hint(HintId.Mallet);

        foreach (Prop peg in pegs)
        {
            peg.State.Health = 4;

            // A peg goes in at one stroke when the stroke has been held back long enough, and in many otherwise.
            peg.Harm = (_, move) => move.Id switch { MoveId.MalletSmash => 4, MoveId.MalletHalf => 2, _ => 1 };
            peg.Broken = _ =>
            {
                Stage.State.Count++;
                Stage.Sound(SoundKind.TaskDone, peg.State.Position);
                Stage.Bark(Townsfolk.Posy, BarkId.OnePeg);
            };
        }

        yield return Stage.Until(() =>
        {
            Stage.Point(pegs.FirstOrDefault(peg => peg.State.Health > 0)?.State.Position);
            Follow(Townsfolk.Posy, 3.4f);
            return Stage.State.Count >= Stage.State.Goal;
        });
        Stage.Done();
        yield return Stage.Seconds(0.8f);
        Stage.Lend(null);
        yield return Stage.Talk(TalkId.PosyPath);
        Stage.GiveAll(Kit.TwineKnot);
    }

    private IEnumerable<Cue> FirstDusk()
    {
        yield return Stage.Run(Stage.Fade(() =>
        {
            Begin(18.3f, Town.On(28, 10.6f), 1.7f);
            Dusk();
        }));
        Stage.Ask(ObjectiveId.WindBox, Town.Box);
        bool isWound = false;
        Prop box = Stage.Put(PropKind.MusicBox, Town.Box, Town.WaitingRoom.Yaw + MathF.PI, Verb.Wind, _ => isWound = true);
        yield return Stage.Until(() => isWound);
        box.State.Verb = Verb.None;
        box.Turn(1, Stage.Tick);
        Stage.Sound(SoundKind.BoxWind, Town.Box);
        Stage.Hear(MusicTrack.Box, AmbienceKind.Evening);
        yield return Stage.Talk(TalkId.BoxWound);
        Stage.Sign(Signs.BoxPlays);
        Stage.Done();
        Stage.Weather(18.8f, TownMood.Ordinary, Signs.BoxPlays);
        yield return Stage.Shot(ShotId.BoxPlays);
        Stage.Bark(Townsfolk.Orrin, BarkId.ThereItGoes);
    }

    private IEnumerable<Cue> Shelf()
    {
        if (Stage.Find(Townsfolk.Orrin) is null || !Stage.State.Signs.HasFlag(Signs.BoxPlays))
        {
            Begin(18.8f, Town.Platform, Town.PlatformYaw);
            Dusk();
            Stage.Put(PropKind.MusicBox, Town.Box, Town.WaitingRoom.Yaw + MathF.PI).State.Stage = 1;
        }

        Fixture hulk = Town.Hulk;
        Vector3 cabin = hulk.At(-0.9f, 1.5f, -6.38f);
        Stage.Hear(MusicTrack.Box, AmbienceKind.Evening);
        Stage.Weather(18.8f, TownMood.Ordinary, Signs.BoxPlays);
        Stage.Cast(Townsfolk.Posy, cabin, hulk.Yaw, FolkGesture.Sit);
        Prop[] things = [.. ShelfProps()];
        Stage.Ask(ObjectiveId.GoToHulk, cabin);
        int start = Stage.Tick;
        yield return Stage.Until(() =>
        {
            // The light goes while they cross the town.
            Stage.State.Hour = MathF.Min(18.8f + ((Stage.Tick - start) / (float)SimTime.Ticks(70)), 20);
            return Stage.IsNear(cabin, 9);
        });
        Stage.Hear(MusicTrack.Evening, AmbienceKind.Evening);
        yield return Stage.Run(Stage.Meet(Townsfolk.Posy, TalkId.PosyShelf));
        Stage.Ask(ObjectiveId.LookAtShelf, hulk.At(0, 2.8f, -8.8f), things.Length);
        HashSet<int> seen = [];

        foreach ((Prop thing, TalkId talk) in things.Zip([TalkId.LookTop, TalkId.LookOar, TalkId.LookDoll]))
        {
            thing.State.Verb = Verb.Look;
            thing.Use = player => Stage.Tell(player, talk, null, _ =>
            {
                seen.Add(thing.Id);
                Stage.State.Count = seen.Count;
            });
        }

        yield return Stage.Until(() => seen.Count == things.Length);
        Stage.Done();
        yield return Stage.Talk(TalkId.PosyNight);
        Stage.Darken();
        yield return Stage.Seconds(1.4f);
    }

    // The things on the shelf in the hulk, left to right.
    private IEnumerable<Prop> ShelfProps()
    {
        Fixture hulk = Town.Hulk;
        yield return Stage.Put(PropKind.Top, hulk.At(-0.95f, 2.8f, -8.75f), hulk.Yaw);
        yield return Stage.Put(PropKind.OarBlade, hulk.At(0, 2.8f, -8.8f), hulk.Yaw);
        yield return Stage.Put(PropKind.Doll, hulk.At(0.95f, 2.8f, -8.75f), hulk.Yaw);
    }

    private void Begin(float hour, Vector3 place, float yaw)
    {
        // Loaded from a saved journey, the town is empty yet. Played on, everyone simply stays where they are.
        if (Stage.World.Scene != SceneId.Town || Stage.Find(Townsfolk.Osk) is null)
        {
            Stage.Go(SceneId.Town, place, yaw);
        }

        Stage.Weather(hour, TownMood.Ordinary, Signs.None);
        Stage.Hear(MusicTrack.Town, AmbienceKind.Shore);
        Stage.Lend(null);
    }

    private void Daily()
    {
        Stage.Cast(Townsfolk.Nell, Town.Post, Town.House(HouseUse.Post).FacingYaw, FolkGesture.Work, TalkId.NellDay);
        Stage.Cast(Townsfolk.Merrin, Town.WashHouse, Town.House(HouseUse.WashHouse).FacingYaw + MathF.PI, FolkGesture.Work, TalkId.MerrinDay);
        Stage.Cast(Townsfolk.Osk, Town.Nets, Town.Look(Town.Nets, Town.On(32.4f, 11)), FolkGesture.Work, TalkId.OskDay);
        Stage.Cast(Townsfolk.Orrin, Town.Mill, Town.Look(Town.Mill, Town.Of(FixtureKind.Windmill).Place), FolkGesture.Oil, TalkId.OrrinDay);
        Stage.Cast(Townsfolk.Dot, Town.Bakery, Town.House(HouseUse.Bakery).FacingYaw, FolkGesture.Work, TalkId.DotDay);
        Stage.Cast(Townsfolk.Ida, Town.SeatOn(Town.LandingBench, -0.45f), Town.LandingBench.Yaw, FolkGesture.Sit, TalkId.IdaDay);
        Stage.Cast(Townsfolk.Wystan, Town.SeatOn(Town.LandingBench, 0.45f), Town.LandingBench.Yaw, FolkGesture.Sit, TalkId.WystanDay);
        Stage.Cast(Townsfolk.Jory, Town.On(-58.6f, 1.4f), 1.1f, FolkGesture.Garden, TalkId.JoryDay);
        Stage.Cast(Townsfolk.Tace, Town.On(-26.8f, -29.8f), -0.7f, FolkGesture.Fiddle, TalkId.TaceDay);
        Stage.Cast(Townsfolk.Hale, Town.On(-44.4f, -29.4f), 1, FolkGesture.Lantern, TalkId.HaleDay);
        Oddities();
    }

    private void Dusk()
    {
        Stage.Set(() =>
        {
            Punts();
            Stage.Cast(Townsfolk.Orrin, Town.Along(14, 0.2f), Town.PlatformYaw, FolkGesture.Sweep, TalkId.OrrinDusk);
            Stage.Cast(Townsfolk.Maud, Town.Slip, 0.6f, FolkGesture.Fold, TalkId.MaudDay);
            Stage.Cast(Townsfolk.Osk, Town.On(20.8f, 8.8f), 0.6f, FolkGesture.Stand, TalkId.OskDay);
            Stage.Cast(Townsfolk.Ida, Town.SeatOn(Town.LandingBench, -0.45f), Town.LandingBench.Yaw, FolkGesture.Sit, TalkId.IdaDay);
            Stage.Cast(Townsfolk.Wystan, Town.SeatOn(Town.LandingBench, 0.45f), Town.LandingBench.Yaw, FolkGesture.Sit, TalkId.WystanDay);
            Stage.Cast(Townsfolk.Tace, Town.On(-26.8f, -29.8f), -0.7f, FolkGesture.Fiddle, TalkId.TaceDay);
            Stage.Cast(Townsfolk.Hale, Town.On(8.6f, 5.2f), 1.4f, FolkGesture.Lantern, TalkId.HaleDay);
            Oddities();
        });
    }

    private void Oddities()
    {
        Building first = Stage.Plan.Buildings[5];
        Building next = Stage.Plan.Buildings[6];
        Stage.Show(PropKind.Slate, Town.House(HouseUse.Bakery).Doorstep(0.06f, 1.3f) + new Vector3(0, 1.3f, 0), TalkId.Slate, first.FacingYaw);
        Stage.Show(PropKind.Slate, next.Doorstep(0.06f, 1.2f) + new Vector3(0, 1.5f, 0), TalkId.MissingNumber, next.FacingYaw).State.Variant = 1;
        Stage.Show(PropKind.Door, Town.On(-60.4f, -11.2f), TalkId.BlindDoor, 0.33f);
    }

    private void Punts()
    {
        foreach (Vector3 place in Town.Punts)
        {
            Stage.Put(PropKind.Punt, place, 0.64f, Verb.Board, Board);
        }
    }

    private void Board(Player player)
        => Stage.Board(player);

    // The one who is still waiting for bread and nearest to a hero is pointed at.
    private void Point(HashSet<Townsfolk> open)
        => Stage.Point(open.Select(who => Stage.Find(who)?.State.Position).OfType<Vector3>().Select(place => (Vector3?)place).MinBy(place => Stage.Party.Min(player => Heading.FlatDistance(player.State.Position, place!.Value))));

    private void Follow(Townsfolk who, float behind)
        => Stage.Follow(who, behind, arrival);
}
