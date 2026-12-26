namespace Markwardt.ActionSim;

/// <summary>The second day: a lantern on the roofs, tipping, food for the fair, and a knocking from far above.</summary>
/// <param name="stage">What the scripts set scenes with.</param>
internal sealed class SecondDayAct(Stage stage) : Act(stage)
{
    private readonly int points = 3;

    private TownGuide Town => field ??= new TownGuide(Stage.World.Content.Places.Plan(SceneId.Town)!, Stage.World.Content.Places.Ground(SceneId.Town));

    /// <inheritdoc />
    public override IEnumerable<Cue>? Play(StoryBeat beat, int mark)
        => beat switch
        {
            StoryBeat.Lantern => Lantern(),
            StoryBeat.Tipping => Tipping(),
            StoryBeat.Sharing => Sharing(),
            _ => null
        };

    /// <summary>The rests of the lantern: the ridges of four roofs.</summary>
    /// <param name="plan">The plan of the town.</param>
    /// <returns>The places, a little above the tiles.</returns>
    public static IReadOnlyList<Vector3> Roofs(ScenePlan plan)
        => [.. new[] { 5, 4, 2, 13 }.Select(index => plan.Buildings[index]).Select(house => house.Place + new Vector3(0, house.Eaves + house.Pitch + 0.9f, 0))];

    private IEnumerable<Cue> Lantern()
    {
        Stage.Go(SceneId.Town, Town.Home, Town.HomeYaw);
        Stage.Weather(10, TownMood.Ordinary, Signs.NoDoor | Signs.MillFalters);
        Stage.Hear(MusicTrack.Town, AmbienceKind.Shore);
        Stage.Lend(null);
        Vector3 ladder = Town.On(-34, -16.4f);
        Prop lantern = null!;
        Stage.Set(() =>
        {
            Daily();
            Stage.Cast(Townsfolk.Hale, ladder, 2.6f, FolkGesture.Point);
            Stage.Cast(Townsfolk.Posy, Town.On(-37, -18.4f), 2.4f, FolkGesture.LookUp, TalkId.PosyDay);
            lantern = Stage.Put(PropKind.Lantern, Roofs(Stage.Plan)[0]);
        });
        Stage.Lighten();
        Stage.Title(TitleId.SecondDay);
        yield return Stage.Shot(ShotId.Mill);
        Stage.Sound(SoundKind.MillStop, Town.Of(FixtureKind.Windmill).Place);
        yield return Stage.Seconds(0.5f);
        Stage.Sign(Signs.MillFalters, false);
        Stage.Bark(Townsfolk.Hale, BarkId.Lanterns, true);
        Stage.Ask(ObjectiveId.FindHale, ladder);
        yield return Stage.Run(Stage.Meet(Townsfolk.Hale, TalkId.HaleLantern, TalkId.HaleDay));
        Stage.Ask(ObjectiveId.CatchLantern, lantern.State.Position);
        Stage.Hint(HintId.Jump);
        LanternChase chase = new(Stage, lantern, Roofs(Stage.Plan));
        bool isCaught = false;
        lantern.Use = _ => isCaught = true;
        BarkId[] calls = [BarkId.OverPlank, BarkId.Waiting, BarkId.NotDown, BarkId.NearlyThere];
        int called = 0;
        yield return Stage.Until(() =>
        {
            chase.Step();
            Stage.Point(lantern.State.Position);

            if (chase.Stop > called)
            {
                called = chase.Stop;
                Stage.Bark(Townsfolk.Posy, calls[called % calls.Length], true);
            }

            Stage.Follow(Townsfolk.Posy, 3, 13);
            return isCaught;
        });
        Stage.Take(lantern);
        Stage.Sound(SoundKind.PickUp, lantern.State.Position);
        Stage.Done();
        Stage.Bark(Townsfolk.Posy, BarkId.CaughtIt, true);
        yield return Stage.Until(() => Stage.Party.All(player => player.State.Grounded));
        yield return Stage.Seconds(1);

        if (Stage.Find(Townsfolk.Posy) is { } posy && Stage.Party.FirstOrDefault() is { } hero)
        {
            Vector3 below = Town.On(hero.State.Position.X, hero.State.Position.Z);
            Stage.Cast(Townsfolk.Posy, posy.State.Position.DistanceTo(below) > 14 ? Town.On(-15.4f, 18.4f) : posy.State.Position, 0);
        }

        yield return Stage.Talk(TalkId.LanternCaught);
        Stage.FeedAll(1);
    }

    private IEnumerable<Cue> Tipping()
    {
        Begin(12.5f, Town.On(27, 11), 0.6f, Signs.NoDoor);
        Stage.Set(() =>
        {
            Daily();
            Stage.Cast(Townsfolk.Maud, Town.SlipEnd, -2.3f, FolkGesture.Fold);
            Stage.Cast(Townsfolk.Posy, Town.SlipEnd + new Vector3(-1.4f, 0, -1.7f), -2.3f, FolkGesture.Wave, TalkId.PosyDay);
        });
        Fixture raft = Town.Raft;
        Stage.Ask(ObjectiveId.FindMaudAgain, Town.SlipEnd);
        yield return Stage.Run(Stage.Meet(Townsfolk.Maud, TalkId.MaudTipping));
        TippingBout bout = new(Stage, raft.Place, raft.Yaw, new Vector2(1.75f, 2.7f));
        yield return Stage.Run(Stage.Fade(() =>
        {
            Stage.Dismiss(Townsfolk.Posy);
            Stage.Lend(WeaponId.Pole);
            bout.Begin();
        }));
        yield return Stage.Shot(ShotId.Raft);
        Stage.State.IsDuel = true;
        Stage.Ask(ObjectiveId.TipPosy, null, points);
        Stage.Hint(HintId.Lock);
        int start = Stage.Tick;
        yield return Stage.Until(() =>
        {
            bout.Step();
            Stage.State.Count = bout.Points;
            Stage.State.Hint = bout.Points == 0 && Stage.Tick - start < SimTime.Ticks(9) ? HintId.Lock : bout.Points < 2 ? HintId.Guard : HintId.Step;
            return bout.Points >= points;
        });
        Stage.State.IsDuel = false;
        Stage.Done();
        yield return Stage.Seconds(1.6f);
        yield return Stage.Run(Stage.Fade(() =>
        {
            bout.End();
            Stage.Lend(null);
            Stage.Gather(Town.SlipEnd + new Vector3(-2.2f, 0.2f, -3), 0.6f);
            Stage.Cast(Townsfolk.Posy, Town.SlipEnd + new Vector3(-0.3f, 0, 0.9f), -2.3f, FolkGesture.Stand, TalkId.PosyDay);
        }));
        yield return Stage.Talk(TalkId.TippingDone);
        Stage.GiveAll(Kit.Oilskin);
    }

    private IEnumerable<Cue> Sharing()
    {
        yield return Stage.Run(Stage.Fade(() =>
        {
            Begin(15.5f, Town.On(16, 5.6f), -2.2f, Signs.NoDoor | Signs.LateReflections);
            Stage.Set(() =>
            {
                Daily();
                Punts();
                Stage.Cast(Townsfolk.Dot, Town.BreadStall.At(0, 0, -0.75f), Town.BreadStall.Yaw, FolkGesture.Work);
                Stage.Cast(Townsfolk.Maud, Town.Slip, 0.6f, FolkGesture.Tar, TalkId.MaudDay);
                Stage.Put(PropKind.Tray, Town.BreadStall.At(-0.3f, 0.98f, 0.25f), Town.BreadStall.Yaw);
            });
        }));
        Stage.Ask(ObjectiveId.ShareFood, Town.BreadStall.At(0, 0, 1.4f), 3);
        yield return Stage.Run(Stage.Meet(Townsfolk.Dot, TalkId.DotSharing));
        Stage.FeedAll(3);

        if (Stage.Find(Townsfolk.Dot) is { } dot)
        {
            dot.State.Verb = Verb.Talk;
            dot.Use = player =>
            {
                bool isOut = player.State.Bread == 0;
                Stage.Tell(player, isOut ? TalkId.DotEmpty : TalkId.DotDay, dot, _ => Stage.Feed(player, isOut ? 2 : 0));
            };
        }

        HashSet<Townsfolk> hungry = [Townsfolk.Ida, Townsfolk.Jory, Townsfolk.Tace];

        foreach ((Townsfolk who, TalkId talk, TalkId later) in new[] { (Townsfolk.Ida, TalkId.IdaFood, TalkId.IdaDay), (Townsfolk.Jory, TalkId.JoryFood, TalkId.JoryDay), (Townsfolk.Tace, TalkId.TaceFood, TalkId.TaceDay) })
        {
            if (Stage.Find(who) is not { } somebody)
            {
                continue;
            }

            somebody.State.Verb = Verb.Give;
            somebody.Can = player => player.State.Bread > 0;
            somebody.Use = player =>
            {
                player.State.Bread--;
                Stage.Sound(SoundKind.HandOver, somebody.State.Position);
                Stage.Tell(player, talk, somebody, _ =>
                {
                    if (hungry.Remove(who))
                    {
                        Stage.State.Count++;
                        Stage.Prompt(who, later);
                    }
                });
            };
        }

        yield return Stage.Until(() =>
        {
            Stage.Point(hungry.Select(who => Stage.Find(who)?.State.Position).OfType<Vector3>().Select(place => (Vector3?)place).MinBy(place => Stage.Party.Min(player => Heading.FlatDistance(player.State.Position, place!.Value))));
            return hungry.Count == 0;
        });
        Stage.Done();

        // Nothing in town hurts, but a long day does make hungry, and what one eats helps.
        foreach (Player player in Stage.Party)
        {
            player.State.Health = player.State.MaxHealth / 2;
            player.State.Bread = Math.Max(player.State.Bread, 1);
        }

        Stage.Ask(ObjectiveId.EatSomething);
        Stage.Hint(HintId.Eat);
        yield return Stage.Until(() => Stage.Party.Any(player => player.State.Action == PlayerAction.Item));
        yield return Stage.Seconds(1.6f);
        Stage.Done();

        foreach (Player player in Stage.Party)
        {
            player.State.Health = player.State.MaxHealth;
        }

        Stage.Hear(MusicTrack.Signs, AmbienceKind.Shore);
        Stage.Sign(Signs.Rings);
        Stage.Sound(SoundKind.SkyKnock);
        yield return Stage.Seconds(1.4f);
        Stage.Bark(Townsfolk.Osk, BarkId.WhatWasThat, true);
        yield return Stage.Seconds(2.2f);
        Stage.Sound(SoundKind.SkyKnock);
        Stage.Bark(Townsfolk.Ida, BarkId.Thunder, true);
        yield return Stage.Seconds(2.6f);
        Stage.Bark(Townsfolk.Wystan, BarkId.NoCloud, true);
        Vector3 well = Town.On(-36.6f, -24.2f);
        Stage.Cast(Townsfolk.Posy, well, 2.6f, FolkGesture.LookUp);
        Stage.Ask(ObjectiveId.FindPosyCrook, well);
        yield return Stage.Until(() => Stage.IsNear(well, 16));
        Stage.Sound(SoundKind.SkyKnock);
        yield return Stage.Run(Stage.Meet(Townsfolk.Posy, TalkId.PosyKnock));
        Vector3 quay = Town.On(31.4f, 17.6f);
        Stage.Ask(ObjectiveId.GoToQuay, quay);
        Vector3[] lane = [.. new (float X, float Z)[] { (-29, -26.2f), (-24.5f, -21.2f), (-22, -13), (-15.7f, -7.5f), (-6, -2.5f), (4, -1.5f), (13.5f, 3.8f), (22, 10.6f), (30, 13.4f) }.Select(place => Town.On(place.X, place.Z))];
        Stage.Find(Townsfolk.Posy)?.Walk(6, [.. lane, quay]);
        yield return Stage.Until(() =>
        {
            Stage.State.Hour = MathF.Min(Stage.State.Hour + (SimTime.Delta / 24), 18.4f);
            return Stage.IsNear(quay, 6) && Stage.Find(Townsfolk.Posy) is { IsWalking: false };
        });
        Stage.Cast(Townsfolk.Posy, quay, 0.6f, FolkGesture.Lean);
        yield return Stage.Run(Stage.Meet(Townsfolk.Posy, TalkId.PosyReflections));
        Stage.Done();
        Stage.Darken();
        yield return Stage.Seconds(1.6f);
    }

    private void Begin(float hour, Vector3 place, float yaw, Signs signs)
    {
        if (Stage.World.Scene != SceneId.Town || Stage.Find(Townsfolk.Osk) is null)
        {
            Stage.Go(SceneId.Town, place, yaw);
        }

        Stage.Weather(hour, TownMood.Ordinary, signs);
        Stage.Hear(MusicTrack.Town, AmbienceKind.Shore);
        Stage.Lend(null);
    }

    private void Daily()
    {
        Stage.Cast(Townsfolk.Nell, Town.Post, Town.House(HouseUse.Post).FacingYaw, FolkGesture.Work, TalkId.NellDay);
        Stage.Cast(Townsfolk.Merrin, Town.WashHouse, Town.House(HouseUse.WashHouse).FacingYaw + MathF.PI, FolkGesture.Work, TalkId.MerrinDay);
        Stage.Cast(Townsfolk.Osk, Town.Nets, Town.Look(Town.Nets, Town.On(32.4f, 11)), FolkGesture.Work, TalkId.OskDay);
        Stage.Cast(Townsfolk.Orrin, Town.Along(14, 0.2f), Town.PlatformYaw, FolkGesture.Sweep, TalkId.OrrinDay);
        Stage.Cast(Townsfolk.Dot, Town.Bakery, Town.House(HouseUse.Bakery).FacingYaw, FolkGesture.Work, TalkId.DotDay);
        Stage.Cast(Townsfolk.Ida, Town.SeatOn(Town.LandingBench, -0.45f), Town.LandingBench.Yaw, FolkGesture.Sit, TalkId.IdaDay);
        Stage.Cast(Townsfolk.Wystan, Town.SeatOn(Town.LandingBench, 0.45f), Town.LandingBench.Yaw, FolkGesture.Sit, TalkId.WystanDay);
        Stage.Cast(Townsfolk.Jory, Town.On(-30.4f, 9.6f), -2.4f, FolkGesture.Garden, TalkId.JoryDay);
        Stage.Cast(Townsfolk.Tace, Town.On(-26.8f, -29.8f), -0.7f, FolkGesture.Fiddle, TalkId.TaceDay);
        Building doorless = Town.DoorlessHouse;
        Stage.Show(PropKind.None, doorless.Doorstep(0.4f) + new Vector3(0, 0.4f, 0), TalkId.NoDoor);
        Stage.Show(PropKind.None, Stage.Plan.Buildings[12].Doorstep(0.4f) + new Vector3(0, 0.4f, 0), TalkId.Lintel);
    }

    private void Punts()
    {
        foreach (Vector3 place in Town.Punts)
        {
            Stage.Put(PropKind.Punt, place, 0.64f, Verb.Board, player => Stage.Board(player));
        }
    }
}
