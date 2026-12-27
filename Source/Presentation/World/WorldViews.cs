namespace Markwardt.ActionSim;

/// <summary>Makes the bodies of everything a match shows.</summary>
internal interface IWorldViews
{
    /// <summary>Has every monster and weapon built beside the game, so that none of them holds it up when it is seen for the first time.</summary>
    void Prepare();

    /// <summary>Makes the body of a player.</summary>
    /// <param name="isPrompt">Whether it is dressed on the spot, however long that takes, rather than as soon as its look was built beside the game.</param>
    /// <returns>The body.</returns>
    PlayerView Player(bool isPrompt = false);

    /// <summary>Makes the body of a monster.</summary>
    /// <param name="kind">The kind of monster.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    /// <returns>The body.</returns>
    EnemyView Enemy(EnemyKind kind, EffectLayer? effects = null);

    /// <summary>Makes something that flies.</summary>
    /// <param name="kind">What flies.</param>
    /// <param name="effects">Where its sparks go.</param>
    /// <returns>The projectile.</returns>
    ProjectileView Projectile(ProjectileKind kind, EffectLayer effects);

    /// <summary>Makes an effect that stays in a place.</summary>
    /// <param name="kind">What it is.</param>
    /// <param name="effects">Where its sparks go.</param>
    /// <returns>The zone.</returns>
    ZoneView Zone(ZoneKind kind, EffectLayer effects);

    /// <summary>Makes an orb.</summary>
    /// <param name="kind">What it gives.</param>
    /// <param name="effects">Where its sparks go.</param>
    /// <returns>The orb.</returns>
    OrbView Orb(OrbKind kind, EffectLayer effects);

    /// <summary>Makes one of the people of the story.</summary>
    /// <param name="state">What is known of them.</param>
    /// <param name="isPrompt">Whether they are dressed on the spot, however long that takes, rather than as soon as their look was built beside the game.</param>
    /// <returns>The body.</returns>
    FolkView Folk(FolkState state, bool isPrompt = false);

    /// <summary>Makes a thing that can be carried in both arms, with the place the arms are under it at its origin.</summary>
    /// <param name="kind">What it is.</param>
    /// <returns>The thing.</returns>
    Node3D Carried(PropKind kind);

    /// <summary>Makes a thing of the story that is used, struck or watched.</summary>
    /// <param name="kind">What it is.</param>
    /// <returns>The thing.</returns>
    PropView Prop(PropKind kind);

    /// <summary>Makes a place of the story, which is built beside the game.</summary>
    /// <param name="plan">The place.</param>
    /// <returns>What is seen of it.</returns>
    SceneView Scene(ScenePlan plan);

    /// <summary>Makes an arena.</summary>
    /// <param name="definition">Which one.</param>
    /// <returns>What is seen of it.</returns>
    ArenaView Arena(ArenaDefinition definition);

    /// <summary>Makes the sky over the arenas.</summary>
    /// <returns>The sky, with its light.</returns>
    Atmosphere Dusk();

    /// <summary>Makes the sky over the places of the story.</summary>
    /// <returns>The sky, with its light.</returns>
    StorySky Sky();
}

/// <inheritdoc cref="IWorldViews" />
internal sealed class WorldViews(IGameContent content, IModelKit kit, IClipLibrary clips, IMoveArtBook moves, IFoeArtBook foes, IHeroLook look, IWardrobe wardrobe, IFolkBook folk, IPropMaker props, ISetPieceMaker pieces, IGraphics graphics) : IWorldViews
{
    private readonly Toymaker toys = new();
    private readonly LancerLook lancer = new();
    private readonly RegentLook regent = new();
    private readonly IPieceMaker[] makers = [new StreetMaker(kit), pieces];
    private readonly Dictionary<EnemyKind, Townsfolk> fighters = new() { [EnemyKind.Cas] = Townsfolk.Cas, [EnemyKind.Vell] = Townsfolk.Vell, [EnemyKind.Outsider] = Townsfolk.Outsider, [EnemyKind.Tipper] = Townsfolk.Posy };

    /// <inheritdoc />
    public void Prepare()
    {
        // The plan of the town takes a second to draw, and whoever begins the story would wait for it.
        new Order<Ground>(() => content.Places.Ground(SceneId.Town)).Start();
        props.Prepare();
        pieces.Prepare();
        kit.Places.Prepare();

        foreach (EnemyDefinition definition in content.Enemies.All)
        {
            switch (definition.Kind)
            {
                case EnemyKind.Lancer:
                    lancer.Prepare(clips.Rig, kit);
                    break;

                case EnemyKind.Regent:
                    regent.Prepare(clips.Rig, kit);
                    break;

                case EnemyKind.Cas or EnemyKind.Vell or EnemyKind.Outsider or EnemyKind.Tipper:
                    Fighter(definition.Kind).Prepare(clips.Rig, kit);
                    break;

                default:
                    toys.Make(definition.Kind, kit).Prepare();
                    break;
            }
        }

        ScrapMaker scraps = new();
        scraps.Ring(kit).Prepare();

        for (int scrap = 0; scrap < scraps.ScrapCount; scrap++)
        {
            scraps.Scrap(kit, scrap).Prepare();
        }
    }

    /// <inheritdoc />
    public PlayerView Player(bool isPrompt = false)
        => new(kit, clips, moves, content, look, wardrobe) { IsPrompt = isPrompt };

    /// <inheritdoc />
    public EnemyView Enemy(EnemyKind kind, EffectLayer? effects = null)
    {
        EnemyDefinition definition = content.Enemies[kind];
        EnemyView view = definition.Kind switch
        {
            EnemyKind.Mote => new MoteView(definition, toys.Make(kind, kit)),
            EnemyKind.Wisp => new WispView(definition, toys.Make(kind, kit)),
            EnemyKind.Bulwark => new BulwarkView(definition, toys.Make(kind, kit)),
            EnemyKind.Lancer when foes.Find(EnemyKind.Lancer) is { } art => new PuppetEnemyView(definition, kit, clips, art, lancer),
            EnemyKind.Regent when foes.Find(EnemyKind.Regent) is { } art => new PuppetEnemyView(definition, kit, clips, art, regent),
            EnemyKind.Cas or EnemyKind.Vell or EnemyKind.Outsider or EnemyKind.Tipper when foes.Find(kind) is { } art => new PuppetEnemyView(definition, kit, clips, art, Fighter(kind)),
            EnemyKind.Darter => new DarterView(definition, toys.Make(kind, kit), new DarterBody(), kit, effects),
            EnemyKind.Brood => new BroodView(definition, toys.Make(kind, kit), new BroodBody(), kit, effects),
            EnemyKind.Longjaw => new LongjawView(definition, toys.Make(kind, kit), new LongjawBody(), kit, effects),
            EnemyKind.Toller => new TollerView(definition, toys.Make(kind, kit), new TollerBody(), kit, effects),
            EnemyKind.Magpie => new MagpieView(definition, toys.Make(kind, kit), new MagpieBody(), kit, effects),
            EnemyKind.Sack => new SackView(definition, toys.Make(kind, kit), new SackBody(), effects),
            _ => new DummyView(definition, toys.Make(kind, kit))
        };
        view.Cues = foes.Cues(definition.Kind);
        return view;
    }

    /// <inheritdoc />
    public ProjectileView Projectile(ProjectileKind kind, EffectLayer effects)
        => new(content.Projectiles[kind].Kind, kit, effects);

    /// <inheritdoc />
    public ZoneView Zone(ZoneKind kind, EffectLayer effects)
        => new(content.Zones[kind], kit, effects);

    /// <inheritdoc />
    public OrbView Orb(OrbKind kind, EffectLayer effects)
        => new(kind, kit, effects);

    /// <inheritdoc />
    public FolkView Folk(FolkState state, bool isPrompt = false)
        => new(kit, clips, look, folk[state.Who]) { IsPrompt = isPrompt };

    /// <inheritdoc />
    public Node3D Carried(PropKind kind)
        => props.MakeCarried(kind);

    /// <inheritdoc />
    public PropView Prop(PropKind kind)
        => props.Make(kind);

    /// <inheritdoc />
    public SceneView Scene(ScenePlan plan)
        => new(plan, kit, makers, graphics);

    /// <inheritdoc />
    public ArenaView Arena(ArenaDefinition definition)
        => new(kit, definition);

    /// <inheritdoc />
    public Atmosphere Dusk()
        => new(kit, graphics);

    /// <inheritdoc />
    public StorySky Sky()
        => new(kit, graphics);

    private PersonLook Fighter(EnemyKind kind)
        => new(look, folk[fighters[kind]], kind);
}
