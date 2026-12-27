namespace Markwardt.LingeringSky;

/// <summary>Finished sound that nothing of the engine has touched yet, so that it can be made on any thread.</summary>
internal sealed record Recording
{
    /// <summary>The samples, sixteen bits each, left and right in turn if there are two sides.</summary>
    public required byte[] Data { get; init; }

    /// <summary>How many samples a second has on each side.</summary>
    public required int Rate { get; init; }

    /// <summary>Whether it has a left and a right side.</summary>
    public bool IsStereo { get; init; }

    /// <summary>Whether it goes round and round.</summary>
    public bool IsLoop { get; init; }

    /// <summary>Hands it to the engine, which only the main thread may do.</summary>
    /// <returns>What a player can play.</returns>
    public AudioStreamWav Press()
        => new()
        {
            Data = Data,
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = Rate,
            Stereo = IsStereo,
            LoopMode = IsLoop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled,
            LoopBegin = 0,
            LoopEnd = IsLoop ? Data.Length / (IsStereo ? 4 : 2) : 0
        };
}
