namespace Markwardt.ActionSim;

/// <summary>Makes the bodies of everything a match shows.</summary>
internal interface IWorldViews
{
    /// <summary>Makes the body of a player.</summary>
    /// <returns>The body.</returns>
    PlayerView Player();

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
internal sealed class WorldViews(IGameContent content, IModelKit kit, IClipLibrary clips, IMoveArtBook moves, IFoeArtBook foes, IHeroLook look, IHeroStyles styles) : IWorldViews
{
    private readonly LancerLook lancer = new();
    private readonly RegentLook regent = new();

    /// <inheritdoc />
    public PlayerView Player()
        => new(kit, clips, moves, content, look, styles);

    /// <inheritdoc />
    public EnemyView Enemy(EnemyKind kind)
    {
        EnemyDefinition definition = content.Enemies[kind];
        return definition.Kind switch
        {
            EnemyKind.Mote => new MoteView(definition, kit),
            EnemyKind.Wisp => new WispView(definition, kit),
            EnemyKind.Bulwark => new BulwarkView(definition, kit),
            EnemyKind.Lancer when foes.Find(EnemyKind.Lancer) is { } art => new PuppetEnemyView(definition, kit, clips, art, lancer),
            EnemyKind.Regent when foes.Find(EnemyKind.Regent) is { } art => new PuppetEnemyView(definition, kit, clips, art, regent),
            _ => new DummyView(definition, kit)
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
