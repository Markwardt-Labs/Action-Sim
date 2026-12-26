namespace Markwardt.ActionSim;

/// <summary>Every word of the story that is not part of a talk: tasks, titles, hints and what is said in passing.</summary>
internal sealed class StoryWords
{
    private readonly Dictionary<ObjectiveId, string> objectives = new()
    {
        [ObjectiveId.FindDot] = "See Dot at the bakery",
        [ObjectiveId.CarryBread] = "Carry the bread round",
        [ObjectiveId.ReturnToDot] = "Go back to Dot",
        [ObjectiveId.FindMaud] = "See Maud down at the slip",
        [ObjectiveId.PoleParcels] = "Pole the parcels round the Planks to the chandler's stage",
        [ObjectiveId.KnockFloats] = "Knock the floats down",
        [ObjectiveId.TalkChandler] = "See the chandler",
        [ObjectiveId.FindPosy] = "Meet Posy at the reeds",
        [ObjectiveId.CutReeds] = "Cut the reeds off the boards",
        [ObjectiveId.KnockPegs] = "Knock the loose pegs in",
        [ObjectiveId.WindBox] = "Wind the box in the waiting room",
        [ObjectiveId.GoToHulk] = "Go out to the hulk",
        [ObjectiveId.LookAtShelf] = "Look at the things on the shelf",
        [ObjectiveId.FindHale] = "See what the shouting is about",
        [ObjectiveId.CatchLantern] = "Catch the lantern",
        [ObjectiveId.FindMaudAgain] = "See Maud about the raft",
        [ObjectiveId.TipPosy] = "Tip Posy into the water",
        [ObjectiveId.ShareFood] = "Share out the food",
        [ObjectiveId.EatSomething] = "Eat something yourself",
        [ObjectiveId.FindPosyCrook] = "Find Posy in the Crook",
        [ObjectiveId.GoToQuay] = "Go down to the quay with Posy",
        [ObjectiveId.EnjoyFair] = "Enjoy the fair",
        [ObjectiveId.BackToFair] = "Go back to the fair",
        [ObjectiveId.TakeTool] = "Take whatever is at hand",
        [ObjectiveId.FightCrook] = "Keep them off",
        [ObjectiveId.GoDownLane] = "Get down Long Lane",
        [ObjectiveId.CrossWalk] = "Cross the Long Walk",
        [ObjectiveId.StopThem] = "Stop them",
        [ObjectiveId.SpeakPosy] = "Speak with Posy",
        [ObjectiveId.ThreeErrands] = "Bring back what the engine needs",
        [ObjectiveId.EndOfPlanks] = "Find the end of the Planks",
        [ObjectiveId.FindTools] = "Bring back the tools",
        [ObjectiveId.FindBoathouse] = "Find the winter boathouse",
        [ObjectiveId.FindGlass] = "Bring back the lamp glass",
        [ObjectiveId.ClimbRise] = "Climb to the mill",
        [ObjectiveId.FindKey] = "Bring back the key",
        [ObjectiveId.ReturnToPosy] = "Take it to Posy",
        [ObjectiveId.HoldWalk] = "Keep it off the engine",
        [ObjectiveId.BoardTrain] = "Get aboard",
        [ObjectiveId.ListenToThings] = "Listen to what the things remember",
        [ObjectiveId.TryIt] = "Try what you saw",
        [ObjectiveId.RestAtHalt] = "Look around, and go on when you are ready"
    };

    private readonly Dictionary<TitleId, (string Head, string Line)> titles = new()
    {
        [TitleId.Chapter] = ("Lullmere", "Chapter one"),
        [TitleId.SecondDay] = ("The second day", "Hale has lost a lantern"),
        [TitleId.ThirdDay] = ("The third day", "The evening of the fair"),
        [TitleId.Breach] = ("The breach", ""),
        [TitleId.Hollow] = ("The morning after", "If it is morning"),
        [TitleId.FoldedPlanks] = ("The Planks", "Folded over and over"),
        [TitleId.DryMere] = ("The mere", "Without its water"),
        [TitleId.LongRise] = ("The Rise", "Longer than there is hill"),
        [TitleId.Magpie] = ("The Magpie", "A young Myth, and it likes whatever shines"),
        [TitleId.Energy] = ("Echo energy", "What the Magpie shed has gone into you"),
        [TitleId.End] = ("End of chapter one", "The train goes on")
    };

    private readonly Dictionary<HintId, (string Head, string Text)> hints = new()
    {
        [HintId.Move] = ("Walking", "Move with {move} and look around with {look}. {jump} jumps."),
        [HintId.Talk] = ("Talking", "Stand close and press {reaction} to talk, take or look closer."),
        [HintId.Punt] = ("Punting", "Step in with {reaction}. {move} poles the way you look. {reaction} beside a landing steps out."),
        [HintId.Strike] = ("Striking", "{attack} strikes. Again and again makes a combo, and the last blow is the strongest."),
        [HintId.Hold] = ("Holding back", "Keep {attack} pressed to hold the blow back. Let go once it is built up."),
        [HintId.Jump] = ("Climbing", "{jump} jumps, and onto anything lower than your head. There is a stack of crates by the bakery."),
        [HintId.Lock] = ("Keeping sight", "{lock} keeps one of them in sight. {lock} again lets go."),
        [HintId.Guard] = ("Blocking", "Stand still and hold {guard} to block. It takes blows until it breaks, and one raised just before a blow lands throws it back."),
        [HintId.Step] = ("Stepping aside", "Move and press {guard} in a fight to step out of the way of a blow."),
        [HintId.Eat] = ("Eating", "Choose Items with {menu} and {attack}, or press {bread} for bread and {jam} for jam. You stand still while you eat."),
        [HintId.Gear] = ("What you carry", "Press {pack} to open your pack and change tools, charms and clothes whenever nothing is after you."),
        [HintId.Raise] = ("Helping up", "Stay beside a fallen friend for a moment to help them up."),
        [HintId.Roll] = ("Roll", "Move and press {guard} in a fight to roll. Nothing touches you while you do."),
        [HintId.Riposte] = ("Riposte", "Hold {guard} to block a blow, then press {attack} at once to answer it."),
        [HintId.SpringUp] = ("Spring up", "When you are knocked over, press {attack} to come up swinging."),
        [HintId.Knife] = ("The reed knife", "Quick cuts, one after another. Keep pressing {attack}."),
        [HintId.Pole] = ("The punt pole", "It reaches far. {attack} three times, or {attack} at a distance, lunges."),
        [HintId.Mallet] = ("The boat mallet", "Slow and heavy. Keep {attack} pressed until it shakes, then let go."),
        [HintId.Sprint] = ("Sprinting", "Hold {sprint} while you walk to sprint, whenever nobody is out to fight you.")
    };

    private readonly Dictionary<BarkId, string> barks = new()
    {
        [BarkId.ThereItGoes] = "There it goes.",
        [BarkId.OverPlank] = "Over the boards! They hold. Mostly.",
        [BarkId.Waiting] = "It's waiting for you!",
        [BarkId.NotDown] = "Not down! Along!",
        [BarkId.NearlyThere] = "Nearly there! Don't look at me, look at it!",
        [BarkId.CaughtIt] = "You caught it! Now, how do you get down?",
        [BarkId.Shove] = "Here it comes!",
        [BarkId.Wet] = "Cold! Cold, cold, cold.",
        [BarkId.YouWet] = "Mind the edge! Too late.",
        [BarkId.OnePoint] = "That's one.",
        [BarkId.TwoPoints] = "Two.",
        [BarkId.ThreePoints] = "And three. That's that.",
        [BarkId.WhatWasThat] = "What was that?",
        [BarkId.Thunder] = "Thunder.",
        [BarkId.NoCloud] = "There's no cloud.",
        [BarkId.GetInside] = "Inside! Everybody get inside!",
        [BarkId.Lanterns] = "No, no, no. Come back here!",
        [BarkId.BehindYou] = "Behind you!",
        [BarkId.Bridge] = "The Long Walk! They're going for the Halt!",
        [BarkId.BoxStopped] = "It stopped. In the middle. It never stops in the middle.",
        [BarkId.HoldOn] = "Hold on! I nearly have it!",
        [BarkId.Pulling] = "It's pulling! Keep it over there!",
        [BarkId.Nearly] = "Nearly! Nearly!",
        [BarkId.LikesLight] = "It likes the light! Keep it off the engine!",
        [BarkId.Dazed] = "It's dazed! Now, all of you!",
        [BarkId.EatNow] = "You look awful. Eat something!",
        [BarkId.FloatDown] = "There. Been up there since spring.",
        [BarkId.GoodSwing] = "Good swing!",
        [BarkId.OnePeg] = "That one's not going anywhere.",
        [BarkId.Ringing] = "Do you hear ringing?",
        [BarkId.Rattling] = "Something rattles in there. Something else rattles back.",
        [BarkId.LiesStill] = "It lies still until you're close. So don't be where it bites.",
        [BarkId.MindSack] = "Mind, it comes back.",
        [BarkId.ThatOne] = "That! That's what it did!"
    };

    private readonly Dictionary<StoryBeat, string> beats = new()
    {
        [StoryBeat.BreadRound] = "The bread round",
        [StoryBeat.Parcels] = "Parcels for the chandler",
        [StoryBeat.Reeds] = "Reeds and pegs",
        [StoryBeat.FirstDusk] = "The first dusk",
        [StoryBeat.Shelf] = "The shelf in the hulk",
        [StoryBeat.Lantern] = "A lantern over the roofs",
        [StoryBeat.Tipping] = "Tipping",
        [StoryBeat.Sharing] = "Food for the fair",
        [StoryBeat.Fair] = "The evening of the fair",
        [StoryBeat.Breach] = "The breach",
        [StoryBeat.Crossing] = "The Long Walk",
        [StoryBeat.Defeat] = "The platform",
        [StoryBeat.Halt] = "The morning after",
        [StoryBeat.FoldedPlanks] = "The folded Planks",
        [StoryBeat.DryMere] = "The bed of the mere",
        [StoryBeat.LongRise] = "The long Rise",
        [StoryBeat.Magpie] = "The Magpie",
        [StoryBeat.Departure] = "Departure",
        [StoryBeat.Memories] = "In the cars",
        [StoryBeat.End] = "The end of chapter one"
    };

    /// <summary>Gets what a stretch of the story is called in the list of journeys.</summary>
    /// <param name="beat">Which.</param>
    /// <returns>Its name, or nothing.</returns>
    public string Beat(StoryBeat beat)
        => beats.GetValueOrDefault(beat, "");

    /// <summary>Gets what a party is asked to do, as one line.</summary>
    /// <param name="id">What.</param>
    /// <returns>The line, or nothing.</returns>
    public string Objective(ObjectiveId id)
        => objectives.GetValueOrDefault(id, "");

    /// <summary>Gets the words shown over the picture.</summary>
    /// <param name="id">Which.</param>
    /// <returns>The large words and the smaller ones below.</returns>
    public (string Head, string Line) Title(TitleId id)
        => titles.GetValueOrDefault(id, ("", ""));

    /// <summary>Gets what a hero is taught. A word in braces stands for a button.</summary>
    /// <param name="id">What.</param>
    /// <returns>Its name and the text.</returns>
    public (string Head, string Text) Hint(HintId id)
        => hints.GetValueOrDefault(id, ("", ""));

    /// <summary>Gets what is said in passing.</summary>
    /// <param name="id">What.</param>
    /// <returns>The words, or nothing.</returns>
    public string Bark(BarkId id)
        => barks.GetValueOrDefault(id, "");
}
