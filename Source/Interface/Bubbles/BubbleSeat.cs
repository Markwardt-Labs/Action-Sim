namespace Markwardt.LingeringSky;

/// <summary>Finds the place of a bubble beside whoever it belongs to: whole in the picture, off every face, and calm while the picture moves.</summary>
internal sealed class BubbleSeat
{
    private readonly float gap = 26;
    private readonly float loyalty = 90;
    private readonly float calm = 9;
    private readonly float jump = 150;
    private Vector2? place;
    private Vector2 head;
    private int side = -1;

    /// <summary>Forgets where the bubble was, for one that belongs to something else.</summary>
    public void Clear()
    {
        place = null;
        side = -1;
    }

    /// <summary>Finds the place for this picture.</summary>
    /// <param name="size">How large the bubble is.</param>
    /// <param name="anchor">Whom it belongs to.</param>
    /// <param name="taken">What it is to keep off, faces above all.</param>
    /// <param name="room">Where in the picture it may be.</param>
    /// <param name="delta">The seconds since the last picture.</param>
    /// <returns>The place of the bubble.</returns>
    public Rect2 Find(Vector2 size, BubbleAnchor anchor, IReadOnlyList<Rect2> taken, Rect2 room, float delta)
    {
        // Where the picture cuts, the bubble is simply somewhere else.
        if (place is not null && anchor.Head.DistanceTo(head) > jump)
        {
            Clear();
        }

        head = anchor.Head;
        float off = anchor.Radius + gap;
        Vector2[] seats =
        [
            new(size.X * -0.1f, -off - size.Y),
            new(size.X * -0.9f, -off - size.Y),
            new(size.X * -0.5f, -off - size.Y),
            new(off * 1.25f, size.Y * -0.72f),
            new((off * -1.25f) - size.X, size.Y * -0.72f),
            new(size.X * -0.5f, off * 1.6f),
            new(off * 1.25f, -off - size.Y),
            new((off * -1.25f) - size.X, -off - size.Y)
        ];
        float best = float.MaxValue;
        int chosen = 0;
        Vector2 wanted = Vector2.Zero;

        for (int index = 0; index < seats.Length; index++)
        {
            Vector2 free = head + seats[index];
            Vector2 kept = free.Clamp(room.Position, room.End - size);
            Rect2 box = new(kept, size);
            float score = (free.DistanceTo(kept) * 0.5f) + (index * 14) - (index == side ? loyalty : 0) + (Shared(box, anchor.Face) * 1400);

            foreach (Rect2 other in taken)
            {
                score += Shared(box, other) * 1000;
            }

            if (score < best)
            {
                (best, chosen, wanted) = (score, index, kept);
            }
        }

        side = chosen;
        place = place is { } last ? last.Lerp(wanted, 1 - MathF.Exp(-calm * delta)) : wanted;
        return new Rect2(place.Value.Clamp(room.Position, room.End - size), size);
    }

    // How much of a face lies under a box, counting a little more for touching it at all.
    private float Shared(Rect2 box, Rect2 face)
    {
        Rect2 both = box.Intersection(face);
        return both.Area <= 0 ? 0 : 0.2f + (both.Area / MathF.Max(face.Area, 1));
    }
}
