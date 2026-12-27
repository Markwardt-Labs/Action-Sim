namespace Markwardt.LingeringSky;

/// <summary>Films the dramas: cuts from take to take as the lines go by and keeps whoever a take is about in the picture while they walk.</summary>
internal sealed class DramaCamera
{
    private readonly Viewfinder finder = new();
    private readonly Dictionary<Actor, Vector3> heads = [];
    private readonly float headDrop = 0.17f;
    private readonly float following = 6;
    private readonly float level = 2.4f;
    private readonly float settling = 0.12f;
    private Drama? drama;
    private double begun;
    private ShotKey? last;

    /// <summary>The take that is shown, counted from zero, or a negative number while no drama is.</summary>
    public int Take { get; private set; } = -1;

    /// <summary>Finds where the camera is.</summary>
    /// <param name="world">The world as it is shown.</param>
    /// <param name="delta">The seconds since the last call.</param>
    /// <returns>The place, with how soft everything behind whoever it is about gets, or null when no drama is played.</returns>
    public (ShotKey Key, float Soft)? Follow(WorldView world, float delta)
    {
        if (world.Drama is not { } now)
        {
            drama = null;
            last = null;
            Take = -1;
            return null;
        }

        // While the picture goes dark at the end, the camera stays where it is.
        if (world.DramaLine < 0)
        {
            return last is null ? null : (last, 0);
        }

        int take = now.TakeAt(world.DramaLine, world.DramaSeconds);

        if (take != Take || drama != now)
        {
            (drama, Take, begun) = (now, take, world.Tick);
            heads.Clear();
        }

        float seconds = MathF.Max((float)(world.Tick - begun) * SimTime.Delta, 0);
        last = finder.Frame(now, now.Takes[take], actor => Head(world, now, actor, seconds, delta), seconds);
        return (last, now.Takes[take].Framing is Framing.Close or Framing.Over ? 1 : 0);
    }

    // Nobody's breath moves the camera, only their steps do.
    private Vector3 Head(WorldView world, Drama now, Actor actor, float seconds, float delta)
    {
        Vector3? crown = actor.Who is { } who ? world.Person(who)?.Crown : world.HeroAt(actor.Hero)?.Crown;
        Vector3 head = crown is { } top ? top - new Vector3(0, headDrop, 0) : heads.GetValueOrDefault(actor, now.At + new Vector3(0, 1.4f, 0));

        if (seconds > settling && heads.TryGetValue(actor, out Vector3 before))
        {
            float near = 1 - MathF.Exp(-following * delta);
            head = new Vector3(Mathf.Lerp(before.X, head.X, near), Mathf.Lerp(before.Y, head.Y, 1 - MathF.Exp(-level * delta)), Mathf.Lerp(before.Z, head.Z, near));
        }

        heads[actor] = head;
        return head;
    }
}
