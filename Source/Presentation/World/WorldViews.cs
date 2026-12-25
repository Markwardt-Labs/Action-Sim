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
    /// <returns>The body.</returns>
    EnemyView Enemy(EnemyKind kind);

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
}

/// <inheritdoc cref="IWorldViews" />
internal sealed class WorldViews(IGameContent content, IModelKit kit, IClipLibrary clips, IMoveArtBook moves, IFoeArtBook foes, IHeroLook look, IWardrobe wardrobe) : IWorldViews
{
    private readonly Toymaker toys = new();
    private readonly LancerLook lancer = new();
    private readonly RegentLook regent = new();

    /// <inheritdoc />
    public void Prepare()
    {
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

                default:
                    toys.Make(definition.Kind, kit).Prepare();
                    break;
            }
        }
    }

    /// <inheritdoc />
    public PlayerView Player(bool isPrompt = false)
        => new(kit, clips, moves, content, look, wardrobe) { IsPrompt = isPrompt };

    /// <inheritdoc />
    public EnemyView Enemy(EnemyKind kind)
    {
        EnemyDefinition definition = content.Enemies[kind];
        return definition.Kind switch
        {
            EnemyKind.Mote => new MoteView(definition, toys.Make(kind, kit)),
            EnemyKind.Wisp => new WispView(definition, toys.Make(kind, kit)),
            EnemyKind.Bulwark => new BulwarkView(definition, toys.Make(kind, kit)),
            EnemyKind.Lancer when foes.Find(EnemyKind.Lancer) is { } art => new PuppetEnemyView(definition, kit, clips, art, lancer),
            EnemyKind.Regent when foes.Find(EnemyKind.Regent) is { } art => new PuppetEnemyView(definition, kit, clips, art, regent),
            _ => new DummyView(definition, toys.Make(kind, kit))
        };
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
}
