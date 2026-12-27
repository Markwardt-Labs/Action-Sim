namespace Markwardt.LingeringSky;

/// <summary>Writes down how the talks of one act are played, in few words for each.</summary>
/// <param name="places">The places they are played in.</param>
internal abstract class DramaScript(PlaceBook places)
{
    /// <summary>Everything that is played in the act.</summary>
    public abstract IEnumerable<Drama> All { get; }

    /// <summary>Knows where everything is in the town.</summary>
    protected TownGuide Town => field ??= new TownGuide(places.Plan(SceneId.Town)!, places.Ground(SceneId.Town));

    /// <summary>The first hero.</summary>
    protected Actor Hero => Actor.First;

    /// <summary>Finds a named place.</summary>
    /// <param name="scene">Where.</param>
    /// <param name="name">Its name.</param>
    /// <returns>The place.</returns>
    protected Vector3 Spot(SceneId scene, string name)
        => places.Plan(scene)!.Spots[name];

    /// <summary>Has somebody walk somewhere.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="speed">How fast.</param>
    /// <param name="way">The way.</param>
    /// <returns>What happens.</returns>
    protected Blocking Walk(int line, float after, Actor who, float speed, params Footmark[] way)
        => new(line, after, who) { Way = way, Speed = speed };

    /// <summary>Has somebody make a gesture until the line is over.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="gesture">What.</param>
    /// <returns>What happens.</returns>
    protected Blocking Do(int line, float after, Actor who, FolkGesture gesture)
        => new(line, after, who) { Gesture = gesture };

    /// <summary>Has somebody do something for the rest of the drama.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="gesture">What.</param>
    /// <returns>What happens.</returns>
    protected Blocking Keep(int line, float after, Actor who, FolkGesture gesture)
        => new(line, after, who) { Gesture = gesture, Lasts = true };

    /// <summary>Has somebody turn to somebody else and look at them.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="toward">To whom.</param>
    /// <returns>What happens.</returns>
    protected Blocking Face(int line, float after, Actor who, Actor toward)
        => new(line, after, who) { Toward = toward, Look = toward };

    /// <summary>Has somebody turn.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="turn">Which way, in degrees to the right of the way ahead.</param>
    /// <returns>What happens.</returns>
    protected Blocking Turn(int line, float after, Actor who, float turn)
        => new(line, after, who) { Turn = turn };

    /// <summary>Has somebody look at somebody else than whoever speaks.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="at">At whom.</param>
    /// <returns>What happens.</returns>
    protected Blocking Look(int line, float after, Actor who, Actor at)
        => new(line, after, who) { Look = at };

    /// <summary>Has all heroes make the same gesture, one a little after the other.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="gesture">What.</param>
    /// <returns>What happens.</returns>
    protected IEnumerable<Blocking> Together(int line, float after, FolkGesture gesture)
        => new[] { Actor.First, Actor.Second, Actor.Third }.Select((hero, index) => Do(line, after + (index * 0.25f), hero, gesture));

    /// <summary>Shows one from close by.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="who">Who.</param>
    /// <param name="around">From where, in degrees to the right of the way ahead.</param>
    /// <param name="distance">How far away.</param>
    /// <param name="aside">How far right of the middle they are shown.</param>
    /// <returns>The take.</returns>
    protected Take Close(int line, float after, Actor who, float around, float distance = 1.9f, float aside = 0)
        => new(line, after, Framing.Close) { Subject = who, Around = around, Distance = distance, Aside = aside };

    /// <summary>Shows one over the shoulder of another.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="other">Whose shoulder.</param>
    /// <param name="who">Who is shown.</param>
    /// <param name="side">Which shoulder: the right one when it is not less than zero.</param>
    /// <param name="distance">How far behind it.</param>
    /// <returns>The take.</returns>
    protected Take Over(int line, float after, Actor other, Actor who, float side = 1, float distance = 1.3f)
        => new(line, after, Framing.Over) { Subject = who, Other = other, Around = side, Distance = distance, Push = 0.2f };

    /// <summary>Shows two together.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="one">One.</param>
    /// <param name="other">The other.</param>
    /// <param name="around">From where, in degrees to the right of the way ahead.</param>
    /// <param name="distance">How far away.</param>
    /// <returns>The take.</returns>
    protected Take Pair(int line, float after, Actor one, Actor other, float around, float distance = 3.2f)
        => new(line, after, Framing.Pair) { Subject = one, Other = other, Around = around, Distance = distance, Rise = 0.1f };

    /// <summary>Shows the stage from a place of its own, in one long movement.</summary>
    /// <param name="line">The line.</param>
    /// <param name="after">The seconds after it has begun.</param>
    /// <param name="span">How long the movement takes.</param>
    /// <param name="from">Where it begins and what it looks at, right, up and ahead of the middle.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="angle">How wide it sees.</param>
    /// <returns>The take.</returns>
    protected Take Wide(int line, float after, float span, (Vector3 Eye, Vector3 Look) from, (Vector3 Eye, Vector3 Look) to, float angle = 44)
        => new(line, after, Framing.Wide) { Span = span, From = from, To = to, Angle = angle };

    /// <summary>Says a place on the stage in few letters.</summary>
    /// <param name="right">How far right of the middle.</param>
    /// <param name="up">How far above its floor.</param>
    /// <param name="ahead">How far ahead.</param>
    /// <returns>The place.</returns>
    protected Vector3 V(float right, float up, float ahead)
        => new(right, up, ahead);
}
