namespace Markwardt.ActionSim;

/// <summary>What one of the townsfolk is busy with while they are not walking. The numbers are sent, so new ones go at the end.</summary>
internal enum FolkGesture
{
    /// <summary>Standing about.</summary>
    Stand,

    /// <summary>Talking to somebody.</summary>
    Talk,

    /// <summary>Standing with folded arms.</summary>
    Fold,

    /// <summary>Sweeping with a broom.</summary>
    Sweep,

    /// <summary>Oiling something at the height of the chest with a long-spouted can.</summary>
    Oil,

    /// <summary>Tarring a hull with a brush.</summary>
    Tar,

    /// <summary>Carrying a basket or a tray in front of the body.</summary>
    Carry,

    /// <summary>Sitting on a bench.</summary>
    Sit,

    /// <summary>Sitting and talking.</summary>
    SitTalk,

    /// <summary>Kneeling to mend something.</summary>
    Mend,

    /// <summary>Working at a table or a counter.</summary>
    Work,

    /// <summary>Tending a bed of plants.</summary>
    Garden,

    /// <summary>Holding a lantern up.</summary>
    Lantern,

    /// <summary>Leaning on a rail and looking out.</summary>
    Lean,

    /// <summary>Waving or calling somebody over.</summary>
    Wave,

    /// <summary>Pointing ahead.</summary>
    Point,

    /// <summary>Looking up at the sky.</summary>
    LookUp,

    /// <summary>Playing the fiddle.</summary>
    Fiddle,

    /// <summary>Holding a punt pole upright.</summary>
    Pole,

    /// <summary>Holding a small thing in both hands and looking at it.</summary>
    Hold,

    /// <summary>Lying on the ground.</summary>
    Lie,

    /// <summary>Climbing a rope.</summary>
    Climb,

    /// <summary>Blowing a whistle.</summary>
    Whistle
}

/// <summary>What a gesture means for whoever makes it.</summary>
internal static class FolkGestureExtensions
{
    extension(FolkGesture gesture)
    {
        /// <summary>Whether they sit, which puts them where their seat is rather than on whatever is highest there.</summary>
        public bool IsSeated => gesture is FolkGesture.Sit or FolkGesture.SitTalk;

        /// <summary>Whether they stay as they are while they speak, because they sit, lie or have their hands full.</summary>
        public bool IsSettled => gesture is FolkGesture.Sit or FolkGesture.SitTalk or FolkGesture.Lie or FolkGesture.Climb or FolkGesture.Tar or FolkGesture.Mend;
    }
}
