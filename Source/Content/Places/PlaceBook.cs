namespace Markwardt.ActionSim;

/// <summary>Every place with what stands in it and the ground that makes. Each is made when it is first asked for, and only once.</summary>
internal sealed class PlaceBook
{
    /// <summary>Names the places.</summary>
    public PlaceBook()
    {
        town = new Lazy<ScenePlan>(() => new LullmerePlan().Draw());
        plans = new Dictionary<SceneId, Lazy<ScenePlan>>
        {
            [SceneId.Town] = town,
            [SceneId.FoldedPlanks] = new(() => new FoldedPlanksPlan().Draw()),
            [SceneId.DryMere] = new(() => new DryMerePlan().Draw()),
            [SceneId.LongRise] = new(() => new LongRisePlan().Draw()),
            [SceneId.Train] = new(() => new TrainPlan().Draw())
        };
        grounds = plans.ToDictionary(pair => pair.Key, pair => new Lazy<Ground>(() => pair.Value.Value.Lay()));
    }

    private readonly Lazy<ScenePlan> town;
    private readonly Lazy<TrainRun> departure = new(() => new LullmerePlan().Departure);
    private readonly Ground plaza = new(Tuning.ArenaRadius);
    private readonly Dictionary<SceneId, Lazy<ScenePlan>> plans;
    private readonly Dictionary<SceneId, Lazy<Ground>> grounds;

    /// <summary>The way the train takes when it leaves the town.</summary>
    public TrainRun Departure => departure.Value;

    /// <summary>The places of the story.</summary>
    public IEnumerable<SceneId> All => plans.Keys;

    /// <summary>Gets what stands in a place.</summary>
    /// <param name="scene">Which place.</param>
    /// <returns>Its plan, or null for the plaza, which has none, and for a number that no place has.</returns>
    public ScenePlan? Plan(SceneId scene)
        => plans.TryGetValue(scene, out Lazy<ScenePlan>? plan) ? plan.Value : null;

    /// <summary>Gets the ground of a place.</summary>
    /// <param name="scene">Which place, which may be a number off the network.</param>
    /// <returns>Its ground.</returns>
    public Ground Ground(SceneId scene)
        => grounds.TryGetValue(scene, out Lazy<Ground>? ground) ? ground.Value : plaza;
}
