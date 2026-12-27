namespace Markwardt.LingeringSky;

/// <summary>What tells somebody from afar that a thing can be used: now and then a gleam runs up over it and a star or two flash where it leaves.</summary>
internal sealed class Glimmer
{
    /// <summary>Lays a gleam over a thing.</summary>
    /// <param name="parent">The thing.</param>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="half">Half its size.</param>
    /// <param name="meshes">What the gleam runs over.</param>
    public Glimmer(Node3D parent, Fitter fitter, Vector3 middle, Vector3 half, params MeshInstance3D[] meshes)
    {
        (this.half, this.meshes) = (half, meshes);
        motes = new Motes(fitter.Kit, 9, half.Length() + 1) { Position = middle };
        parent.AddChild(motes);
        lower = middle.Y - half.Y - (half.X * 0.5f) - 0.2f;
        upper = middle.Y + half.Y + (half.X * 0.5f) + 0.2f;
    }

    private readonly Vector3 half;
    private readonly MeshInstance3D[] meshes;
    private readonly Motes motes;
    private readonly float lower;
    private readonly float upper;
    private readonly float pause = 2.7f;
    private readonly float sweep = 0.85f;
    private readonly float away = -1000;
    private readonly Color gold = new(1, 0.9f, 0.6f);
    private readonly Grain grain = new();
    private bool isGleaming;

    /// <summary>Shows it as it is now.</summary>
    /// <param name="isOn">Whether the thing can be used.</param>
    /// <param name="place">Where the thing is, so that no two of them flash at the same time.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    public void Show(bool isOn, Vector3 place, float tick)
    {
        float time = (tick * SimTime.Delta) + Mathf.PosMod((place.X * 0.37f) + (place.Z * 0.61f), pause);
        int round = (int)MathF.Floor(time / pause);
        float within = time - (round * pause);
        bool isPassing = isOn && within < sweep;

        if (isPassing || isGleaming)
        {
            foreach (MeshInstance3D mesh in meshes)
            {
                mesh.SetInstanceShaderParameter("gleam", isPassing ? Mathf.Lerp(lower, upper, within / sweep) : away);
            }
        }

        isGleaming = isPassing;
        motes.Clear();

        for (int star = 0; star < 3 && isOn; star++)
        {
            float share = (within - 0.35f - (star * 0.42f)) / (star == 0 ? 0.8f : 0.6f);

            if (share is <= 0 or >= 1)
            {
                continue;
            }

            int throw_ = (round * 7) + (star * 3);
            float angle = grain.Roll(throw_) * MathF.Tau;
            float up = 0.25f + (0.75f * grain.Roll(throw_ + 1));
            Vector3 at = new(MathF.Sin(angle) * half.X, up * half.Y, MathF.Cos(angle) * half.Z);
            float bright = MathF.Sin(share * MathF.PI);
            float size = (star == 0 ? 0.2f : 0.12f) * (0.4f + (0.6f * bright));
            motes.Add(at, size, gold with { A = bright * 0.95f }, SparkShape.Star, share * 0.5f);
            motes.Add(at, size * 1.5f, gold with { A = bright * 0.3f });
        }

        motes.Finish();
    }
}
