namespace Markwardt.LingeringSky;

/// <summary>The Magpie on the Long Walk, the train that leaves its rails, and what the things from the shelf remember.</summary>
/// <param name="stage">What the scripts set scenes with.</param>
internal sealed class LeavingAct(Stage stage) : Act(stage)
{
    private readonly Signs changed = Signs.NoDoor | Signs.Break | Signs.MillStopped | Signs.Gauges | Signs.Folding;
    private readonly int glideFrom = 130;
    private readonly int glideTicks = 260;
    private readonly int turnedBy = 10;

    private readonly Vector3 posyPlace = new(1.02f, 1.1f, -2.95f);
    private readonly Vector3 orrinPlace = new(-0.1f, 1.1f, -3.1f);

    private TownGuide Town => field ??= new TownGuide(Stage.World.Content.Places.Plan(SceneId.Town)!, Stage.World.Content.Places.Ground(SceneId.Town));

    private Vector3 Core => Town.Along(27.4f, -1.2f);

    private Vector3 Perch => Town.WalkMiddle + new Vector3(-5, 0, 2);

    /// <inheritdoc />
    public override IEnumerable<Cue>? Play(StoryBeat beat, int mark)
        => beat switch
        {
            StoryBeat.Magpie => Magpie(mark),
            StoryBeat.Departure => Departure(),
            StoryBeat.Memories => Memories(),
            StoryBeat.End => End(),
            _ => null
        };

    private IEnumerable<Cue> Magpie(int mark)
    {
        Stage.Go(SceneId.Town, mark == 0 ? Town.Along(22, 0.6f) : new Vector3(76, 1.95f, 0), mark == 0 ? 1.2f : -1.4f);
        Stage.Weather(12, TownMood.Hollow, changed | (mark == 0 ? Signs.None : Signs.EngineLit));
        Stage.Hear(MusicTrack.Hollow, AmbienceKind.Hollow);
        Stage.Lend(null);
        Stage.Heal();
        Stage.Set(() =>
        {
            Stage.Cast(Townsfolk.Posy, Town.Along(25.6f, -0.8f), Town.PlatformYaw, FolkGesture.Mend);
            Stage.Cast(Townsfolk.Orrin, Town.Along(28.6f, 0), Town.PlatformYaw + MathF.PI, FolkGesture.Hold);
            Stage.Put(PropKind.Core, Core, Town.Engine.Yaw).State.Stage = mark == 0 ? 3 : 4;
        });
        Stage.Lighten();

        if (mark == 0)
        {
            yield return Stage.Run(Stage.Listen(ShotId.Engine, TalkId.PosyMends));
            Stage.Sound(SoundKind.EngineCatch, Town.Engine.Place);
            Stage.Sign(Signs.EngineLit);
            Stage.Put(PropKind.Core, Core, Town.Engine.Yaw).Turn(4, Stage.Tick);
            yield return Stage.Seconds(0.8f);
            yield return Stage.Talk(TalkId.EngineCatches);
            Stage.Sound(SoundKind.Caw);
            yield return Stage.Run(Land());
            yield return Stage.Run(Stage.Fade(() =>
            {
                Stage.Gather(new Vector3(77, 1.95f, -0.8f), -1.4f);
                Stage.Enclose("Walk");
            }));
            Stage.Reach(1);
        }

        Stage.Title(TitleId.Magpie);
        Stage.State.Track = MusicTrack.Magpie;
        Stage.Ask(ObjectiveId.HoldWalk);
        Stage.Enclose("Walk");
        Enemy magpie = Stage.World.Enemies.FirstOrDefault(enemy => enemy.Definition.Kind == EnemyKind.Magpie) ?? Stage.Spawn(EnemyKind.Magpie, Perch);
        Stage.State.Boss = magpie.Id;
        BarkId[] calls = [BarkId.LikesLight, BarkId.HoldOn, BarkId.Pulling, BarkId.Nearly];
        int start = Stage.Tick;
        int called = 0;
        yield return Stage.Until(() =>
        {
            Stage.Recall("Walk");

            if (called < calls.Length && Stage.Tick - start > SimTime.Ticks(6 + (called * 24)))
            {
                Stage.Bark(Townsfolk.Posy, calls[called++], true);
            }

            if (Stage.Party.Any(player => player.State.IsAlive && player.State.Health < player.State.MaxHealth / 3 && player.State.Bread + player.State.Jam > 0))
            {
                Stage.Hint(HintId.Eat);
            }

            return magpie.State.Action == EnemyAction.Dying || !Stage.World.Enemies.Contains(magpie);
        });

        // It is wounded and lets go of part of what it holds, and that is the first light any of them has ever held.
        foreach (Enemy other in Stage.World.Enemies.Where(enemy => enemy != magpie).ToArray())
        {
            Stage.World.Remove(other);
        }

        Stage.State.Boss = 0;
        Stage.World.Enclose(0);
        Stage.Restore();
        Stage.Hear(MusicTrack.None, AmbienceKind.Hollow);
        Stage.Sound(SoundKind.Energy);
        Stage.State.Shot = ShotId.MagpieFlees;
        Stage.State.ShotStart = Stage.Tick;
        int until = Stage.Tick + Stage.World.Content.Shots[ShotId.MagpieFlees].Length;
        yield return Stage.Until(() =>
        {
            Stage.Freeze();
            return Stage.Tick >= until;
        });
        Stage.State.Shot = ShotId.None;
        Stage.Thaw();

        foreach (Player player in Stage.Party)
        {
            player.State.Energy = Math.Max(player.State.Energy, Tuning.MythGift);
        }

        Stage.Title(TitleId.Energy);
        yield return Stage.Seconds(3.4f);
        Stage.Cast(Townsfolk.Posy, new Vector3(79.6f, 1.95f, -2.4f), -1.4f);
        yield return Stage.Talk(TalkId.MagpieFlees);
        Stage.Done();
    }

    // It comes out of the hole in the sky, down onto the walk, and calls once it stands.
    private IEnumerable<Cue> Land()
    {
        int start = Stage.Tick;
        Enemy? magpie = null;
        Cue shot = Stage.Shot(ShotId.MagpieComes);
        yield return Stage.Until(() =>
        {
            if (magpie is null && Stage.Tick - start >= glideFrom)
            {
                magpie = Stage.Spawn(EnemyKind.Magpie, Perch);
                magpie.State.ActionEnd = Stage.Tick + glideTicks;
            }

            return shot.IsOver!();
        });
    }

    private IEnumerable<Cue> Departure()
    {
        yield return Stage.Run(Stage.Dim(() =>
        {
            Stage.Go(SceneId.Town, Town.Along(18, 0.4f), Town.PlatformYaw + MathF.PI);
            Stage.Weather(13, TownMood.Hollow, changed | Signs.EngineLit);
            Stage.Hear(MusicTrack.Hollow, AmbienceKind.Hollow);
            Stage.Lend(null);
            Stage.Heal();
            Stage.Set(() =>
            {
                Stage.Cast(Townsfolk.Posy, Town.Along(20.4f, -0.4f), Town.Look(Town.Along(20, 0), Town.Along(10, 0)));
                Stage.Cast(Townsfolk.Orrin, Town.Along(26, 0.4f), Town.Look(Town.Along(20, 0), Town.Along(10, 0)));
            });
        }));
        yield return Stage.Talk(TalkId.Coats);
        Stage.GiveAll(Kit.TravelingCoat);
        TakeThings();

        foreach (Player player in Stage.Party)
        {
            player.State.Dress = Dress.TravelingCoat;
        }

        yield return Stage.Seconds(1);
        bool isAboard = false;
        Prop step = Stage.Put(PropKind.Passage, Town.Along(13, -1.9f), Town.PlatformYaw + MathF.PI, Verb.Board, _ => isAboard = true, 3);
        Stage.Ask(ObjectiveId.BoardTrain, step.State.Position);
        yield return Stage.Until(() => isAboard);
        Stage.Done();
        Stage.Take(step);
        yield return Stage.Run(Stage.Listen(ShotId.Whistle, TalkId.OrrinWhistle));
        Stage.Sound(SoundKind.TrainWhistle);
        Stage.Sign(Signs.TrainAway);
        Stage.Hear(MusicTrack.Departure, AmbienceKind.Train);

        // The train itself runs now, and those who were on the platform are aboard.
        Stage.Set(() =>
        {
            Stage.Put(PropKind.Engine, Town.Engine.Place, Town.Engine.Yaw).State.Since = Stage.Tick;
            Stage.Put(PropKind.Car, Town.Engine.Place, Town.Engine.Yaw, Verb.None, null, 0).State.Since = Stage.Tick;
            Stage.Put(PropKind.Car, Town.Engine.Place + new Vector3(0, 0, 0.5f), Town.Engine.Yaw, Verb.None, null, 1).State.Since = Stage.Tick;
            Stage.Seat(Townsfolk.Posy, posyPlace, 0, FolkGesture.Point);
            Stage.Seat(Townsfolk.Orrin, orrinPlace, 0, FolkGesture.Hips);
        });
        Stage.State.IsHidden = true;
        yield return Stage.Shot(ShotId.Leaving);

        // Nobody can see that the rails end before the mist has opened, so nobody speaks of it before either.
        ShotBook shots = Stage.World.Content.Shots;
        int reached = shots[ShotId.Leaving].Length;
        RunOn(reached);
        yield return Stage.Shot(ShotId.RailsEnd, TalkId.RailsEnd);
        reached += shots[ShotId.RailsEnd].Length;
        RunOn(reached);
        bool isOut = false;
        bool isAlight = false;
        int alight = SimTime.Ticks(Stage.World.Content.Places.Departure.SparkTime) - reached;
        yield return Stage.Shot(ShotId.ThinAir, gone =>
        {
            if (!isAlight && gone >= alight)
            {
                isAlight = true;
                Stage.Sound(SoundKind.Energy);
            }

            if (!isOut && gone >= shots[ShotId.ThinAir].Reveal)
            {
                isOut = true;
                LeaveWorld();
            }
        });
        reached += shots[ShotId.ThinAir].Length;
        LeaveWorld();
        RunOn(reached);
        yield return Stage.Shot(ShotId.Away);
        Stage.Darken();
        yield return Stage.Seconds(1);
        Stage.State.IsHidden = false;
    }

    private void LeaveWorld()
        => Stage.Weather(0, TownMood.Void, changed | Signs.EngineLit | Signs.TrainAway);

    // When a shot is cut short the train is already where the next one finds it.
    private void RunOn(int gone)
    {
        foreach (Prop part in Stage.Props.Where(prop => prop.State.Kind is PropKind.Engine or PropKind.Car && Stage.Tick - prop.State.Since < gone - turnedBy))
        {
            part.State.Since = Stage.Tick - gone;
        }
    }

    private IEnumerable<Cue> Memories()
    {
        Stage.Go(SceneId.Train);
        ScenePlan plan = Stage.Plan;
        Stage.Weather(0, TownMood.Void, Signs.Gauges | Signs.TrainAway | Signs.EngineLit);
        Stage.Hear(MusicTrack.Cars, AmbienceKind.Train);
        Stage.Lend(null);
        Stage.State.IsHidden = false;
        TakeThings();
        Stage.Heal();
        Dictionary<PropKind, Prop> things = [];
        Stage.Set(() =>
        {
            Stage.Cast(Townsfolk.Posy, plan.Spots["posy"], -MathF.PI * 0.5f, FolkGesture.Sit);
            Stage.Cast(Townsfolk.Orrin, plan.Spots["orrin"], MathF.PI, FolkGesture.Stand);
            things[PropKind.Top] = Stage.Put(PropKind.Top, plan.Spots["top"], 0);
            things[PropKind.OarBlade] = Stage.Put(PropKind.OarBlade, plan.Spots["oar"], 0);
            things[PropKind.Doll] = Stage.Put(PropKind.Doll, plan.Spots["doll"], 0);
        });
        Stage.Lighten();
        yield return Stage.Talk(TalkId.Outside);
        yield return Stage.Talk(TalkId.PosyCars);
        Stage.Ask(ObjectiveId.ListenToThings, plan.Spots["oar"], 3);
        HashSet<PropKind> heard = [];

        foreach ((PropKind kind, TalkId talk) in new[] { (PropKind.Top, TalkId.MemoryTop), (PropKind.OarBlade, TalkId.MemoryOar), (PropKind.Doll, TalkId.MemoryDoll) })
        {
            Prop thing = things[kind];
            thing.State.Verb = Verb.Hold;
            thing.State.Stage = 1;
            thing.Use = player =>
            {
                Stage.Sound(SoundKind.Memory, thing.State.Position);
                Stage.Tell(player, talk, null, _ =>
                {
                    heard.Add(kind);
                    thing.State.Stage = 0;
                    Stage.State.Count = heard.Count;
                });
            };
        }

        yield return Stage.Until(() => heard.Count == 3);

        // Every hero keeps hold of one, and may still think it over until all have.
        Stage.Hint(HintId.None);
        HashSet<int> asked = [];

        foreach (Prop thing in things.Values)
        {
            thing.Use = Choose;
        }

        // Some are still listening to one of the things when the last is heard, and are asked as soon as they are done. Whoever does not know yet is left alone until they take hold of one of them.
        yield return Stage.Until(() =>
        {
            foreach (Player player in Stage.Heroes.Where(player => player.State is { Skill: SkillId.None, IsAlive: true } && !asked.Contains(player.Id)))
            {
                Choose(player);
            }

            return Stage.Heroes.All(player => player.State.Skill != SkillId.None);
        });
        Stage.Done();

        foreach (Prop thing in things.Values)
        {
            thing.Use = null;
            thing.State.Verb = Verb.None;
        }

        yield return Stage.Seconds(0.8f);
        yield return Stage.Talk(TalkId.PosySack);
        yield return Stage.Run(Try(plan));
        yield return Stage.Seconds(1.4f);
        yield return Stage.Talk(TalkId.PosyTomorrow);
        Stage.Darken();
        yield return Stage.Seconds(1.6f);

        void Choose(Player player)
            => Stage.Tell(player, TalkId.ChooseMemory, null, choice =>
            {
                asked.Add(player.Id);
                Learn(player, choice);
            });
    }

    // The sack comes back at whoever shoves it, and whoever tries what they saw has done enough.
    private IEnumerable<Cue> Try(ScenePlan plan)
    {
        Stage.Ask(ObjectiveId.TryIt, null, Stage.Heroes.Count());
        Enemy sack = Stage.Spawn(EnemyKind.Sack, plan.Spots["sack"]);
        HashSet<int> tried = [];
        int start = Stage.Tick;
        yield return Stage.Until(() =>
        {
            foreach (Player player in Stage.Party)
            {
                PlayerState state = player.State;
                state.Health = state.MaxHealth;
                bool isIt = state.Skill switch
                {
                    SkillId.Roll => state.Action == PlayerAction.Dodge && state.Param == 1,
                    SkillId.Riposte => state.Action == PlayerAction.Move && state.Param == (int)MoveId.Riposte,
                    _ => state.Action == PlayerAction.Move && state.Param == (int)MoveId.SpringUp
                };

                if (isIt && tried.Add(player.Id))
                {
                    Stage.State.Count = tried.Count;
                    Stage.Bark(Townsfolk.Posy, BarkId.ThatOne, true);
                }
            }

            Stage.Hint(Stage.Heroes.FirstOrDefault(player => !tried.Contains(player.Id))?.State.Skill switch { SkillId.Roll => HintId.Roll, SkillId.Riposte => HintId.Riposte, SkillId.SpringUp => HintId.SpringUp, _ => HintId.None });
            return Stage.Heroes.All(player => tried.Contains(player.Id) || player.State.Skill == SkillId.None) || Stage.Tick - start > SimTime.Ticks(150);
        });
        yield return Stage.Seconds(2);
        Stage.World.Remove(sack);
        Stage.Done();
    }

    private void Learn(Player player, int choice)
    {
        SkillId skill = choice switch { 0 => SkillId.Roll, 1 => SkillId.Riposte, 2 => SkillId.SpringUp, _ => SkillId.None };

        if (skill == SkillId.None)
        {
            return;
        }

        player.State.Skill = skill;
        Stage.Refit(player);
        Stage.Sound(SoundKind.Charm, player.State.Position);
    }

    private IEnumerable<Cue> End()
    {
        if (Stage.World.Scene != SceneId.Train || !Stage.State.Signs.HasFlag(Signs.TrainAway))
        {
            Stage.Go(SceneId.Train);
            Stage.Weather(0, TownMood.Void, Signs.Gauges | Signs.TrainAway | Signs.EngineLit);
            Stage.Lend(null);
        }

        Stage.Hear(MusicTrack.Cars, AmbienceKind.Train);
        Stage.Title(TitleId.End);
        Stage.Darken();
        yield return Stage.Seconds(9);
        ScenePlan plan = Stage.Plan;
        Stage.Set(() =>
        {
            Stage.Cast(Townsfolk.Posy, plan.Spots["posy"], -MathF.PI * 0.5f, FolkGesture.Sit, TalkId.PosyWaits);
            Stage.Cast(Townsfolk.Orrin, plan.Spots["orrin"], MathF.PI, FolkGesture.Whistle, TalkId.OrrinWaits);
        });
        Stage.Lighten();

        // The story rests here until there is more of it. The sack stays up for whoever wants another go.
        Stage.Spawn(EnemyKind.Sack, plan.Spots["sack"]);
        yield return Stage.Until(() => false);
    }

    private void TakeThings()
        => Stage.GiveAll(Kit.Top | Kit.OarBlade | Kit.Doll);
}
