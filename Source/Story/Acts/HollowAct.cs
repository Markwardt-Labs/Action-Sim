namespace Markwardt.LingeringSky;

/// <summary>The changed town: the Halt that holds longest, and the three errands out from it in any order.</summary>
/// <param name="stage">What the scripts set scenes with.</param>
internal sealed class HollowAct(Stage stage) : Act(stage)
{
    private readonly Signs changed = Signs.NoDoor | Signs.Break | Signs.MillStopped | Signs.Gauges | Signs.Folding;

    private TownGuide Town => field ??= new TownGuide(Stage.World.Content.Places.Plan(SceneId.Town)!, Stage.World.Content.Places.Ground(SceneId.Town));

    /// <inheritdoc />
    public override IEnumerable<Cue>? Play(StoryBeat beat, int mark)
        => beat switch
        {
            StoryBeat.Halt => Halt(),
            StoryBeat.FoldedPlanks => FoldedPlanks(mark),
            StoryBeat.DryMere => DryMere(mark),
            StoryBeat.LongRise => LongRise(mark),
            _ => null
        };

    private int Trips => BitOperations.PopCount((uint)Stage.Errands);

    private IEnumerable<Cue> Halt()
    {
        bool isFirst = Trips == 0;
        bool isBack = Stage.World.Scene != SceneId.Town;
        Stage.Weather(isFirst ? 7 : 7 + Trips, TownMood.Hollow, changed);
        Stage.Go(SceneId.Town, isFirst || !isBack ? Town.Along(12, 0.2f) : new Vector3(74, 1.95f, 0.2f), isFirst ? Town.PlatformYaw : 1.8f);
        Stage.Hear(MusicTrack.Hollow, AmbienceKind.Hollow);
        Stage.GiveAll(Kit.Knife | Kit.Pole | Kit.Mallet);

        foreach (Player player in Stage.Party.Where(player => player.Own is null or WeaponId.Bare))
        {
            Stage.Choose(player, WeaponId.Knife);
        }

        Stage.Lend(null);
        Stage.Heal();
        bool isLeaving = false;
        Stage.Set(() =>
        {
            Yard();
            Ways(() => isLeaving = true);
        });
        Stage.Lighten();

        if (isFirst)
        {
            Stage.Title(TitleId.Hollow);
            yield return Stage.Shot(ShotId.Waking);
            yield return Stage.Talk(TalkId.WakePlatform);
            Prop core = Stage.Put(PropKind.Core, Core, Town.Engine.Yaw);
            yield return Stage.Run(Stage.Listen(ShotId.Engine, TalkId.EngineLook));
            Stage.Hint(HintId.Gear);
        }
        else if (Trips == 1)
        {
            yield return Stage.Talk(TalkId.PosyFirstBack);
        }
        else if (Trips == 2)
        {
            yield return Stage.Talk(TalkId.PosySecondBack);

            if (Stage.State.TrainName == 0)
            {
                yield return Stage.Talk(TalkId.NameTrain, Name);
            }
        }

        if (Stage.Errands == Errands.All)
        {
            Stage.Turn(StoryBeat.Magpie);
            yield break;
        }

        Prompts();
        Stage.Ask(ObjectiveId.ThreeErrands, Town.WalkMiddle, 3);
        Stage.State.Count = Trips;
        yield return Stage.Until(() => isLeaving);
    }

    private void Name(int choice)
    {
        if (choice is >= 0 and < 6)
        {
            Stage.State.TrainName = choice + 1;
        }
    }

    private void Prompts()
    {
        Stage.Prompt(Townsfolk.Posy, TalkId.PosyHalt);
        Stage.Prompt(Townsfolk.Orrin, TalkId.OrrinWaits);

        if (Trips > 0)
        {
            // The paint stands by the shed, and can be gone back to as often as anyone likes.
            Prop paint = Stage.Put(PropKind.Paint, Town.House(HouseUse.GoodsShed).Doorstep(1.2f, 2.2f), 0.3f, Verb.Paint);
            paint.Use = player => Stage.Tell(player, TalkId.PaintTrain, null, choice =>
            {
                if (choice is >= 0 and < 6)
                {
                    Stage.State.TrainColor = choice + 1;
                    Stage.Sound(SoundKind.TaskDone, Town.Engine.Place);
                }
            });
        }

        if (Trips > 1)
        {
            Prop name = Stage.Put(PropKind.Paint, Town.Along(31, -1.4f), 0.8f, Verb.Paint, null, 1);
            name.Use = player => Stage.Tell(player, TalkId.RenameTrain, null, Name);
        }
    }

    private Vector3 Core => Town.Along(27.4f, -1.2f);

    // Everybody who has not been reached stands where the end of the fair left them, and grows faint.
    private void Yard()
    {
        int faint = 30 + (Trips * 25);
        Stage.Cast(Townsfolk.Posy, Town.Along(25.6f, -0.8f), Town.PlatformYaw, FolkGesture.Mend);
        Stage.Cast(Townsfolk.Orrin, Town.Along(15, 0.6f), Town.PlatformYaw, FolkGesture.Sweep);
        Stage.Cast(Townsfolk.Ida, Town.SeatOn(Town.WalkBench, -0.3f), Town.WalkBench.Yaw, FolkGesture.Sit, TalkId.IdaFaint).State.Faint = faint;
        Stage.Cast(Townsfolk.Wystan, Town.On(94, 3.6f), 2.6f, FolkGesture.Stand, TalkId.WystanFaint).State.Faint = faint;
        Stage.Cast(Townsfolk.Tace, new Vector3(75.6f, 1.95f, 1.4f), -1.3f, FolkGesture.Fiddle, TalkId.TaceFaint).State.Faint = faint;
        Stage.Cast(Townsfolk.Nell, Town.WaitingRoom.At(3.4f, 0, 0.4f), Town.WaitingRoom.Yaw, FolkGesture.Fold, TalkId.NellFaint).State.Faint = faint;
        Stage.Cast(Townsfolk.Hale, Town.On(121, 1.4f), 0.6f, FolkGesture.Lantern, TalkId.HaleFaint).State.Faint = faint;

        if (Stage.Errands != Errands.All)
        {
            Stage.Put(PropKind.Core, Core, Town.Engine.Yaw).State.Stage = Trips;
        }
    }

    // Where the walk used to reach the shore it reaches three other places now.
    private void Ways(Action leave)
    {
        foreach ((Errands errand, StoryBeat beat, Vector3 place, int variant) in new[] { (Errands.Planks, StoryBeat.FoldedPlanks, new Vector3(56.4f, 1.92f, 11), 0), (Errands.Mere, StoryBeat.DryMere, new(52, 1.92f, 9), 1), (Errands.Rise, StoryBeat.LongRise, new(56, 1.92f, 5.9f), 2) })
        {
            bool isDone = Stage.Errands.HasFlag(errand);
            Prop way = Stage.Put(PropKind.Passage, place, 2.1f, isDone ? Verb.None : Verb.Go, null, variant);
            way.State.Stage = isDone ? 1 : 0;

            if (!isDone)
            {
                way.Use = _ =>
                {
                    leave();
                    Stage.Turn(beat);
                };
            }
        }
    }

    private IEnumerable<Cue> FoldedPlanks(int mark)
    {
        yield return Stage.Run(Enter(SceneId.FoldedPlanks, TitleId.FoldedPlanks, mark switch { 0 => null, 1 => "middle", _ => "ledge" }));
        ScenePlan plan = Stage.Plan;
        bool isTaken = false;
        Stage.Set(() =>
        {
            Stage.Cast(Townsfolk.Chandler, plan.Spots["chandler"], 0.4f, FolkGesture.Work, TalkId.ChandlerHolds).State.Holds = PropKind.Parcel;
            Stage.Hide(plan.Spots["corner"], Kit.BentNail);
            Stage.Hide(plan.Spots["west"] + new Vector3(-1.2f, 0, 1.2f), Kit.None, 1);
            Stage.Put(PropKind.ToolBag, plan.Spots["tools"], 0, Verb.None);
        });

        if (mark == 0)
        {
            yield return Stage.Shot(ShotId.EndOfPlanks);
            Stage.Ask(ObjectiveId.EndOfPlanks);
            yield return Stage.Until(() => Stage.IsNear(plan.Spots["chandler"], 7));
            Wander(EnemyKind.Mote, plan.Spots["stairs"], 2);
            yield return Stage.Until(() => Stage.IsNear(plan.Spots["middle"], 7.4f) && Stage.Party.Any(player => player.State.Position.Y > 6));
            Stage.Bark(Townsfolk.Chandler, BarkId.Rattling);
            Stage.Reach(1);
        }

        if (mark <= 1)
        {
            Stage.Ask(ObjectiveId.EndOfPlanks);
            yield return Stage.Run(Stage.Fight("Middle", [EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Darter], [EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Darter]));
            Stage.Reach(2);
        }

        Stage.Ask(ObjectiveId.FindTools, plan.Spots["shop"]);
        yield return Stage.Until(() => Stage.IsNear(plan.Spots["shop"], 9) && Stage.Party.Any(player => player.State.Position.Y > 10));
        Stage.State.Track = MusicTrack.Battle;
        yield return Stage.Run(Stage.Fight("Shop", [EnemyKind.Brood, EnemyKind.Mote, EnemyKind.Mote]));
        Stage.State.Track = MusicTrack.Hollow;
        Prop bag = Stage.Put(PropKind.ToolBag, plan.Spots["tools"], 0, Verb.Take, _ => isTaken = true);
        Stage.Point(plan.Spots["tools"]);
        yield return Stage.Until(() => isTaken);
        Stage.Take(bag);
        Stage.Sound(SoundKind.PickUp, plan.Spots["tools"]);
        Stage.Cast(Townsfolk.Chandler, plan.Spots["shop"] + new Vector3(2.4f, 0, -7.4f), 0, FolkGesture.Fold);
        yield return Stage.Talk(TalkId.ChandlerFree);
        yield return Stage.Run(Return(Errands.Planks));
    }

    private IEnumerable<Cue> DryMere(int mark)
    {
        yield return Stage.Run(Enter(SceneId.DryMere, TitleId.DryMere, mark switch { 0 => null, 1 => "deep", _ => "deep" }));
        ScenePlan plan = Stage.Plan;
        bool isTaken = false;
        Stage.Set(() =>
        {
            Stage.Cast(Townsfolk.Maud, plan.Spots["maud"], 1.3f, FolkGesture.Tar, TalkId.MaudHolds);
            Stage.Hide(plan.Spots["corner"], Kit.GlassChip);
            Stage.Hide(plan.Spots["wreck"], Kit.None, 1, 1);
            Stage.Put(PropKind.LampGlass, plan.Spots["glass"], 0, Verb.None);

            if (Stage.Party.Any(player => !player.State.Kit.HasFlag(Kit.Doll)))
            {
                Things(plan.Spots["shelf"]);
            }
        });

        if (mark == 0)
        {
            yield return Stage.Shot(ShotId.Boathouse);
            Stage.Ask(ObjectiveId.FindBoathouse, plan.Spots["shallows"]);
            yield return Stage.Until(() => Stage.IsNear(plan.Spots["shallows"], 8));
            Stage.Hint(HintId.Step);
            yield return Stage.Run(Stage.Fight("Shallows", [EnemyKind.Darter, EnemyKind.Darter], [EnemyKind.Darter, EnemyKind.Darter, EnemyKind.Darter]));
            Stage.Ask(ObjectiveId.FindBoathouse, plan.Spots["maud"]);
            yield return Stage.Until(() => Stage.IsNear(plan.Spots["maud"], 9) || Stage.IsNear(plan.Spots["hulk"], 9));
            Stage.Point(plan.Spots["shelf"]);
            yield return Stage.Until(() => Stage.Party.All(player => player.State.Kit.HasFlag(Kit.Doll)) || Stage.IsNear(plan.Spots["deep"], 9));
            Stage.Point(plan.Spots["deep"]);
            yield return Stage.Until(() => Stage.IsNear(plan.Spots["deep"], 9));

            // Nobody leaves the shelf behind, whether they stopped at it or not.
            TakeThings();
            Stage.Reach(1);
        }

        if (mark <= 1)
        {
            Stage.Ask(ObjectiveId.FindBoathouse);
            yield return Stage.Run(Stage.Fight("Deep", [EnemyKind.Darter, EnemyKind.Darter, EnemyKind.Mote, EnemyKind.Mote], [EnemyKind.Darter, EnemyKind.Darter, EnemyKind.Darter]));
            Stage.Reach(2);
        }

        Stage.Ask(ObjectiveId.FindGlass, plan.Spots["lair"]);
        yield return Stage.Until(() => Stage.IsNear(plan.Spots["lair"], 8));
        Stage.State.Track = MusicTrack.Battle;
        yield return Stage.Run(Stage.Fight("Lair", [EnemyKind.Longjaw]));
        Stage.State.Track = MusicTrack.Hollow;
        Prop glass = Stage.Put(PropKind.LampGlass, plan.Spots["glass"], 0, Verb.Take, _ => isTaken = true);
        Stage.Point(plan.Spots["glass"]);
        yield return Stage.Until(() => isTaken);
        Stage.Take(glass);
        Stage.Sound(SoundKind.PickUp, plan.Spots["glass"]);
        Stage.Cast(Townsfolk.Maud, plan.Spots["lair"] + new Vector3(4, 0, -5), 0.4f, FolkGesture.Tar);
        yield return Stage.Talk(TalkId.MaudFree);
        yield return Stage.Run(Return(Errands.Mere));
    }

    private IEnumerable<Cue> LongRise(int mark)
    {
        yield return Stage.Run(Enter(SceneId.LongRise, TitleId.LongRise, mark switch { 0 => null, 1 => "wall", _ => "steps" }));
        ScenePlan plan = Stage.Plan;
        bool isTaken = false;
        bool hasTurned = false;
        Prop key = null!;
        Stage.Rescue.Set("lane", mark == 0);
        Stage.Set(() =>
        {
            Stage.Hide(plan.Spots["corner"], Kit.HeronFeather);
            Stage.Hide(plan.Spots["ledge"], Kit.None, 1);
            key = Stage.Put(PropKind.Key, plan.Spots["key"], 0, Verb.None);
        });

        if (mark == 0)
        {
            // The lane comes round to its own foot until somebody stops to talk to the one who has been climbing it all day.
            void Turn(Player player, Fold fold)
                => hasTurned = true;

            yield return Stage.Shot(ShotId.MillTop);
            Stage.Rescue.Folded += Turn;
            Stage.Ask(ObjectiveId.ClimbRise, plan.Spots["bend"]);
            yield return Stage.Until(() => hasTurned);
            Stage.Rescue.Folded -= Turn;
            Stage.Sound(SoundKind.Fold);
            Folk dot = Stage.Cast(Townsfolk.Dot, plan.Spots["dot"], 0.1f, FolkGesture.Carry);
            dot.State.Holds = PropKind.Basket;
            Stage.Point(plan.Spots["dot"]);
            yield return Stage.Run(Stage.Meet(Townsfolk.Dot, TalkId.DotHolds, TalkId.DotHolds));
            Stage.FeedAll(1);
            Stage.Rescue.Set("lane", false);
            Stage.Point(plan.Spots["wall"]);
            yield return Stage.Until(() => Stage.IsNear(plan.Spots["wall"], 6.5f));
            Stage.Reach(1);
        }

        if (mark <= 1)
        {
            Stage.Ask(ObjectiveId.ClimbRise);
            Stage.Hint(HintId.Guard);
            yield return Stage.Run(Stage.Fight("Wall", [EnemyKind.Mote, EnemyKind.Mote, EnemyKind.Darter], [EnemyKind.Lancer, EnemyKind.Mote]));
            Stage.Reach(2);
        }

        Stage.Ask(ObjectiveId.FindKey, plan.Spots["mill"]);
        yield return Stage.Until(() => Stage.IsNear(plan.Spots["mill"], 9.5f) && Stage.Party.Any(player => player.State.Position.Y > 13));
        Stage.State.Track = MusicTrack.Battle;
        Stage.Bark(Townsfolk.Dot, BarkId.Ringing, true);
        yield return Stage.Run(Stage.Fight("Mill", [EnemyKind.Toller]));
        Stage.State.Track = MusicTrack.Hollow;
        key.State.Verb = Verb.Take;
        key.Use = _ => isTaken = true;
        Stage.Point(plan.Spots["key"]);
        yield return Stage.Until(() => isTaken);
        Stage.Take(key);
        Stage.Sound(SoundKind.PickUp, plan.Spots["key"]);
        yield return Stage.Talk(TalkId.KeyFound);
        Vector3 free = plan.Spots["mill"] + new Vector3(3, 0, 5);
        Stage.Cast(Townsfolk.Dot, free, 0, FolkGesture.Carry).State.Holds = PropKind.Basket;
        Stage.Point(free);
        Stage.Rescue.Set("lane", true);
        yield return Stage.Run(Stage.Meet(Townsfolk.Dot, TalkId.DotFree));
        Stage.FeedAll(2);
        yield return Stage.Run(Return(Errands.Rise));
    }

    private IEnumerable<Cue> Enter(SceneId scene, TitleId title, string? spot)
        => Stage.Fade(() =>
        {
            ScenePlan plan = Stage.World.Content.Places.Plan(scene)!;
            Stage.Weather(9, TownMood.Hollow, changed);
            Stage.Set(() =>
            {
            });
            Stage.Go(scene, spot is null ? plan.Arrival : plan.Spots[spot], spot is null ? plan.ArrivalYaw : MathF.PI);
            Stage.Hear(MusicTrack.Hollow, AmbienceKind.Hollow);
            Stage.Lend(null);
            Stage.Heal();

            if (spot is null)
            {
                Stage.Title(title);
            }
        });

    private IEnumerable<Cue> Return(Errands errand)
    {
        Stage.Done();
        Stage.Finish(errand);
        Stage.Darken();
        yield return Stage.Seconds(0.8f);
        Stage.Turn(StoryBeat.Halt);
    }

    private void Things(Vector3 shelf)
    {
        float yaw = Stage.Plan.Fixtures.First(fixture => fixture.Kind == FixtureKind.Hulk).Yaw;
        List<Prop> things = [];

        foreach ((PropKind kind, float aside) in new[] { (PropKind.Top, -0.95f), (PropKind.OarBlade, 0f), (PropKind.Doll, 0.95f) })
        {
            Prop thing = Stage.Put(kind, shelf + (Heading.Right(yaw) * aside), yaw, Verb.Take);
            thing.Use = player => Stage.Tell(player, TalkId.ShelfTaken, null, _ =>
            {
                TakeThings();
                things.ForEach(Stage.Take);
            });
            things.Add(thing);
        }
    }

    private void TakeThings()
        => Stage.GiveAll(Kit.Top | Kit.OarBlade | Kit.Doll);

    private void Wander(EnemyKind kind, Vector3 place, int count)
    {
        for (int index = 0; index < count + Stage.Friends; index++)
        {
            Stage.Spawn(kind, place + (new Vector3(MathF.Sin(index * 2.1f), 0, MathF.Cos(index * 2.1f)) * 1.2f));
        }
    }
}
