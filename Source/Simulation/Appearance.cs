namespace Markwardt.LingeringSky;

/// <summary>
/// What a player's hero looks like: a number for every choice, which whoever shows the hero looks up in its lists. The simulation
/// only carries it along, and every number is valid, since each list wraps around.
/// </summary>
internal sealed record Appearance
{
    /// <summary>The number of choices, which is the number of bytes an appearance is sent as.</summary>
    public static readonly int Size = Enum.GetValues<LookPart>().Length;

    /// <summary>The first choice of everything.</summary>
    public static Appearance Plain { get; } = new(new string('0', Size * 2));

    /// <summary>Reads an appearance from the bytes it was sent as.</summary>
    /// <param name="data">The bytes, of which too many are cut off and too few are filled up with zeros.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Read(ReadOnlySpan<byte> data)
    {
        Span<byte> all = stackalloc byte[Size];
        data[..Math.Min(data.Length, Size)].CopyTo(all);
        return new Appearance(Convert.ToHexString(all));
    }

    /// <summary>Reads an appearance from the text it was written as.</summary>
    /// <param name="code">Two hexadecimal digits for each choice. Whatever does not read as that counts as zeros.</param>
    /// <returns>The appearance.</returns>
    public static Appearance Parse(string? code)
    {
        string digits = new([.. (code ?? "").Where(char.IsAsciiHexDigit).Take(Size * 2)]);
        return Read(Convert.FromHexString(digits.Length % 2 == 0 ? digits : digits[..^1]));
    }

    private Appearance(string code)
        => Code = code;

    /// <summary>The appearance as text: two hexadecimal digits for each choice.</summary>
    public string Code { get; }

    /// <summary>The appearance as the bytes it is sent as.</summary>
    public ReadOnlyMemory<byte> Bytes => Convert.FromHexString(Code);

    /// <summary>Gets the number chosen for a part.</summary>
    /// <param name="part">The part.</param>
    public int this[LookPart part] => int.Parse(Code.AsSpan((int)part * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    /// <summary>Gets the same appearance with another choice for one part.</summary>
    /// <param name="part">The part.</param>
    /// <param name="choice">The number chosen, which wraps around at a byte.</param>
    /// <returns>The appearance.</returns>
    public Appearance With(LookPart part, int choice)
        => new(string.Concat(Code.AsSpan(0, (int)part * 2), Mathf.PosMod(choice, 256).ToString("X2", CultureInfo.InvariantCulture), Code.AsSpan(((int)part * 2) + 2)));
}
