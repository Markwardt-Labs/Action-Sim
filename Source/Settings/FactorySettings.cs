namespace Markwardt.LingeringSky;

/// <summary>What the settings are before the player changes them.</summary>
internal sealed class FactorySettings
{
    private readonly PictureBook pictures = new();

    /// <summary>Puts one page of the settings back the way it came.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="tab">Which page.</param>
    public void Restore(ISettingsStore settings, SettingsTab tab)
    {
        switch (tab)
        {
            case SettingsTab.Gameplay:
                settings.CameraShake = 1;
                settings.IsTargetFollowed = true;
                settings.TextPace = TextPace.Normal;
                settings.HasHints = true;
                settings.IsDevMode = false;
                break;

            case SettingsTab.Video:
                settings.ScreenMode = ScreenMode.Windowed;
                settings.WindowSize = new Vector2I(1600, 900);
                settings.IsVsync = true;
                settings.FrameLimit = 0;
                settings.Graphics = pictures.All[Detail.High];
                settings.FieldOfView = 54;
                settings.Brightness = 1;
                settings.IsStatsShown = false;
                break;

            case SettingsTab.Sound:
                settings.Master = 0.8f;
                settings.Music = 0.6f;
                settings.Effects = 0.9f;
                settings.Ambience = 0.9f;
                settings.Interface = 0.9f;
                settings.Voices = 0.9f;
                settings.IsQuietInBackground = false;
                break;

            default:
                settings.MouseSensitivity = 1;
                settings.Sensitivity = 1;
                settings.InvertsTurn = false;
                settings.InvertsLook = false;
                settings.DeadZone = 0.25f;
                settings.Bindings = "";
                break;
        }
    }
}
