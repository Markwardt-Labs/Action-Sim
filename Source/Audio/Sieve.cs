namespace Markwardt.LingeringSky;

/// <summary>Lets only what lies around one frequency through, which turns noise into wind, water or a brush on stone.</summary>
internal sealed class Sieve
{
    private float first;
    private float second;
    private float slope = 0.1f;
    private float loss = 1;
    private float open = 1;

    /// <summary>Moves it to another frequency.</summary>
    /// <param name="frequency">The frequency in hertz.</param>
    /// <param name="sharpness">How narrow it is: below one nearly everything around gets through, at ten hardly more than a tone.</param>
    public void Tune(float frequency, float sharpness)
    {
        slope = MathF.Tan(MathF.PI * Math.Clamp(frequency, 20, Tape.Rate * 0.45f) / Tape.Rate);
        loss = 1 / sharpness;
        open = 1 / (1 + (slope * (slope + loss)));
    }

    /// <summary>Lets one sample through.</summary>
    /// <param name="sample">The sample.</param>
    /// <returns>What is left of it.</returns>
    public float Pass(float sample)
    {
        float band = open * (first + (slope * (sample - second)));
        float low = second + (slope * band);
        first = (2 * band) - first;
        second = (2 * low) - second;
        return band * loss;
    }
}
