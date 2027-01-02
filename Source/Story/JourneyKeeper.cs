namespace Markwardt.LingeringSky;

/// <summary>Writes down how far the player has come while the story is played.</summary>
/// <param name="store">Where it is written.</param>
/// <param name="slot">Which of the player's journeys it is.</param>
/// <param name="isOwn">Whether it is the player's own journey that is played, rather than that of a friend.</param>
internal sealed class JourneyKeeper(IJourneyStore store, int slot, bool isOwn)
{
    private StoryBeat? told;

    /// <summary>The journey as it was last written.</summary>
    public JourneyRecord Kept { get; private set; } = store.Read(slot);

    /// <summary>Takes note of what the player has made their hero look like, with which the journey is under way.</summary>
    /// <param name="look">The look.</param>
    public void Dress(Appearance look)
    {
        if (Kept.Look != look)
        {
            Kept = Kept with { Look = look };
            store.Write(slot, Kept);
        }
    }

    /// <summary>Takes note of where the story is and of what the hero has. To be called each frame, since it only writes when either has changed.</summary>
    /// <param name="story">How far the story is.</param>
    /// <param name="self">The player's own hero.</param>
    /// <returns>Whether the journey has come to a new part.</returns>
    public bool Follow(StoryState story, PlayerState self)
    {
        // A story that was skipped about in is a test, and the journey stays as it was before.
        if (self.IsTrial)
        {
            return false;
        }

        StoryBeat? before = told;
        told = story.Beat;
        HeroRecord hero = HeroRecord.Of(self);

        // Before the breach nobody holds a tool but for a chore, and a guest who has one of their own finds it again at home.
        if (!story.Signs.HasFlag(Signs.Gauges) && hero.Kit.Holds(Kept.Hero.Weapon))
        {
            hero = hero with { Weapon = Kept.Hero.Weapon };
        }

        // A kit that is empty all at once is a hero who is not there yet rather than one who lost everything.
        JourneyRecord next = Kept with { Hero = hero.Kit == Kit.None && Kept.Hero.Kit != Kit.None ? Kept.Hero : hero };

        if (isOwn || IsShared(before) || IsShared(story.Beat))
        {
            next = next with { Beat = story.Beat, Errands = Kept.Errands | Done(story.Signs), TrainColor = story.TrainColor, TrainName = story.TrainName };
        }

        bool isFurther = next.Beat != Kept.Beat;

        if (next != Kept)
        {
            Kept = next;
            store.Write(slot, next);
        }

        return isFurther;
    }

    // A guest who is just as far as the friend goes on together with them. Whoever is not, or is further already, keeps to their own.
    private bool IsShared(StoryBeat? beat)
        => beat is { } there && (Kept.Beat == there || (IsErrand(Kept.Beat) && IsErrand(there)));

    private bool IsErrand(StoryBeat beat)
        => beat is >= StoryBeat.Halt and <= StoryBeat.LongRise;

    private Errands Done(Signs signs)
        => (signs.HasFlag(Signs.ToolsBack) ? Errands.Planks : Errands.None) | (signs.HasFlag(Signs.GlassBack) ? Errands.Mere : Errands.None) | (signs.HasFlag(Signs.KeyBack) ? Errands.Rise : Errands.None);
}
