namespace Markwardt.LingeringSky;

/// <summary>The faces a player can pick from.</summary>
internal sealed class FaceBook
{
    /// <summary>Every face.</summary>
    public IReadOnlyList<FaceStyle> All { get; } =
    [
        new() { Name = "Bright", EyeHigh = 0.0128f, EyeLow = 0.0112f, Iris = 0.0256f, BrowTilt = 0.1f, Smile = 0.0045f, Blush = 0.5f },
        new() { Name = "Keen", EyeWide = 0.0392f, EyeHigh = 0.0112f, EyeLow = 0.01f, Tilt = 0.17f, Iris = 0.0236f, Lash = 1.1f, BrowLift = 0.0184f, BrowTilt = 0.24f, BrowArch = 0.004f, BrowThick = 0.0038f, MouthWide = 0.05f, Smile = 0.0025f, Blush = 0.3f },
        new() { Name = "Gentle", EyeWide = 0.0382f, EyeHigh = 0.0126f, EyeLow = 0.0113f, Tilt = 0.02f, Round = 2.6f, Iris = 0.0252f, Lash = 1.1f, BrowLift = 0.0244f, BrowTilt = -0.05f, BrowThick = 0.003f, MouthWide = 0.047f, Smile = 0.004f, Blush = 0.6f },
        new() { Name = "Stern", EyeWide = 0.0384f, EyeHigh = 0.0098f, EyeLow = 0.0094f, Tilt = 0.12f, Round = 3, Iris = 0.022f, Lash = 0.95f, BrowLift = 0.0158f, BrowTilt = 0.22f, BrowArch = 0.002f, BrowThick = 0.0042f, MouthWide = 0.052f, Smile = -0.002f, Lips = 0.85f, Blush = 0.15f },
        new() { Name = "Cheery", EyeWide = 0.0394f, EyeHigh = 0.0136f, EyeLow = 0.0112f, Tilt = 0.08f, Round = 2.2f, Iris = 0.0262f, BrowLift = 0.0248f, BrowTilt = 0.05f, BrowArch = 0.0075f, BrowThick = 0.0032f, MouthWide = 0.057f, Smile = 0.0062f, Open = 0.0072f, Blush = 0.6f },
        new() { Name = "Dreamy", EyeWide = 0.0388f, EyeHigh = 0.0102f, EyeLow = 0.0112f, Tilt = 0.05f, Round = 2.9f, Iris = 0.0248f, Lash = 1.2f, BrowLift = 0.0236f, BrowTilt = -0.02f, BrowArch = 0.0065f, BrowThick = 0.0029f, MouthWide = 0.046f, Smile = 0.0025f, Lips = 1.1f, Blush = 0.5f },
        new() { Name = "Sly", EyeWide = 0.0402f, EyeHigh = 0.0106f, EyeLow = 0.0092f, Tilt = 0.22f, Round = 2, Iris = 0.0228f, Lash = 1.25f, BrowLift = 0.0198f, BrowTilt = 0.19f, BrowArch = 0.0065f, BrowThick = 0.0031f, MouthWide = 0.054f, Smile = 0.005f, Lips = 1.15f, Blush = 0.3f },
        new() { Name = "Calm", EyeWide = 0.0384f, EyeHigh = 0.0116f, EyeLow = 0.0106f, Tilt = 0.1f, Round = 2.6f, Iris = 0.024f, BrowLift = 0.0212f, BrowTilt = 0.1f, BrowArch = 0.0045f, MouthWide = 0.049f, Smile = 0.0012f, Blush = 0.3f },
        new() { Name = "Freckled", EyeWide = 0.0394f, EyeHigh = 0.0126f, EyeLow = 0.0108f, Tilt = 0.09f, Round = 2.3f, Iris = 0.025f, BrowLift = 0.0226f, BrowTilt = 0.09f, BrowArch = 0.005f, BrowThick = 0.0037f, MouthWide = 0.054f, Smile = 0.005f, Blush = 0.45f, Freckles = 1 },
        new() { Name = "Weathered", EyeWide = 0.0378f, EyeHigh = 0.0098f, EyeLow = 0.009f, Tilt = 0.02f, Round = 2.7f, Iris = 0.0214f, Lash = 0.85f, BrowLift = 0.0198f, BrowTilt = 0.02f, BrowArch = 0.004f, BrowThick = 0.0036f, MouthWide = 0.052f, Smile = 0.0014f, Lips = 0.8f, Blush = 0.4f, Lines = 0.7f },
        new() { Name = "Grizzled", EyeWide = 0.0374f, EyeHigh = 0.0088f, EyeLow = 0.0084f, Tilt = 0.04f, Round = 3, Iris = 0.0202f, Lash = 0.85f, BrowLift = 0.0168f, BrowTilt = 0.1f, BrowArch = 0.002f, BrowThick = 0.0048f, MouthWide = 0.052f, Smile = -0.0006f, Lips = 0.75f, Blush = 0.3f, Lines = 0.9f, Stubble = 0.8f },
        new() { Name = "Kindly", EyeWide = 0.0376f, EyeHigh = 0.0104f, EyeLow = 0.0088f, Tilt = -0.02f, Round = 2.2f, Iris = 0.022f, Lash = 0.9f, BrowLift = 0.0232f, BrowTilt = -0.04f, BrowArch = 0.0075f, BrowThick = 0.0031f, MouthWide = 0.058f, Smile = 0.0062f, Blush = 0.95f, Lines = 0.5f },
        new() { Name = "Venerable", EyeWide = 0.0376f, EyeHigh = 0.0092f, EyeLow = 0.0088f, Tilt = -0.03f, Round = 2.6f, Iris = 0.0208f, Lash = 0.8f, BrowLift = 0.0204f, BrowTilt = -0.06f, BrowArch = 0.005f, BrowThick = 0.0046f, MouthWide = 0.05f, Smile = 0.002f, Lips = 0.7f, Blush = 0.3f, Lines = 1, Moustache = 1 }
    ];
}
