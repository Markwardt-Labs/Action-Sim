namespace Markwardt.LingeringSky;

/// <summary>What a pilot of the story sees of it, on the host or on a player's own machine.</summary>
/// <param name="Self">The pilot's own hero.</param>
/// <param name="Story">The story.</param>
/// <param name="Folk">The people in it.</param>
/// <param name="Props">The things in it.</param>
/// <param name="Foes">The monsters.</param>
/// <param name="Friends">The other heroes.</param>
/// <param name="Tick">The tick.</param>
internal sealed record StorySight(PlayerState Self, StoryState Story, IReadOnlyDictionary<int, FolkState> Folk, IReadOnlyDictionary<int, PropState> Props, IReadOnlyDictionary<int, EnemyState> Foes, IReadOnlyList<PlayerState> Friends, int Tick);
