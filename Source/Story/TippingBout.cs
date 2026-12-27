namespace Markwardt.LingeringSky;

/// <summary>A bout of tipping on a raft: whoever goes into the water has lost a point.</summary>
/// <param name="stage">What scenes are set with.</param>
/// <param name="raft">The middle of the raft.</param>
/// <param name="yaw">Which way it lies.</param>
/// <param name="half">Half its extent.</param>
internal sealed class TippingBout(Stage stage, Vector3 raft, float yaw, Vector2 half)
{
    private readonly int returnTicks = 75;
    private readonly float margin = 0.7f;
    private Enemy? rival;
    private int rivalReturns;

    /// <summary>The points the party has made.</summary>
    public int Points { get; private set; }

    /// <summary>Puts the party on one end of the raft and Posy on the other.</summary>
    public void Begin()
    {
        for (int index = 0; index < stage.Party.Count; index++)
        {
            Return(stage.Party[index], index);
        }

        rival = stage.Spawn(EnemyKind.Tipper, At(0, -half.Y + 1));
    }

    /// <summary>Advances by one tick.</summary>
    public void Step()
    {
        World world = stage.World;

        if (rival is null)
        {
            if (stage.Tick >= rivalReturns)
            {
                rival = stage.Spawn(EnemyKind.Tipper, At(0, -half.Y + 1));
            }
        }
        else if (IsIn(rival.State.Position))
        {
            Points++;
            world.Emit(GameEventKind.Splashed, target: rival.Id, position: Heading.Flat(rival.State.Position));
            world.Emit(GameEventKind.Scored, value: Points, position: raft);
            stage.Bark(Townsfolk.Posy, BarkId.Wet);
            stage.Bark(Townsfolk.Maud, Points switch { 1 => BarkId.OnePoint, 2 => BarkId.TwoPoints, _ => BarkId.ThreePoints }, true);
            world.Remove(rival);
            rival = null;
            rivalReturns = stage.Tick + returnTicks;
        }
        else if (rival.State.Action == EnemyAction.Windup && stage.Tick - rival.State.ActionStart == 2)
        {
            stage.Bark(Townsfolk.Posy, BarkId.Shove);
        }

        // A hero who climbs out comes back onto the raft, dripping.
        for (int index = 0; index < stage.Party.Count; index++)
        {
            Player player = stage.Party[index];
            player.Dry = At((index - 1) * 0.9f, half.Y - 0.9f);

            if (player.WetSince == 0 && player.State.Grounded && !IsOn(player.State.Position))
            {
                Return(player, index);
            }
        }
    }

    /// <summary>Takes Posy off the raft.</summary>
    public void End()
    {
        if (rival is not null)
        {
            stage.World.Remove(rival);
            rival = null;
        }
    }

    /// <summary>Tells whether a place is on the raft.</summary>
    /// <param name="place">The place.</param>
    /// <returns>Whether it is.</returns>
    public bool IsOn(Vector3 place)
    {
        Vector3 from = place - raft;
        return MathF.Abs(from.Dot(Heading.Right(yaw))) < half.X + margin && MathF.Abs(from.Dot(Heading.Forward(yaw))) < half.Y + margin && MathF.Abs(from.Y) < 2.5f;
    }

    private bool IsIn(Vector3 place)
        => place.Y < raft.Y - 0.5f;

    private Vector3 At(float x, float z)
        => raft + (Heading.Right(yaw) * x) + (Heading.Forward(yaw) * z);

    private void Return(Player player, int index)
        => stage.Rescue.Put(player, At((index - ((stage.Party.Count - 1) * 0.5f)) * 1.1f, half.Y - 0.9f), yaw + MathF.PI);
}
