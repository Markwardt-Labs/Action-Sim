namespace Markwardt.ActionSim;

/// <summary>Turns what happens in a match or in the story into sparks, sounds, a shaking camera and lines on the display.</summary>
internal sealed class EventDirector
{
    /// <summary>Starts listening to the world.</summary>
    /// <param name="content">The game content.</param>
    /// <param name="world">The world as it is shown.</param>
    /// <param name="effects">Where sparks go.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="hud">The display.</param>
    /// <param name="client">The connection to the host, which knows the names.</param>
    public EventDirector(IGameContent content, WorldView world, EffectLayer effects, SoundStage sounds, CameraRig camera, Hud hud, GameClient client)
    {
        this.content = content;
        this.world = world;
        this.effects = effects;
        this.sounds = sounds;
        this.camera = camera;
        this.hud = hud;
        feed = hud.Feed;
        this.client = client;
        world.Gathered += place => sounds.Play(SoundKind.Orb, place, -10);
        world.Fired += place => sounds.Play(SoundKind.Shot, place, -3, 0.8f);
        world.Heard += (place, cue) => sounds.Play(cue.Sound, place, cue.Volume, cue.Pitch);
    }

    private readonly IGameContent content;
    private readonly WorldView world;
    private readonly EffectLayer effects;
    private readonly SoundStage sounds;
    private readonly CameraRig camera;
    private readonly Hud hud;
    private readonly FeedPanel feed;
    private readonly GameClient client;
    private readonly Dictionary<int, (PlayerAction Action, int Param, int Start, int Jump, int Beats)> doing = [];
    private readonly Dictionary<int, (Vector3 Place, float Gone)> strides = [];
    private readonly float stride = 1.35f;
    private readonly float earshot = 24;
    private readonly Color foe = new(1, 0.35f, 0.6f);
    private readonly Color steel = new(0.75f, 0.9f, 1);
    private MatchPhase phase;

    /// <summary>Shows something that happened.</summary>
    /// <param name="happening">What happened.</param>
    public void Handle(GameEvent happening)
    {
        int self = world.SelfId;
        Vector3 place = happening.Position;
        Vector3 toEye = camera.Lens.GlobalPosition - place;
        HitFlags flags = (HitFlags)happening.Flags;

        switch (happening.Kind)
        {
            case GameEventKind.Hit when happening.Value == 0 && world.Enemy(happening.Source) is not null:
                // Wind pushes and does no harm.
                effects.Burst(place, Colors.White with { A = 0.6f }, 12, 5, 0.45f, 0.14f, SparkShape.Glow, 0, 1);
                sounds.Play(SoundKind.Whoosh, place, -2, 0.7f);
                camera.Shake(happening.Target == self ? 0.2f : 0);
                break;

            case GameEventKind.Hit:
                bool isHeavy = IsHeavy(flags, happening.Value);
                Color tint = world.Player(happening.Source) is { } striker ? striker.Edge : foe;
                effects.Flash(place, Colors.White.Lerp(tint, 0.4f), isHeavy ? 1.2f : 0.75f, 0.13f);
                effects.Burst(place, tint, isHeavy ? 18 : 9, isHeavy ? 10 : 6.5f, 0.32f, 0.09f, SparkShape.Star, 6);
                effects.Ring(place, tint, 0.15f, isHeavy ? 2 : 1.15f, 0.2f, 0.78f, toEye);
                world.Enemy(happening.Target)?.Hurt();
                world.Player(happening.Target)?.Hurt();
                sounds.Play(WeaponOf(happening.Source) == WeaponId.Mallet ? SoundKind.MalletHit : isHeavy ? SoundKind.HeavyHit : SoundKind.Hit, place, isHeavy ? 0 : -3);

                if (isHeavy)
                {
                    effects.Light(place, tint, 1.5f, 6, 0.2f);
                }

                camera.Shake(happening.Target == self ? (isHeavy ? 0.6f : 0.35f) : happening.Source == self ? (isHeavy ? 0.32f : 0.1f) : 0);
                break;

            case GameEventKind.Guarded:
                effects.Ring(place, steel, 0.2f, 1.5f, 0.25f, 0.7f, toEye);
                effects.Burst(place, steel, 12, 8, 0.3f, 0.08f, SparkShape.Star, 10);
                effects.Flash(place, Colors.White, 0.8f, 0.12f);
                sounds.Play(SoundKind.Guard, place);
                camera.Shake(happening.Target == self ? 0.22f : 0);
                break;

            case GameEventKind.Deflected:
                effects.Burst(place, new Color(0.8f, 0.8f, 0.9f), 8, 7, 0.25f, 0.07f, SparkShape.Star, 12);
                world.Enemy(happening.Target)?.Ward();
                sounds.Play(SoundKind.Deflect, place, -2);
                break;

            case GameEventKind.Evaded:
                effects.Ring(place, Colors.White with { A = 0.6f }, 0.3f, 1.1f, 0.2f, 0.85f, toEye);
                break;

            case GameEventKind.Reflected:
                effects.Flash(place, new Color(1, 0.9f, 0.5f), 1, 0.16f);
                effects.Ring(place, new Color(1, 0.9f, 0.5f), 0.2f, 1.6f, 0.25f, 0.75f, toEye);
                sounds.Play(SoundKind.Mirror, place);
                break;

            case GameEventKind.Defeated:
                EnemyDefinition fallen = content.Enemies[(EnemyKind)happening.Flags];
                effects.Burst(place, new Color(0.5f, 0.3f, 1), 26, 8, 0.7f, 0.16f, SparkShape.Soft, -3);
                effects.Burst(place, foe, 14, 6, 0.6f, 0.1f, SparkShape.Star);
                effects.Shell(place, foe, 0.3f, fallen.Radius * 3, 0.35f);
                sounds.Play(SoundKind.Defeat, place, fallen.Weight == EnemyWeight.Boss ? 4 : 0, fallen.Weight >= EnemyWeight.Heavy ? 0.7f : 1);

                if (fallen.Weight == EnemyWeight.Boss)
                {
                    camera.Shake(0.8f);

                    // A Myth of the story is not gone, only hurt enough to leave.
                    if (world.Story is null)
                    {
                        effects.Pillar(place with { Y = place.Y - (fallen.Height * 0.5f) }, foe, 2.2f, 30, 1.4f, 0.6f);
                        feed.Add($"{Name(happening.Source)} defeated {fallen.Name}", new Color(1, 0.85f, 0.4f));
                    }
                }

                break;

            case GameEventKind.Downed:
                effects.Burst(place, new Color(1, 0.5f, 0.5f), 24, 7, 0.7f, 0.12f, SparkShape.Star, 4, 0.5f);
                effects.Ring(Foot(place) + new Vector3(0, 0.06f, 0), new Color(1, 0.4f, 0.4f), 0.4f, 3, 0.5f);
                sounds.Play(SoundKind.Fall, place);
                feed.Add(client.Roster.ContainsKey(happening.Source) && happening.Source != happening.Target ? $"{Name(happening.Source)} felled {Name(happening.Target)}" : $"{Name(happening.Target)} fell", new Color(1, 0.6f, 0.6f));
                break;

            case GameEventKind.Revived or GameEventKind.Raised:
                effects.Pillar(Foot(place), new Color(0.6f, 1, 0.8f), 0.5f, 7, 0.7f);
                effects.Shell(place, new Color(0.6f, 1, 0.8f), 0.4f, 1.7f, 0.5f);
                sounds.Play(SoundKind.Revive, place);
                break;

            case GameEventKind.Cast:
                Cast(happening);
                break;

            case GameEventKind.Reacted:
                effects.Flash(place, new Color(0.5f, 1, 0.7f), 1.5f, 0.2f);
                effects.Ring(place, new Color(0.5f, 1, 0.7f), 0.3f, 2.4f, 0.3f, 0.8f, toEye);
                sounds.Play(SoundKind.Reaction, place);
                break;

            case GameEventKind.Transformed:
                sounds.Play(SoundKind.Transform, place);
                camera.Shake(happening.Source == self ? 0.3f : 0);
                break;

            case GameEventKind.Used when (CommandCode)happening.Value is CommandCode.Bread or CommandCode.Jam:
                effects.Burst(place, new Color(1, 0.85f, 0.6f), 9, 2, 0.6f, 0.07f, SparkShape.Glow, 2, 1);
                sounds.Play(SoundKind.Eat, place, -4);
                break;

            case GameEventKind.Used:
                effects.Burst(place, (CommandCode)happening.Value == CommandCode.Tonic ? new Color(0.5f, 1, 0.6f) : new Color(0.5f, 0.7f, 1), 14, 3, 0.7f, 0.09f, SparkShape.Star, -3, 1);
                sounds.Play(SoundKind.Heal, place, -5, 1.3f);
                break;

            case GameEventKind.Healed:
                effects.Burst(place, new Color(0.5f, 1, 0.6f), 16, 3.5f, 0.8f, 0.1f, SparkShape.Star, -3.5f, 1);
                break;

            case GameEventKind.Spawned when content.Enemies[(EnemyKind)happening.Value] is { IsPlayful: true } or { IsUnbeatable: true }:
                break;

            case GameEventKind.Spawned:
                EnemyDefinition entering = content.Enemies[(EnemyKind)happening.Value];
                effects.Pillar(place with { Y = place.Y - entering.Hover }, new Color(0.55f, 0.3f, 1), entering.Radius * 1.5f, 6 + (entering.Height * 2), 0.6f, 0.5f);
                effects.Ring(place with { Y = place.Y - entering.Hover + 0.06f }, foe, 0.3f, entering.Radius * 3, 0.5f);
                sounds.Play(SoundKind.Spawn, place, entering.Weight == EnemyWeight.Boss ? 5 : -2, entering.Weight == EnemyWeight.Boss ? 0.6f : 1);
                break;

            case GameEventKind.Quake:
                effects.Ring(place with { Y = place.Y + 0.06f }, new Color(1, 0.8f, 0.5f), 0.5f, 4, 0.4f, 0.6f);
                effects.Burst(place, new Color(0.9f, 0.8f, 0.7f), 20, 7, 0.6f, 0.2f, SparkShape.Glow, 12, 1);
                sounds.Play(SoundKind.Quake, place, 2);
                camera.Shake(Math.Clamp(1.2f - (place.DistanceTo(world.SelfPosition) * 0.06f), 0, 0.7f));
                break;

            case GameEventKind.Revenge:
                sounds.Play(SoundKind.Roar, place, 4);
                camera.Shake(0.5f);
                break;

            case GameEventKind.Splashed:
                bool isWet = happening.Flags == 0;
                effects.Burst(place, isWet ? new Color(0.8f, 0.95f, 1) : new Color(0.9f, 0.9f, 1), 26, 6.5f, 0.8f, 0.14f, SparkShape.Glow, 13, 4);
                effects.Ring(place + new Vector3(0, 0.05f, 0), Colors.White with { A = 0.7f }, 0.3f, 2.4f, 0.7f);
                sounds.Play(isWet ? SoundKind.Splash : SoundKind.Whoosh, place);
                break;

            case GameEventKind.Finished:
                hud.Story.Objective.Finish();
                break;

            case GameEventKind.Found when happening.Target == self:
                hud.Story.Finds.Tell((Kit)happening.Value, happening.Flags == 1);
                break;

            case GameEventKind.Barked:
                hud.Story.Barks.Say((Townsfolk)happening.Flags, (BarkId)happening.Value, place);
                break;

            case GameEventKind.Struck:
                Strike((PropKind)happening.Flags, happening.Value, place);
                break;

            case GameEventKind.Sounded when happening.Flags == 1:
                sounds.Play((SoundKind)happening.Value);
                break;

            case GameEventKind.Sounded:
                sounds.Play((SoundKind)happening.Value, place);
                break;

            case GameEventKind.Scored:
                sounds.Play(SoundKind.Cheer, place, -4);
                break;

            case GameEventKind.Joined when !hud.IsStory || happening.Source != world.SelfId:
                feed.Add($"{happening.Text} joined", new Color(0.7f, 0.9f, 1));
                sounds.Play(SoundKind.MenuConfirm, -6);
                break;

            case GameEventKind.Left:
                feed.Add($"{happening.Text} left", new Color(0.7f, 0.7f, 0.8f));
                break;
        }
    }

    /// <summary>Listens for what makes a sound without being an event: blades swung, jumps, dodges and the turns of the match.</summary>
    public void Watch()
    {
        foreach (ScoreLine line in world.Scores)
        {
            (PlayerState state, double tick) = line.Id == world.SelfId && world.Self is { } self ? (self, client.PredictedTick) : (line.State, world.Tick);
            SoundKind[] heard = [.. Beats(state).Where(beat => tick >= state.ActionStart + beat.Tick).Select(beat => beat.Sound)];
            (PlayerAction Action, int Param, int Start, int Jump, int Beats) now = (state.Action, state.Param, state.ActionStart, state.JumpTick, heard.Length);
            Vector3 place = world.CenterOf(line.Id) ?? state.Center;

            if (doing.TryGetValue(line.Id, out (PlayerAction Action, int Param, int Start, int Jump, int Beats) before))
            {
                bool isNew = (now.Action, now.Param, now.Start) != (before.Action, before.Param, before.Start);

                if (isNew && now.Action is PlayerAction.Dodge or PlayerAction.Slide)
                {
                    sounds.Play(SoundKind.Whoosh, place, -6);
                }
                else if (!isNew && now.Jump != before.Jump)
                {
                    sounds.Play(SoundKind.Jump, place, -8);
                }

                if (heard.Length > (isNew ? 0 : before.Beats))
                {
                    sounds.Play(heard[^1], place, heard[^1] == SoundKind.Shot ? -4 : -5);
                }
            }

            doing[line.Id] = now;
            Tread(line.Id, state.Position, state.Grounded && state.Riding == 0 && state.Action is PlayerAction.Idle, -17);
        }

        foreach ((int id, FolkState somebody) in world.Folk)
        {
            Tread(id, somebody.Position, true, -21);
        }

        if (world.Match.Phase != phase)
        {
            phase = world.Match.Phase;

            if (phase == MatchPhase.Intro)
            {
                sounds.Play(SoundKind.RoundStart, -2);
            }
            else if (phase is MatchPhase.Cleared or MatchPhase.Results)
            {
                sounds.Play(SoundKind.RoundClear, -2);
            }
        }
    }

    // When a move is heard: a blade a little before it cuts, so that it is loudest while it comes by, and a shot as it leaves the hand. A swing held back is heard building up.
    private IEnumerable<(int Tick, SoundKind Sound)> Beats(PlayerState state)
        => state.Action switch
        {
            PlayerAction.Move when content.Moves.Find((MoveId)state.Param) is { } move => [.. move.Hits.Select(hit => (IsHeavy(hit.Flags, hit.Power) ? hit.Start - 6 : hit.Start - 2, SwingOf(state.Weapon, hit))), .. move.Shots.Select(shot => (shot.Tick, SoundKind.Shot))],
            PlayerAction.Charge => [(6, SoundKind.ChargeUp), (content.Weapons[state.Weapon].ChargeTicks, SoundKind.ChargeFull)],
            _ => []
        };

    private SoundKind SwingOf(WeaponId weapon, HitDefinition hit)
        => weapon switch
        {
            WeaponId.Knife => SoundKind.KnifeSwing,
            WeaponId.Pole => SoundKind.PoleSwing,
            WeaponId.Mallet => SoundKind.MalletSwing,
            _ => IsHeavy(hit.Flags, hit.Power) ? SoundKind.HeavySwing : SoundKind.Swing
        };

    private WeaponId? WeaponOf(int id)
        => world.Scores.FirstOrDefault(line => line.Id == id)?.State.Weapon;

    // The ground below a place, which is level on the plaza only.
    private Vector3 Foot(Vector3 place)
        => place with { Y = camera.Ground?.Floor(place, 1.2f) ?? 0 };

    // Lets the steps of somebody be heard, each as what the ground there is made of.
    private void Tread(int id, Vector3 place, bool isWalking, float volume)
    {
        (Vector3 last, float gone) = strides.GetValueOrDefault(id, (place, 0));
        float far = Heading.FlatDistance(last, place);

        if (!isWalking || far > 2)
        {
            gone = stride * 0.6f;
        }
        else if ((gone += far) > stride)
        {
            gone -= stride;

            if (place.DistanceTo(world.SelfPosition) < earshot)
            {
                sounds.Play((camera.Ground?.SurfaceAt(place) ?? Surface.Stone) switch
                {
                    Surface.Wood => SoundKind.StepWood,
                    Surface.Grass or Surface.Sand => SoundKind.StepGrass,
                    Surface.Wet => SoundKind.StepWet,
                    _ => SoundKind.StepStone
                }, place, volume);
            }
        }

        strides[id] = (place, gone);
    }

    // What a thing of the story does when it is struck.
    private void Strike(PropKind kind, int left, Vector3 place)
    {
        (SoundKind sound, Color tint) = kind switch
        {
            PropKind.Reeds => (SoundKind.ReedCut, new Color(0.72f, 0.74f, 0.36f)),
            PropKind.Peg => (SoundKind.Peg, new Color(0.85f, 0.68f, 0.45f)),
            _ => (SoundKind.Knock, new Color(0.9f, 0.6f, 0.4f))
        };
        effects.Burst(place, tint, left == 0 ? 18 : 9, 4, 0.6f, 0.09f, SparkShape.Glow, 9, 2);
        effects.Flash(place, Colors.White, 0.5f, 0.1f);
        sounds.Play(sound, place, 0, left == 0 ? 1 : 0.94f);
        camera.Shake(0.08f);
    }

    private bool IsHeavy(HitFlags flags, float power)
        => (flags & (HitFlags.Finisher | HitFlags.Launch | HitFlags.Slam | HitFlags.Tumble)) != 0 || power >= 30;

    private void Cast(GameEvent happening)
    {
        Vector3 hand = world.Player(happening.Source)?.CastHand ?? happening.Position;
        (SoundKind sound, Color tint) = (SpellId)happening.Value switch
        {
            SpellId.Flare => (SoundKind.Fire, new Color(1, 0.5f, 0.15f)),
            SpellId.Frost => (SoundKind.Ice, new Color(0.55f, 0.9f, 1)),
            SpellId.Volt => (SoundKind.Thunder, new Color(1, 0.95f, 0.4f)),
            SpellId.Mend => (SoundKind.Heal, new Color(0.45f, 1, 0.55f)),
            SpellId.Pull => (SoundKind.Vortex, new Color(0.6f, 0.35f, 1)),
            _ => (SoundKind.Mirror, new Color(0.6f, 0.85f, 1))
        };
        effects.Flash(hand, tint, 0.9f, 0.2f);
        effects.Burst(hand, tint, 10, 4, 0.4f, 0.08f, SparkShape.Star);
        sounds.Play(sound, happening.Position);
    }

    private string Name(int id)
        => client.Roster.TryGetValue(id, out RosterName roster) ? roster.Name : "Someone";
}
