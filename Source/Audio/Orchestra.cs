namespace Markwardt.LingeringSky;

/// <summary>Plays what is written in a <see cref="Score" />.</summary>
internal sealed class Orchestra
{
    /// <summary>Seats the players.</summary>
    public Orchestra()
        => seats = new Dictionary<Instrument, Seat>
        {
            [Instrument.Comb] = new(new Struck { Partials = [(1, 1, 1.5f), (2, 0.07f, 3), (3.01f, 0.05f, 5), (6.27f, 0.15f, 9), (9.9f, 0.05f, 14)], Touch = 0.05f, Slope = 0.5f, Release = 0.5f }.Play, 0.62f, 0.3f, 0, 0.35f),
            [Instrument.Harp] = new(new Struck { Partials = Struck.String(14, 0.31f, 1.35f, 1.8f, 0.35f), Touch = 0.04f, Release = 0.4f }.Play, 0.46f, 0.35f, -0.25f, 0.5f),
            [Instrument.Pizzicato] = new(new Struck { Partials = Struck.String(12, 0.21f, 1.15f, 8, 0.3f), Touch = 0.1f, Release = 0.06f }.Play, 1, 0.3f, 0.25f, 0.3f),
            [Instrument.Bass] = new(new Struck { Partials = Struck.String(9, 0.27f, 1.3f, 1.9f, 0.6f), Attack = 0.005f, Touch = 0.03f, Slope = 0.3f }.Play, 0.85f, 0.06f),
            [Instrument.Growl] = new(new Held { Tilt = 1.15f, Voices = [-5, 5], Body = [(240, 160, 1), (850, 400, 0.4f)], Rest = 0.4f, Attack = 0.008f, Release = 0.06f, Fade = 4, Breath = 0.05f }.Play, 0.55f, 0.06f),
            [Instrument.Glitter] = new(new Struck { Partials = [(1, 1, 3.4f), (2.76f, 0.3f, 6), (5.4f, 0.14f, 10)], Touch = 0.03f, Slope = 0.4f, Release = 0.4f }.Play, 0.34f, 0.4f, 0.3f, 0.4f),
            [Instrument.Toll] = new(new Struck { Partials = [(0.5f, 0.5f, 0.6f), (1, 1, 0.7f), (1.007f, 0.6f, 0.8f), (1.19f, 0.5f, 0.9f), (1.53f, 0.3f, 1.2f), (2.03f, 0.4f, 1.3f), (2.74f, 0.25f, 1.9f), (3.76f, 0.14f, 2.8f)], Slope = 0.3f, Release = 1.5f }.Play, 0.8f, 0.5f, 0.1f),
            [Instrument.Pad] = new(new Held { Tilt = 1.9f, Voices = [-8, -3, 4, 9], Body = [(650, 450, 0.6f)], Attack = 0.55f, Release = 0.8f, Tremble = 0.05f, VibratoRate = 0.6f }.Play, 0.085f, 0.4f, 0, 0, 0.7f),
            [Instrument.Frost] = new(new Held { Tilt = 1.25f, Even = 0.2f, Voices = [-13, 11], Body = [(2300, 800, 0.8f)], Rest = 0.6f, Attack = 0.9f, Release = 1.2f, Vibrato = 7, VibratoRate = 0.45f, Tremble = 0.15f, Breath = 0.04f }.Play, 0.085f, 0.6f, 0, 0, 0.8f),
            [Instrument.Drone] = new(new Held { Tilt = 1.1f, Voices = [-7, 6], Body = [(170, 110, 1)], Rest = 0.2f, Attack = 1, Release = 1.4f, Tremble = 0.18f, VibratoRate = 0.7f }.Play, 0.3f, 0.25f, 0, 0, 0.4f),
            [Instrument.Flute] = new(new Held { Tilt = 2.5f, Even = 1.3f, Overtones = 8, Attack = 0.06f, Release = 0.14f, Vibrato = 13, VibratoRate = 4.9f, Tremble = 0.09f, Scoop = 18, Breath = 0.14f }.Play, 0.34f, 0.45f, 0.12f),
            [Instrument.Reed] = new(new Held { Tilt = 1.2f, Even = 0.35f, Body = [(1150, 450, 1.1f), (2500, 700, 0.3f)], Rest = 0.55f, Attack = 0.045f, Release = 0.1f, Vibrato = 7, Tremble = 0.05f, Scoop = 12, Breath = 0.03f }.Play, 0.34f, 0.4f, -0.15f),
            [Instrument.Fiddle] = new(new Held { Tilt = 1.25f, Body = [(480, 160, 0.7f), (1050, 300, 0.6f), (2700, 900, 0.7f)], Rest = 0.45f, Attack = 0.04f, Release = 0.07f, Vibrato = 14, VibratoRate = 5.7f, Tremble = 0.06f, Scoop = 24, Breath = 0.05f }.Play, 0.32f, 0.35f, -0.2f),
            [Instrument.Accordion] = new(new Held { Tilt = 1.15f, Voices = [-9, 0, 8], Body = [(900, 500, 0.6f), (1900, 600, 0.35f)], Rest = 0.4f, Attack = 0.025f, Release = 0.05f }.Play, 0.2f, 0.2f, 0.25f, 0, 0.25f),
            [Instrument.Strings] = new(new Held { Tilt = 1.4f, Voices = [-11, -5, 0, 6, 12], Body = [(500, 220, 0.4f), (1300, 500, 0.3f)], Rest = 0.7f, Attack = 0.09f, Release = 0.2f, Vibrato = 9, VibratoRate = 5.4f, Breath = 0.03f }.Play, 0.2f, 0.45f, -0.05f, 0, 0.55f),
            [Instrument.Spiccato] = new(new Held { Tilt = 1.3f, Voices = [-7, 0, 8], Body = [(520, 220, 0.5f), (1400, 500, 0.3f)], Rest = 0.6f, Attack = 0.007f, Release = 0.07f, Fade = 9, Breath = 0.12f }.Play, 0.42f, 0.3f, -0.2f, 0.4f, 0.2f),
            [Instrument.Horn] = new(new Held { Tilt = 1.65f, Voices = [-5, 4], Body = [(420, 260, 0.7f)], Attack = 0.08f, Release = 0.18f, Vibrato = 4, Scoop = 22, Breath = 0.02f }.Play, 0.24f, 0.45f, 0.2f, 0, 0.2f),
            [Instrument.Boom] = new(Drum(Instrument.Boom), 0.85f, 0.25f),
            [Instrument.Kick] = new(Drum(Instrument.Kick), 0.8f, 0.04f),
            [Instrument.Tom] = new(Drum(Instrument.Tom), 0.6f, 0.2f, 0.2f),
            [Instrument.Snare] = new(Drum(Instrument.Snare), 0.8f, 0.2f, -0.08f),
            [Instrument.Hat] = new(Drum(Instrument.Hat), 0.62f, 0.05f, 0.3f),
            [Instrument.Crash] = new(Drum(Instrument.Crash), 0.6f, 0.3f, -0.3f),
            [Instrument.Shaker] = new(Drum(Instrument.Shaker), 0.3f, 0.1f, 0.35f),
            [Instrument.Clap] = new(Drum(Instrument.Clap), 1.3f, 0.3f, -0.3f),
            [Instrument.Rim] = new(Drum(Instrument.Rim), 0.7f, 0.3f, 0.3f),
            [Instrument.Tick] = new(Drum(Instrument.Tick), 0.2f, 0.15f, 0.2f),
            [Instrument.Chuff] = new(Drum(Instrument.Chuff), 0.95f, 0.15f, -0.15f),
            [Instrument.Wheel] = new(Drum(Instrument.Wheel), 0.5f, 0.12f, 0.15f)
        };

    private readonly Dictionary<Instrument, Seat> seats;

    /// <summary>Plays a piece, which may be asked for on any thread.</summary>
    /// <param name="score">The piece.</param>
    /// <returns>What was heard.</returns>
    public Recording Play(Score score)
    {
        Tape tape = new(score.Beats * score.Beat, true, true);
        Random random = new(5);

        // A note that comes back is not played again but laid down again, a little louder or later. Only then is a piece done in no time.
        Dictionary<(Instrument Instrument, float Pitch, float Seconds, int Take), float[]> takes = [];

        for (int index = 0; index < score.Notes.Count; index++)
        {
            ScoreNote note = score.Notes[index];
            Seat seat = seats[note.Instrument];
            float seconds = MathF.Round(note.Length * score.Beat, 2);
            float at = (note.Beat * score.Beat) + ((random.NextSingle() - 0.5f) * 2 * score.Looseness);
            float volume = note.Volume * seat.Volume * (0.92f + (random.NextSingle() * 0.16f));
            float pan = Math.Clamp(seat.Pan + (seat.Spread * (note.Pitch - 69) / 24), -0.9f, 0.9f);
            int sides = seat.Width > 0 ? 2 : 1;

            for (int side = 0; side < sides; side++)
            {
                int take = note.Instrument >= Instrument.Boom ? index % 3 : side;

                if (!takes.TryGetValue((note.Instrument, note.Pitch, seconds, take), out float[]? strip))
                {
                    strip = seat.Play(440 * MathF.Pow(2, (note.Pitch - 69) / 12), seconds, random);
                    takes.Add((note.Instrument, note.Pitch, seconds, take), strip);
                }

                float[] laid = note.IsBackward ? [.. strip.Reverse()] : strip;
                tape.Lay(laid, note.IsBackward ? at - ((float)laid.Length / Tape.Rate) : at, volume, Math.Clamp(pan + (seat.Width * ((side * 2) - 1)), -1, 1), seat.Space);
            }
        }

        tape.Ring(score.Ring, 0.35f);
        return tape.Level(score.Loudness);
    }

    private Func<float, float, Random, float[]> Drum(Instrument drum)
        => (frequency, _, random) => new DrumKit(random.Next()).Strike(drum, 69 + (12 * MathF.Log2(frequency / 440)));
}
