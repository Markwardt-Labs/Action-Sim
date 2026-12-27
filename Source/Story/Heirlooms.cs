namespace Markwardt.LingeringSky;

/// <summary>Puts what always stands in the same place in the town: the music box in the waiting room and what lies on the shelf in the hulk. Every scene there has them, or they would come and go behind the players' backs.</summary>
/// <param name="stage">What scenes are set with.</param>
/// <param name="town">Knows the places.</param>
internal sealed class Heirlooms(Stage stage, TownGuide town)
{
    /// <summary>Puts the music box on its shelf, open for as long as it plays.</summary>
    /// <param name="verb">What using it is called.</param>
    /// <param name="use">What happens when a player uses it.</param>
    /// <returns>The box.</returns>
    public Prop Box(Verb verb = Verb.None, Action<Player>? use = null)
    {
        Prop box = stage.Put(PropKind.MusicBox, town.Box, town.WaitingRoom.Yaw + MathF.PI, verb, use);
        box.State.Stage = stage.State.Signs.HasFlag(Signs.BoxPlays) ? 1 : 0;
        return box;
    }

    /// <summary>Puts the top, the blade of the oar and the doll on the shelf in the hulk, from left to right.</summary>
    /// <returns>The things.</returns>
    public IReadOnlyList<Prop> Shelf()
    {
        float yaw = town.Hulk.Yaw;
        return [.. new[] { (PropKind.Top, -0.95f), (PropKind.OarBlade, 0f), (PropKind.Doll, 0.95f) }.Select(thing => stage.Put(thing.Item1, town.Keepsakes + (Heading.Right(yaw) * thing.Item2), yaw))];
    }

    /// <summary>Puts all of it where it belongs.</summary>
    public void Lay()
    {
        Box();
        Shelf();
    }

    /// <summary>Takes the music box off its shelf, because somebody holds it now.</summary>
    public void Lift()
    {
        foreach (Prop box in stage.Props.Where(prop => prop.State.Kind == PropKind.MusicBox).ToArray())
        {
            stage.Take(box);
        }
    }
}
