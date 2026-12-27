namespace Markwardt.LingeringSky;

/// <summary>Writes the music of the story, nearly all of which is the phrase of the music box turned over.</summary>
/// <param name="songs">The tunes it is made of.</param>
internal sealed class Composer(Songbook songs)
{
    private readonly Scale high = new(74);
    private readonly Scale middle = new(62);
    private readonly Scale darkHigh = new(74, true);
    private readonly Scale darkMiddle = new(62, true);
    private readonly string home = "D G Em7 A G F#m7 Em7 A7sus4";
    private readonly string shade = "Dm Gm C7 F Gm6 F Gm A7";

    /// <summary>Writes a piece of the story down.</summary>
    /// <param name="track">Which piece.</param>
    /// <returns>The piece.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The piece is not one of the story.</exception>
    public Score Write(MusicTrack track)
        => track switch
        {
            MusicTrack.Town => Town(),
            MusicTrack.Signs => Signs(),
            MusicTrack.Box => Box(),
            MusicTrack.Evening => Evening(),
            MusicTrack.Fair => Fair(),
            MusicTrack.Breach => Breach(),
            MusicTrack.Outsiders => Outsiders(),
            MusicTrack.Hollow => Hollow(),
            MusicTrack.Magpie => Magpie(),
            MusicTrack.Departure => Departure(),
            MusicTrack.Cars => Cars(),
            _ => throw new ArgumentOutOfRangeException(nameof(track), track, "This piece is not one of the story.")
        };

    // The phrase twice, the second time with an octave ringing along in the middle of it.
    private Score Box()
    {
        Score score = new(100, 16, 3) { Looseness = 0.014f, Ring = 1.1f, Loudness = 0.08f };
        score.Sing(Instrument.Comb, 0, songs.Phrase, high, 1, 1.5f);
        score.Sing(Instrument.Comb, 8, songs.Phrase, high, 0.95f, 1.5f);
        score.Sing(Instrument.Comb, 12, songs.Phrase.From(12).Until(5), new Scale(86), 0.3f, 1.4f);
        Roll(score, Instrument.Comb, 0, home, 57, 1, 0.34f, 0, -1, 2);
        Roll(score, Instrument.Comb, 8, home, 57, 1, 0.36f, 0, 2, 1);

        foreach (float beat in new[] { 2.6f, 9.4f, 11, 20.5f, 26.7f, 34.5f, 35.5f, 43.4f, 47.2f })
        {
            score.Add(Instrument.Tick, beat, 0.1f, 60, 0.8f);
        }

        return score;
    }

    // Six times eight bars: the phrase on a flute, on a reed below it, upside down, between the box and the reed, in the relative minor, and in full.
    private Score Town()
    {
        Score score = new(100, 48, 3) { Ring = 2.2f, Loudness = 0.105f };
        string second = "Bm7 G Em7 D/F# G F#m7 Em7 A7";
        string third = "Gadd9 A/G F#m7 Bm7 Em7 A7sus4 D D/F#";
        string fifth = "Bm F#m G D/F# Em7 Bm C A";
        string[] sections = [home, second, third, home, fifth, home];
        float[] clouds = [0.8f, 0.9f, 1, 0.45f, 0.9f, 1.1f];

        for (int section = 0; section < sections.Length; section++)
        {
            int bar = section * 8;
            Cloud(score, Instrument.Pad, bar, sections[section], 57, 4, clouds[section]);

            if (section != 3)
            {
                Ground(score, Instrument.Bass, bar, sections[section], 33, 1, 0, 2.2f);
            }

            if (section is 1 or 4 or 5)
            {
                Ground(score, Instrument.Bass, bar, sections[section], 33, 0.6f, 2, 0.9f, true);
            }

            switch (section)
            {
                case 0 or 5:
                    Roll(score, Instrument.Harp, bar, sections[section], 50, 0.5f, 0.8f, 0, 2, 3, 4, 3, 2);
                    break;

                case 1 or 4:
                    Roll(score, Instrument.Harp, bar, sections[section], 54, 0.5f, 0.75f, 0, 3, 2, 5, 4, 2);
                    break;

                case 2:
                    Roll(score, Instrument.Harp, bar, sections[section], 54, 1, 0.8f, 0, 3, 5);
                    break;

                default:
                    Roll(score, Instrument.Harp, bar, sections[section], 50, 0.5f, 0.85f, 0, 2, 4, 5, -1, 3);
                    break;
            }
        }

        score.Sing(Instrument.Flute, 0, songs.Phrase, high, 0.9f);
        score.Sing(Instrument.Reed, 8, songs.Phrase, middle);
        score.Sing(Instrument.Flute, 8, Melody.Read("8:3 | 6:2 5 | 4:3 | 3:2 1 | 4:2 6 | 5:3 | 9:3 | 7:3"), high, 0.45f);
        score.Sing(Instrument.Flute, 16, Melody.Read("6:1.5 7:0.5 4 | 5:2 9 | 7:1.5 8:0.5 5 | 6:3 | 2:1.5 3:0.5 6 | 5 2:2 | 3 4 5 | 1:3"), high, 0.85f);
        score.Sing(Instrument.Reed, 16, Melody.Read("- - - | - - - | - - - | 1:2 2 | 4:3 | 4:3 | 1 2 3 | 6:2 5"), middle, 0.6f);
        score.Sing(Instrument.Comb, 24, songs.Phrase.Until(9), high, 0.7f, 1.4f);
        score.Sing(Instrument.Reed, 28, songs.Phrase.From(12), middle, 0.9f);
        score.Sing(Instrument.Flute, 32, Melody.Read("1:1.5 0:0.5 3 | 2:2 0 | -1:1.5 1:0.5 4 | 3:3 | 9:1.5 8:0.5 6 | 8 6:2 | 9 7b:2 | 5 7 9"), high, 0.9f);
        score.Sing(Instrument.Reed, 32, Melody.Read("3:3 | 5:3 | 4:2 6 | 5:3 | 4:3 | 3:3 | 4:3 | 5:3"), middle, 0.7f);
        score.Sing(Instrument.Flute, 40, songs.Phrase, high);
        score.Sing(Instrument.Reed, 40, Melody.Read("1:2 3 | 6:2 4 | 4:2 2 | 2:3 | 6:2 4 | 5:3 | 2 3 4 | 1:3"), middle, 0.75f);
        score.Sing(Instrument.Comb, 44, songs.Phrase.From(12), new Scale(86), 0.3f, 1.4f);
        return score;
    }

    // The beginning of the town's own piece, with notes left out, come late or slipped, and something beneath it that does not belong.
    private Score Signs()
    {
        Score score = new(90, 32, 3) { Ring = 3.2f, Loudness = 0.08f, Looseness = 0.012f };
        Random random = new(13);

        foreach (ScoreNote note in Town().Notes.Where(note => note.Beat < score.Beats && note.Instrument != Instrument.Bass).OrderBy(note => note.Beat))
        {
            float fate = random.NextSingle();
            float lost = note.Instrument switch { Instrument.Pad => 0.35f, Instrument.Harp => 0.52f, _ => 0.16f };
            float drift = (random.NextSingle() - 0.62f) * 0.34f;

            if (fate >= lost)
            {
                score.Add(note with
                {
                    Instrument = note.Instrument == Instrument.Pad ? Instrument.Frost : note.Instrument,
                    Beat = note.Beat + (fate > 0.93f ? 1 : fate > 0.86f ? 0.5f : 0),
                    Pitch = note.Pitch + drift - (fate is > 0.8f and < 0.84f ? 1 : 0),
                    Volume = note.Volume * 0.85f
                });
            }
        }

        foreach ((int bar, float length, float pitch) in new[] { (6, 15f, 38f), (8, 12f, 39.2f), (18, 18f, 38f), (21, 9f, 36.8f), (28, 12f, 38f), (29, 9f, 39.2f) })
        {
            score.Add(Instrument.Drone, bar * 3, length, pitch, 0.6f);
        }

        return score;
    }

    // The last two bars of the phrase and what can be made of them: as they are, a step lower, taken up, and at half the speed.
    private Score Evening()
    {
        Score score = new(72, 24, 3) { Ring = 2.8f, Loudness = 0.09f, Looseness = 0.012f };
        string chords = "G A/G D Bm7 Em7 A7sus4 D D G A/G D/F# G Em7 F#m7 Gmaj7 Gmaj7 Em7 G A7sus4 A7sus4 Em7 A7sus4 D Dadd9";
        Melody tail = songs.Phrase.From(18);
        Cloud(score, Instrument.Pad, 0, chords, 55, 3, 0.8f);
        Ground(score, Instrument.Bass, 0, chords, 33, 0.8f, 0, 2.6f);
        Roll(score, Instrument.Harp, 0, chords, 50, 1, 0.75f, 0, 2, 4, 0, -1, 3);
        score.Sing(Instrument.Reed, 0, tail, middle, 0.9f);
        score.Sing(Instrument.Reed, 2, Melody.Read("3 4 5 | 1:3 | 2 3 4 | 5:3"), middle, 0.75f);
        score.Sing(Instrument.Comb, 6, songs.Phrase.Until(3), high, 0.55f, 1.4f);
        score.Sing(Instrument.Flute, 8, Melody.Read("4 5 6 | 9:3 | 8:2 5 | 6:3 | 4 3 2 | 3:3"), high, 0.6f);
        score.Sing(Instrument.Comb, 14, Melody.Read("6 5 3 | -:3"), high, 0.5f, 1.4f);
        score.Sing(Instrument.Reed, 16, tail.Stretched(2), middle, 0.85f);
        score.Sing(Instrument.Comb, 20, tail, high, 0.6f, 1.4f);
        return score;
    }

    // A dance in three that leans into six, with one strain in which the light goes out of it for a moment.
    private Score Fair()
    {
        Score score = new(192, 56, 3) { Ring = 1.2f, Loudness = 0.14f };
        string jig = "G D A D G D Em7 A7";
        string[] strains = [home, home, jig, jig, shade, home, jig];
        Melody run = Melody.Read("8:0.5 6:0.5 4:0.5 6:0.5 8:0.5 9:0.5 | 10:0.5 8:0.5 5:0.5 8:0.5 10 | 9:0.5 7:0.5 5:0.5 7:0.5 9:0.5 10:0.5 | 8 5 3 | 4:0.5 6:0.5 8:0.5 6:0.5 9:0.5 8:0.5 | 8:0.5 5:0.5 3:0.5 5:0.5 8 | 9:0.5 8:0.5 6:0.5 4:0.5 2:0.5 4:0.5 | 5 7 9");

        for (int strain = 0; strain < strains.Length; strain++)
        {
            int bar = strain * 8;
            bool isDim = strain == 4;
            bool isJig = strain is 2 or 3 or 6;
            Ground(score, Instrument.Bass, bar, strains[strain], 38, 1, 0, 0.8f);
            IReadOnlyList<Chord> chords = Chord.Read(strains[strain]);

            for (int step = 0; step < 8; step++)
            {
                float sour = isDim ? -0.22f : step == 5 && strain is 1 or 5 ? -0.12f : 0;

                foreach (float beat in isJig ? [0.5f, 1, 2, 2.5f] : new[] { 1f, 2 })
                {
                    for (int number = 0; number < 3; number++)
                    {
                        score.Add(Instrument.Accordion, ((bar + step) * 3) + beat, isJig ? 0.32f : 0.5f, chords[step].Above(62, number) + sour, isDim ? 0.3f : 0.42f);
                    }
                }

                if (step == 7 && strain is 1 or 4)
                {
                    continue;
                }

                score.Drum(Instrument.Kick, bar + step, isDim ? 0.35f : 0.6f, isJig ? [0, 1.5f] : [0]);
                score.Drum(Instrument.Shaker, bar + step, isDim ? 0.3f : 0.7f, isJig ? [0, 0.5f, 1, 1.5f, 2, 2.5f] : [0, 1, 1.5f, 2, 2.5f]);

                if (!isDim && strain > 0)
                {
                    score.Drum(Instrument.Clap, bar + step, 0.7f, isJig ? [1.5f] : [1, 2]);
                }
            }
        }

        score.Sing(Instrument.Fiddle, 0, Graced(songs.Phrase), high, 0.9f);
        score.Sing(Instrument.Accordion, 8, songs.Phrase, high, 0.85f);
        score.Sing(Instrument.Fiddle, 8, Melody.Read("1:0.5 3:0.5 5:0.5 3:0.5 1:0.5 3:0.5 | 6:0.5 4:0.5 1:0.5 4:0.5 6 | 2:0.5 4:0.5 6:0.5 4:0.5 2 | 5:0.5 7:0.5 5:0.5 2:0.5 0 | 1:0.5 4:0.5 6:0.5 4:0.5 1 | 3:0.5 5:0.5 7:0.5 5:0.5 3 | 2:0.5 4:0.5 6:0.5 8:0.5 6 | 5:3"), high, 0.45f);
        score.Sing(Instrument.Fiddle, 16, run, high, 0.8f, 0.85f);
        score.Sing(Instrument.Fiddle, 24, run, high, 0.85f, 0.85f);
        score.Sing(Instrument.Flute, 24, Melody.Read("6:3 | 5:3 | 5:2 7 | 8:3 | 6:3 | 5:3 | 4:2 2 | 5:3"), high, 0.6f);
        score.Sing(Instrument.Reed, 32, songs.Phrase, darkMiddle, 0.95f);
        score.Sing(Instrument.Fiddle, 40, Graced(songs.Phrase), high);
        score.Sing(Instrument.Accordion, 40, Melody.Read("1:2 3 | 1:2 -1 | -1:2 4 | 2:3 | 6:2 4 | 5:3 | 2 3 4 | 0:3"), high, 0.6f);
        score.Sing(Instrument.Fiddle, 48, run, high, 0.95f, 0.85f);
        score.Sing(Instrument.Accordion, 48, run, middle, 0.6f, 0.85f);
        score.Add(Instrument.Drone, 27, 21, 37.7f, 0.5f);
        score.Add(Instrument.Drone, 90, 36, 37.7f, 0.8f);
        score.Add(Instrument.Drone, 96, 24, 38.9f, 0.55f);
        score.Add(Instrument.Drone, 144, 18, 37.7f, 0.5f);
        return score;
    }

    // The phrase in the minor, driven in four: a run-up, the phrase, a climb out of it, the box heard through the fight, the phrase again with everything, and a turn.
    private Score Breach()
    {
        Score score = new(152, 36, 4) { Ring = 1.4f, Loudness = 0.165f, Looseness = 0.004f };
        string chords = $"Dm Dm Bb C {shade} Bb C Dm Dm Bb C A A7 Dm Gm C7 F {shade} Bb C A7 A7";
        IReadOnlyList<Chord> chart = Chord.Read(chords);
        Melody phrase = songs.Phrase.Driven();
        Melody turn = Melody.Read("4 5 6 | 5 6 7 | 5 7# 9 | 11 9 7#").Driven();
        Melody climb = Melody.Read("6 5 8 | 7:2 9 | 10 9 8 | 5:3 | 6 8 10 | 9:2 7 | 7# 9 11 | 9:3").Driven();

        for (int bar = 0; bar < chart.Count; bar++)
        {
            Chord chord = chart[bar];
            bool isLow = bar is >= 20 and < 24;
            bool isFull = bar is >= 12 and < 20 or >= 24;

            for (int step = 0; step < 8; step++)
            {
                float accent = step is 0 or 3 or 6 ? 1 : 0.62f;
                int number = step < 6 ? step % 3 : step - 6;
                score.Add(Instrument.Spiccato, (bar * 4) + (step * 0.5f), 0.3f, chord.Above(isFull && step >= 6 ? 62 : 50, number), accent * (isLow ? 0.35f : 0.75f));
                score.Add(Instrument.Growl, (bar * 4) + (step * 0.5f), 0.34f, chord.Low(33) + (step == 7 ? 12 : 0), accent * (isLow ? 0.3f : 0.8f));

                if (isFull)
                {
                    score.Add(Instrument.Spiccato, (bar * 4) + (step * 0.5f) + 0.25f, 0.2f, chord.Above(62, number), 0.36f);
                }
            }

            if (isLow)
            {
                score.Drum(Instrument.Boom, bar, 0.7f, 0, 0.75f);
                score.Drum(Instrument.Rim, bar, 0.4f, 1.5f, 3);
                continue;
            }

            score.Drum(Instrument.Kick, bar, 0.95f, 0, 1.5f, 3);
            score.Drum(Instrument.Hat, bar, 0.5f, 0, 0.5f, 1, 1.5f, 2, 2.5f, 3, 3.5f);

            if (bar >= 2)
            {
                score.Drum(Instrument.Snare, bar, 0.8f, bar % 4 == 3 ? [1, 3, 3.25f, 3.5f, 3.75f] : [1, 3]);
            }

            if (bar % 4 == 3)
            {
                score.Add(Instrument.Tom, (bar * 4) + 2, 0.2f, 50, 0.9f);
                score.Add(Instrument.Tom, (bar * 4) + 2.5f, 0.2f, 45, 0.9f);
            }

            if (bar % 2 == 0)
            {
                score.Drum(Instrument.Boom, bar, 0.75f, 0);
            }

            if (bar is 4 or 12 or 24 or 32)
            {
                score.Drum(Instrument.Crash, bar, 0.8f, 0);
            }
        }

        // The third of the chord is left to the tune, which passes it by a half step.
        Cloud(score, Instrument.Strings, 0, chords.Replace("Dm", "D5").Replace("C7", "Gm/C"), 57, 3, 0.4f);
        score.Sing(Instrument.Horn, 2, songs.Phrase.From(18).Until(3).Driven(), darkMiddle, 0.8f);
        score.Sing(Instrument.Horn, 4, phrase, darkMiddle);
        score.Sing(Instrument.Strings, 4, phrase, darkHigh, 0.75f);
        score.Sing(Instrument.Strings, 12, climb, darkHigh);
        score.Sing(Instrument.Horn, 12, climb, darkMiddle, 0.6f);
        score.Sing(Instrument.Comb, 20, songs.Phrase.Until(9).Driven(), darkHigh, 1.1f, 1.2f);
        score.Sing(Instrument.Strings, 24, phrase, darkHigh, 1.15f);
        score.Sing(Instrument.Fiddle, 24, phrase, new Scale(86, true), 0.4f);
        score.Sing(Instrument.Horn, 24, Melody.Read("1 3 5 | 4:2 6 | 7 5 3 | 4:3 | 6 4 2 | 3:3 | 4 2 4 | 7#:3").Driven(), darkMiddle, 0.9f);
        score.Sing(Instrument.Strings, 32, turn, darkHigh, 1.1f);
        score.Sing(Instrument.Horn, 32, turn, darkMiddle, 0.9f);
        return score;
    }

    // Four times the phrase sets out and gets further, and each time it is struck down before it can end.
    private Score Outsiders()
    {
        Score score = new(80, 20, 4) { Ring = 3.4f, Loudness = 0.16f, Looseness = 0.004f };
        IReadOnlyList<Chord> halves = Chord.Read("Dm Dm Eb/D Eb/D Dm Gm Dm Dm Dm Gm C7 F Eb/D Eb/D Dm Dm Dm Gm C7 F Gm6 F Eb/D Dm Dm Gm C7 F Gm6 F Gm Eb/D Dm Eb/D Dm Bb Gm Eb/D Dm Dm");
        Melody hurried = songs.Phrase.Driven().Stretched(0.5f);
        (int Bar, int Notes)[] tries = [(2, 5), (4, 9), (8, 14), (12, 17)];
        float[] blows = [12, 24, 44, 62];

        for (int half = 0; half < halves.Count; half++)
        {
            for (int number = 0; number < 3; number++)
            {
                score.Add(Instrument.Frost, half * 2, 2.1f, halves[half].Above(50, number), half is >= 32 or < 4 ? 1.2f : 0.9f);
            }

            score.Add(Instrument.Horn, half * 2, 1.5f, halves[half].Low(38), half is 2 or 3 or >= 32 ? 0.8f : 0.4f);
        }

        for (int bar = 0; bar < 20; bar++)
        {
            score.Add(Instrument.Drone, bar * 4, 4, 38, 0.4f);
            score.Drum(Instrument.Boom, bar, 0.62f, bar % 4 == 1 ? [0, 2.5f, 3.25f] : [0, 2.5f]);
            score.Drum(Instrument.Rim, bar, 0.3f, 1, 3);

            if (bar >= 16)
            {
                score.Drum(Instrument.Boom, bar, 0.55f, 1, 1.5f, 3.5f);
                score.Drum(Instrument.Snare, bar, 0.35f, 2, 3.75f);
            }
        }

        foreach ((int bar, int notes) in tries)
        {
            score.Sing(Instrument.Strings, bar, hurried.Until(notes), darkHigh, 1.2f, 0.9f);
            score.Sing(Instrument.Glitter, bar, hurried.Until(notes), darkHigh, 0.7f, 1);
        }

        foreach (float blow in blows)
        {
            score.Add(Instrument.Boom, blow, 0.2f, 60, 1.1f);
            score.Add(Instrument.Crash, blow, 0.2f, 60, 0.7f);
            score.Add(Instrument.Toll, blow, 5, 50, 0.9f);
            score.Add(Instrument.Horn, blow, 2.5f, 39, 0.9f);
            score.Add(Instrument.Horn, blow, 2.5f, 38, 0.9f);
        }

        return score;
    }

    // The chords of the phrase, each for nine seconds, with tones missing and sinking, and what is plucked is heard before it is plucked.
    private Score Hollow()
    {
        Score score = new(60, 24, 3) { Ring = 5, Loudness = 0.085f, Looseness = 0.03f };
        IReadOnlyList<Chord> chart = Chord.Read(home);
        (int Low, int High)[] kept = [(0, 2), (1, 2), (0, 3), (0, 2), (0, 1), (1, 3), (0, 1), (1, 2)];
        float[] sinks = [0, -0.18f, -0.1f, -0.32f, -0.24f, -0.4f, -0.22f, -0.12f];

        for (int step = 0; step < chart.Count; step++)
        {
            float beat = step * 9;
            Chord chord = chart[step];
            float low = chord.Above(50, kept[step].Low) + sinks[step];
            float top = chord.Above(57, kept[step].High) + (sinks[step] * 0.5f);
            score.Add(Instrument.Frost, beat - 1, 9.5f, low, 1);
            score.Add(Instrument.Frost, beat + 2, 7, top, 0.8f);
            score.Add(Instrument.Pad, beat, 8.5f, low - 12, 0.7f);
            score.Add(Instrument.Drone, beat, 8, chord.Low(31) + sinks[step], 0.55f);
            score.Add(new ScoreNote(Instrument.Harp, beat, 3, chord.Above(57, 0) + sinks[step], 1, true));
            score.Add(new ScoreNote(Instrument.Harp, beat + 0.02f, 3, chord.Above(62, 2) + sinks[step], 0.8f, true));
            score.Add(new ScoreNote(Instrument.Comb, beat + 4.5f + (step % 3 * 0.5f), 2.5f, chord.Above(74, step % 3) + sinks[step], 0.6f, true));

            if (step % 2 == 1)
            {
                score.Add(Instrument.Comb, beat + 6.5f, 3, chord.Above(74, (step + 1) % 3) + (sinks[step] * 2), 0.45f);
                score.Add(new ScoreNote(Instrument.Toll, beat + 3, 4, chord.Low(38) + sinks[step], 0.5f, true));
            }
        }

        return score;
    }

    // Sharp and glittering on top, while the bass walks through the phrase without anybody saying so.
    private Score Magpie()
    {
        Score score = new(168, 40, 4) { Ring = 1.1f, Loudness = 0.155f, Looseness = 0.003f };
        string below = "Bm Em A7 F# Em6 D Em F#7";
        string sway = "G F# G F# Em F# G F#7";
        IReadOnlyList<Chord> chart = Chord.Read($"{below} {below} {sway} {below} {below}");
        Scale sharp = new(71, true);
        Scale bass = new(35, true);
        Melody phrase = songs.Phrase.Driven();
        Melody theme = Melody.Read("8:0.5 -:0.5 8:0.5 7#:0.5 8:0.5 10:0.5 -:1 | 11:0.5 -:0.5 8:0.5 6:0.5 8 - | 9:0.5 -:0.5 9:0.5 7:0.5 4:0.5 7:0.5 -:1 | 5:0.5 7#:0.5 9:0.5 7#:0.5 5 - | 6:0.5 -:0.5 6:0.5 8:0.5 9:0.5 11:0.5 -:1 | 10:0.5 7:0.5 5:0.5 7:0.5 10 - | 11:0.25 10:0.25 11:0.5 8:0.5 6:0.5 4:0.5 6:0.5 8 | 7#:0.5 9:0.5 11:0.5 9:0.5 7# -");
        Melody taunt = Melody.Read("8:1.5 9:0.5 8:0.5 6:0.5 8 | 7#:1.5 8:0.5 7#:0.5 5:0.5 7# | 10:1.5 11:0.5 10:0.5 8:0.5 10 | 9:1.5 10:0.5 9:0.5 7#:0.5 9 | 11:0.5 10:0.5 8:0.5 6:0.5 11:0.5 10:0.5 8:0.5 6:0.5 | 9:0.5 8:0.5 7#:0.5 5:0.5 9:0.5 8:0.5 7#:0.5 5:0.5 | 6:0.5 8:0.5 10:0.5 8:0.5 13:2 | 12:2 -:2");

        for (int bar = 0; bar < chart.Count; bar++)
        {
            Chord chord = chart[bar];
            bool isBridge = bar is >= 16 and < 24;
            bool isFull = bar >= 24;
            score.Drum(Instrument.Kick, bar, 0.85f, isBridge ? [0, 2.5f] : [0, 1.5f, 3]);
            score.Drum(Instrument.Hat, bar, isBridge ? 0.35f : 0.5f, 0.5f, 1, 1.5f, 2.5f, 3, 3.5f);
            score.Drum(Instrument.Rim, bar, 0.7f, isBridge ? [1, 3, 3.5f] : [1, 2.5f]);

            if (bar >= 8 && !isBridge)
            {
                score.Drum(Instrument.Snare, bar, 0.6f, bar % 4 == 3 ? [2, 3.25f, 3.5f, 3.75f] : [2]);
            }

            if (bar % 8 == 0)
            {
                score.Drum(Instrument.Crash, bar, 0.6f, 0);
            }

            foreach (float beat in new[] { 0.5f, 2, 3.5f })
            {
                for (int number = 0; number < 3; number++)
                {
                    score.Add(Instrument.Pizzicato, (bar * 4) + beat, 0.3f, chord.Above(57, number), beat == 2 ? 0.45f : 0.6f);
                }
            }

            for (int step = 0; step < 16 && isFull; step++)
            {
                score.Add(Instrument.Spiccato, (bar * 4) + (step * 0.25f), 0.2f, chord.Above(62, (step * 2) % 5), step % 4 == 0 ? 0.62f : 0.38f);
            }

            if (bar % 4 == 3 || bar is >= 24 and < 32)
            {
                for (int step = 0; step < 8; step++)
                {
                    score.Add(Instrument.Glitter, (bar * 4) + (bar % 4 == 3 ? 2 : 0) + (step * 0.25f), 0.5f, chord.Above(78, bar % 8 == 3 ? step : 7 - step), 0.5f);
                }
            }

            if (isBridge)
            {
                score.Add(Instrument.Growl, bar * 4, 1, chord.Low(35), 0.9f);
                score.Add(Instrument.Growl, (bar * 4) + 2.5f, 0.5f, chord.Low(35), 0.7f);
            }
        }

        foreach (int bar in new[] { 0, 8, 24, 32 })
        {
            score.Sing(Instrument.Growl, bar, phrase, bass, 1.1f, 0.8f);
            score.Sing(Instrument.Bass, bar, phrase, bass, 0.8f);
        }

        foreach (int bar in new[] { 8, 32 })
        {
            score.Sing(Instrument.Pizzicato, bar, theme, sharp, 1.1f, 0.8f);
            score.Sing(Instrument.Glitter, bar, theme, new Scale(83, true), 0.55f);
        }

        score.Sing(Instrument.Reed, 16, taunt, sharp, 0.95f, 0.85f);
        score.Sing(Instrument.Strings, 32, theme, sharp, 0.6f, 0.85f);
        score.Sing(Instrument.Strings, 24, Melody.Read("8:4 | 11:4 | 9:4 | 7#:4 | 9:4 | 10:4 | 11:4 | 12:2 11 9"), sharp, 0.6f);
        return score;
    }

    // An engine in three. The phrase sets out as it always has, the ferry song calls from the side, and then the phrase is carried through to its first step at last.
    private Score Departure()
    {
        Score score = new(144, 48, 3) { Ring = 2.4f, Loudness = 0.155f };
        string ahead = "D G Em7 A G F#m7 Em7 A7sus4";
        string chords = $"D D G/D G/D A/D A/D D Dadd9 {home} D Bm7 D/F# A7sus4 G G Em7 A {ahead} D D G/D D Bm7 G Em7 A Bb C D D Bb C A7sus4 A7";
        IReadOnlyList<Chord> chart = Chord.Read(chords);

        for (int bar = 0; bar < chart.Count; bar++)
        {
            Chord chord = chart[bar];
            bool isFull = bar >= 24;
            float power = bar < 8 ? 0.5f + (bar * 0.05f) : isFull ? 1 : 0.8f;
            score.Drum(Instrument.Chuff, bar, power * 0.9f, 0);
            score.Drum(Instrument.Chuff, bar, power * 0.5f, 0.75f, 1.5f, 2.25f);
            score.Drum(Instrument.Wheel, bar, power * 0.7f, 0, 0.25f, 1.5f, 1.75f);

            if (bar >= 4)
            {
                score.Drum(Instrument.Kick, bar, power * 0.7f, 0, 1.5f);
            }

            if (isFull)
            {
                score.Drum(Instrument.Snare, bar, 0.4f, bar % 8 == 7 ? [0.75f, 1.5f, 2, 2.25f, 2.5f, 2.75f] : [0.75f, 2.25f]);
                score.Drum(Instrument.Hat, bar, 0.4f, 0.5f, 1, 2, 2.5f);
            }

            if (bar is 8 or 24 or 32 or 40)
            {
                score.Drum(Instrument.Crash, bar, 0.7f, 0);
                score.Drum(Instrument.Boom, bar, 0.8f, 0);
            }

            foreach (float beat in new[] { 0, 0.75f, 1.5f, 2.25f })
            {
                score.Add(isFull ? Instrument.Growl : Instrument.Bass, (bar * 3) + beat, 0.55f, chord.Low(33) + (beat == 2.25f ? 12 : 0), beat == 0 ? 0.9f : 0.55f);
            }
        }

        Cloud(score, Instrument.Pad, 0, chords, 57, 4, 0.8f);
        Roll(score, Instrument.Harp, 0, chords, 50, 0.5f, 0.8f, 0, 1, 2, 3, 4, 5);
        score.Sing(Instrument.Horn, 2, Melody.Read("1:3 | 4:3 | 5:3 | 7:3 | 8:6"), middle, 0.6f);
        score.Sing(Instrument.Horn, 8, songs.Phrase, middle);
        score.Sing(Instrument.Flute, 8, songs.Phrase, high, 0.5f);
        Melody ferry = songs.Ferry.Stretched(0.5f);
        score.Sing(Instrument.Flute, 16 - (0.5f / 3), ferry, high, 1.05f);
        score.Sing(Instrument.Strings, 20, Melody.Read("4:3 | 6:3 | 4 5 6 | 7:3"), high, 0.8f);
        score.Sing(Instrument.Strings, 24, songs.Phrase.Until(14), high, 1.1f);
        score.Sing(Instrument.Horn, 24, Melody.Read("1:2 3 | 6:2 4 | 4:2 2 | 2:3 | 6:2 4 | 5:3"), middle, 0.8f);
        score.Sing(Instrument.Strings, 30, songs.Homecoming, high, 1.15f);
        score.Sing(Instrument.Horn, 30, songs.Homecoming, middle);
        score.Sing(Instrument.Glitter, 32, Melody.Read("10:1.5 9:0.5 8 | 8:3"), high, 0.5f);
        score.Sing(Instrument.Horn, 35, Melody.Read("3:1.5 2:0.5 5 | 6:3 | 4:2 6 | 9:2 8 | 7:3"), middle, 0.85f);
        score.Sing(Instrument.Strings, 35, Melody.Read("5:3 | 8:3 | 6:3 | 4 5 6 | 7:3"), high, 0.75f);
        score.Sing(Instrument.Strings, 40, Melody.Read("8:1.5 9:0.5 10b | 9:2 7b | 10:3 | 10 9 8 | 8:1.5 9:0.5 10b | 11:2 9 | 9:3 | 9:3"), high, 1.1f);
        score.Sing(Instrument.Horn, 40, Melody.Read("6b:3 | 7b:3 | 8:3 | 5:3 | 6b:3 | 7b:3 | 8:3 | 7:3"), middle, 0.8f);
        return score;
    }

    // Four times eight bars over wheels that never stop: wide chords, the phrase from afar, something new, and an end that does not hurry.
    private Score Cars()
    {
        Score score = new(80, 32, 3) { Ring = 3, Loudness = 0.1f, Looseness = 0.01f };
        string chords = $"D E/D G/D D Bm7 E7 G A7sus4 {home} G D/F# Em7 D/F# G A Bm7 Bm7 G Gm6 D/F# Bm7 Em7 A7sus4 D Dadd9";
        Cloud(score, Instrument.Pad, 0, chords, 57, 4, 0.85f);
        Ground(score, Instrument.Bass, 0, chords, 33, 0.7f, 0, 2.6f);
        Roll(score, Instrument.Harp, 0, chords, 50, 0.5f, 0.7f, 0, 2, 4, 3, 5, -1);

        for (int bar = 0; bar < 32; bar++)
        {
            score.Drum(Instrument.Wheel, bar, 0.9f, 0, 0.22f);
            score.Drum(Instrument.Wheel, bar, 0.6f, 1.5f, 1.72f);
            score.Drum(Instrument.Shaker, bar, 0.16f, 0.75f, 2.25f);
        }

        score.Sing(Instrument.Comb, 0, Melody.Read("- 5 9 | - 6 4# | - 4 8 | 5:3 | - 3 8 | - 6 4# | - 6 9 | 8:3"), high, 0.6f, 1.4f);
        score.Sing(Instrument.Flute, 8, songs.Phrase, high, 0.7f);
        score.Sing(Instrument.Reed, 16, Melody.Read("6:3 | 5:2 3 | 4:1.5 3:0.5 2 | 3:3 | 4 5 6 | 9:2 7 | 8:3"), middle, 0.8f);
        score.Sing(Instrument.Flute, 24, Melody.Read("9:2 8 | 6b:3 | 5:3 | 8:2 6 | 4 5 6 | 9:3"), high, 0.65f);
        score.Sing(Instrument.Comb, 30, Melody.Read("3:1.5 2:0.5 1 | 1:3"), high, 0.6f, 1.4f);
        return score;
    }

    private void Cloud(Score score, Instrument instrument, int bar, string names, int lowest, int count, float volume)
    {
        IReadOnlyList<Chord> chords = Chord.Read(names);

        for (int step = 0; step < chords.Count; step++)
        {
            for (int number = 0; number < Math.Min(count, chords[step].Tones.Count); number++)
            {
                score.Add(instrument, (bar + step) * score.BeatsPerBar, score.BeatsPerBar, chords[step].Above(lowest, number), volume);
            }
        }
    }

    // One note of the chord in every bar: its lowest, or the next one that is well above it.
    private void Ground(Score score, Instrument instrument, int bar, string names, int lowest, float volume, float beat, float length, bool isUpper = false)
    {
        IReadOnlyList<Chord> chords = Chord.Read(names);

        for (int step = 0; step < chords.Count; step++)
        {
            int low = chords[step].Low(lowest);
            score.Add(instrument, ((bar + step) * score.BeatsPerBar) + beat, length, isUpper ? chords[step].Above(low + 5, 0) : low, volume);
        }
    }

    // The notes of the chords one after the other, in an order that begins again with every so many. Minus one is a rest, and a note rings on into the next chord only if it belongs there.
    private void Roll(Score score, Instrument instrument, int bar, string names, int lowest, float pace, float volume, params ReadOnlySpan<int> order)
    {
        IReadOnlyList<Chord> chords = Chord.Read(names);
        int steps = (int)(chords.Count * score.BeatsPerBar / pace);

        for (int step = 0; step < steps; step++)
        {
            int number = order[step % order.Length];

            if (number >= 0)
            {
                float beat = step * pace;
                float within = beat % score.BeatsPerBar;
                int place = (int)(beat / score.BeatsPerBar);
                int pitch = chords[place].Above(lowest, number);
                bool isKept = chords[(place + 1) % chords.Count].Tones.Contains(pitch % 12);
                score.Add(instrument, (bar * score.BeatsPerBar) + beat, isKept ? pace * 4 : MathF.Min(pace * 4, score.BeatsPerBar - within), pitch, within == 0 ? volume : volume * 0.8f);
            }
        }
    }

    // Long notes are broken by a quick one from above, as a fiddler would.
    private Melody Graced(Melody tune)
        => tune with
        {
            Notes = [.. tune.Notes.SelectMany(note => note.Length < 1.5f
                ? new[] { note }
                : [note with { Length = 0.7f }, note with { Beat = note.Beat + 0.7f, Step = note.Step + 1, Length = 0.16f }, note with { Beat = note.Beat + 0.86f, Length = note.Length - 0.86f }])]
        };
}
