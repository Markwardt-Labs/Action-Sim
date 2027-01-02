#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>What the player can set: how it comes, the levels of the picture, keys and buttons of their own, and the panel it is all set on.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SettingsTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly ErrorWatch watch = new();
    private readonly SceneDriver driver = new(testScene);
    private readonly PictureBook pictures = new();

    private FakeSettings Settings => backstage.Settings;

    private InputBindings Keys => backstage.Keys;

    /// <summary>Starts to listen for errors.</summary>
    [SetupAll]
    public void Listen()
        => OS.AddLogger(watch);

    /// <summary>Stops listening.</summary>
    [CleanupAll]
    public void Deafen()
        => OS.RemoveLogger(watch);

    /// <summary>Puts every key back, since the engine keeps them for all tests.</summary>
    /// <returns>A task that ends once the engine has taken note.</returns>
    [Cleanup]
    public async Task PutBack()
    {
        await driver.LetGo();
        Keys.Overrides = "";
        Keys.DeadZone = 0.25f;
    }

    /// <summary>Restoring a page puts its own settings back and leaves those of the others.</summary>
    [Test]
    public void APageIsRestoredByItself()
    {
        FactorySettings factory = new();
        Settings.CameraShake = 0;
        Settings.Master = 0.1f;
        Settings.FieldOfView = 70;
        Settings.Graphics = pictures.All[Detail.Low];
        Settings.Bindings = "jump/b=k75";

        factory.Restore(Settings, SettingsTab.Video);
        Settings.FieldOfView.ShouldBe(54);
        Settings.Graphics.ShouldBe(pictures.All[Detail.High]);
        Settings.CameraShake.ShouldBe(0);
        Settings.Master.ShouldBe(0.1f);
        Settings.Bindings.ShouldNotBeEmpty();

        foreach (SettingsTab tab in Enum.GetValues<SettingsTab>())
        {
            factory.Restore(Settings, tab);
        }

        Settings.CameraShake.ShouldBe(1);
        Settings.Master.ShouldBe(0.8f);
        Settings.Bindings.ShouldBeEmpty();
    }

    /// <summary>Every level of the picture is found by its name, and one that was mixed by hand has none.</summary>
    [Test]
    public void LevelsAreKnownByName()
    {
        pictures.All.Keys.ShouldBe(Enum.GetValues<Detail>(), true);

        foreach ((Detail detail, GraphicsLevels levels) in pictures.All)
        {
            pictures.Name(levels with { }).ShouldBe(detail);
        }

        pictures.Name(pictures.All[Detail.High] with { RenderScale = 50 }).ShouldBeNull();
    }

    /// <summary>The levels reach the viewport, the sky and the sun, and others can be held in their place for a while.</summary>
    [Test]
    public void LevelsReachThePicture()
    {
        Graphics graphics = backstage.Graphics;
        SubViewport screen = new();
        TestScene.AddChild(screen);
        Godot.Environment sky = new();
        DirectionalLight3D sun = new();

        Settings.Graphics = pictures.All[Detail.Low];
        int revision = graphics.Revision;
        graphics.Apply(screen);
        graphics.Dress(sky);
        graphics.Dress(sun, 100, DirectionalLight3D.ShadowMode.Parallel4Splits);
        graphics.Revision.ShouldBeGreaterThan(revision);
        screen.Scaling3DScale.ShouldBe(0.75f);
        screen.Msaa3D.ShouldBe(Viewport.Msaa.Disabled);
        screen.ScreenSpaceAA.ShouldBe(Viewport.ScreenSpaceAAEnum.Smaa);
        sky.SsaoEnabled.ShouldBeFalse();
        sun.DirectionalShadowMaxDistance.ShouldBe(65, 0.01f);
        sun.DirectionalShadowMode.ShouldBe(DirectionalLight3D.ShadowMode.Parallel2Splits);
        float near = graphics.SceneryReach;

        graphics.Hold(pictures.All[Detail.Ultra]);
        graphics.Apply(screen);
        graphics.Dress(sky);
        graphics.Dress(sun, 100, DirectionalLight3D.ShadowMode.Parallel2Splits);
        screen.Scaling3DScale.ShouldBe(1.5f);
        screen.Msaa3D.ShouldBe(Viewport.Msaa.Msaa4X);
        sky.SsaoEnabled.ShouldBeTrue();
        sun.DirectionalShadowMaxDistance.ShouldBe(180, 0.01f);
        sun.DirectionalShadowMode.ShouldBe(DirectionalLight3D.ShadowMode.Parallel4Splits);
        graphics.SceneryReach.ShouldBeGreaterThan(near);
        graphics.Drift.ShouldBe(1);

        graphics.Hold(null);
        graphics.Levels.ShouldBe(pictures.All[Detail.Low]);
        Settings.Graphics = pictures.All[Detail.High];
        graphics.Apply(screen);
        sun.Free();
        screen.Free();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>An action that is put on another key leaves the one it was on, is named after the new one and is found there again when the text is read back.</summary>
    [Test]
    public void AKeyIsChanged()
    {
        Keys.Overrides.ShouldBeEmpty();
        Keys.Rebind(Keys.Jump, new InputEventKey { PhysicalKeycode = Key.K });

        InputMap.ActionHasEvent(Keys.Jump, new InputEventKey { PhysicalKeycode = Key.K }).ShouldBeTrue();
        InputMap.ActionHasEvent(Keys.Jump, new InputEventKey { PhysicalKeycode = Key.Space }).ShouldBeFalse();
        InputMap.ActionHasEvent(Keys.Jump, new InputEventJoypadButton { ButtonIndex = JoyButton.B }).ShouldBeTrue("the gamepad keeps its button");
        Keys.Label(Keys.Jump, false).ShouldBe("K");
        Keys.Name("jump").ShouldBe("K");
        Keys.Help.ShouldContain(line => line.Keys == "K" && line.Pad == "B");

        InputBindings read = new() { Overrides = Keys.Overrides };
        read.Label(read.Jump, false).ShouldBe("K");
        read.Overrides.ShouldBe(Keys.Overrides);
    }

    /// <summary>Whatever else was on the key loses it, and takes over what the action had when nothing is left to it.</summary>
    [Test]
    public void KeysAreSwappedRatherThanShared()
    {
        Keys.Rebind(Keys.Reaction, new InputEventKey { PhysicalKeycode = Key.J });
        Keys.Label(Keys.Attack, false).ShouldBe("Left mouse", "attack has another left");

        Keys.Overrides = "";
        Keys.Rebind(Keys.Jump, new InputEventKey { PhysicalKeycode = Key.E });
        Keys.Label(Keys.Reaction, false).ShouldBe("Space");

        Keys.Overrides = "";
        Keys.Rebind(Keys.Jump, new InputEventJoypadButton { ButtonIndex = JoyButton.Y });
        Keys.Label(Keys.Reaction, true).ShouldBe("B");
        InputMap.ActionHasEvent(Keys.Reaction, new InputEventJoypadButton { ButtonIndex = JoyButton.B }).ShouldBeTrue();
    }

    /// <summary>An action that is on nothing has nothing to hand over, and cannot leave another without its only key.</summary>
    [Test]
    public void NoActionIsLeftWithoutAKey()
    {
        InputEventJoypadButton button = new() { ButtonIndex = JoyButton.Y };
        StringName bare = Keys.Rebindables.First(rebindable => rebindable.HasPad && Keys.Label(rebindable.Action, true) == "none").Action;
        Keys.Rebind(bare, button).ShouldBeFalse();
        Keys.Label(bare, true).ShouldBe("none");
        Keys.Label(Keys.Reaction, true).ShouldBe("Y");
        Keys.Overrides.ShouldBeEmpty();
    }

    /// <summary>A trigger can be bound, a stick keeps steering, and what the menus and the game itself need cannot be taken.</summary>
    [Test]
    public void SomeInputsAreFixed()
    {
        foreach (InputEvent kept in new InputEvent[] { new InputEventKey { PhysicalKeycode = Key.Escape }, new InputEventKey { PhysicalKeycode = Key.Enter }, new InputEventKey { PhysicalKeycode = Key.F3 }, new InputEventJoypadButton { ButtonIndex = JoyButton.Start }, new InputEventJoypadButton { ButtonIndex = JoyButton.Back }, new InputEventJoypadMotion { Axis = JoyAxis.LeftX, AxisValue = 1 } })
        {
            Keys.CanBind(kept).ShouldBeFalse(kept.AsText());
            Keys.Rebind(Keys.Jump, kept);
        }

        Keys.Overrides.ShouldBeEmpty();
        Keys.Rebind(Keys.Guard, new InputEventJoypadMotion { Axis = JoyAxis.TriggerLeft, AxisValue = 0.9f });
        Keys.Label(Keys.Guard, true).ShouldBe("Left trigger");
        Keys.Rebind(Keys.MoveForward, new InputEventKey { PhysicalKeycode = Key.T });
        InputMap.ActionHasEvent(Keys.MoveForward, new InputEventJoypadMotion { Axis = JoyAxis.LeftY, AxisValue = -1 }).ShouldBeTrue();
        Keys.Name("move").ShouldBe("T A S D");

        Keys.Overrides = "nonsense;jump/b=zz;jump/q=k1;move_left/p=p1;gone/b=k75";
        Keys.Label(Keys.Guard, false).ShouldBe("Right mouse");
        Keys.Label(Keys.MoveLeft, false).ShouldBe("A");
        Keys.DeadZone = 0.4f;
        InputMap.ActionGetDeadzone(Keys.MoveLeft).ShouldBe(0.4f, 0.001f);
    }

    /// <summary>Every page of the panel is built, what is changed on it is taken over and written, and a level picked as a whole shows on every row.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThePanelSetsEverything()
    {
        watch.Found.Clear();
        SoundStage sounds = new(backstage.Bank, backstage.Tunes, Settings);
        SettingsPanel panel = new(backstage.Ui, Keys, Settings, sounds, backstage.Graphics) { Theme = backstage.Ui.Theme };
        TestScene.AddChild(sounds);
        TestScene.AddChild(panel);

        foreach (SettingsTab tab in Enum.GetValues<SettingsTab>())
        {
            panel.Open(tab);
            await driver.Frames(3);
        }

        panel.Open(SettingsTab.Gameplay);
        Named<HSlider>(panel, "CameraShake").Value = 0.5;
        Settings.CameraShake.ShouldBe(0.5f, 0.001f);
        Pick(panel, "TextPace", (int)TextPace.Instant);
        Settings.TextPace.ShouldBe(TextPace.Instant);
        Named<CheckButton>(panel, "HasHints").ButtonPressed = false;
        Settings.HasHints.ShouldBeFalse();

        panel.Open(SettingsTab.Video);
        Pick(panel, "Quality", (int)Detail.Low);
        Settings.Graphics.ShouldBe(pictures.All[Detail.Low]);
        Named<OptionButton>(panel, "Shadows").Selected.ShouldBe((int)Detail.Low);
        Pick(panel, "Shadows", (int)Detail.Ultra);
        Settings.Graphics.Shadows.ShouldBe(Detail.Ultra);
        Named<OptionButton>(panel, "Quality").Selected.ShouldBe(Enum.GetValues<Detail>().Length, "it is mixed by hand now");
        Named<HSlider>(panel, "FieldOfView").Value = 66;
        Settings.FieldOfView.ShouldBe(66);
        driver.Press(panel, "Restore this page");
        Settings.Graphics.ShouldBe(pictures.All[Detail.High]);
        Settings.FieldOfView.ShouldBe(54);
        Settings.CameraShake.ShouldBe(0.5f, 0.001f, "another page is left as it is");

        panel.Open(SettingsTab.Sound);
        Named<HSlider>(panel, "Voices").Value = 0.25;
        Settings.Voices.ShouldBe(0.25f, 0.001f);
        AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex("Voices")).ShouldBe(Mathf.LinearToDb(0.25f), 0.01f);

        int saves = Settings.Saves;
        panel.Visible = false;
        Settings.Saves.ShouldBeGreaterThan(saves);
        panel.Free();
        sounds.Hush();
        await driver.Wait(0.2);
        sounds.Free();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A button on the controls page waits for a key, takes the next one, and is let off by escape.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AKeyIsAskedFor()
    {
        watch.Found.Clear();
        SoundStage sounds = new(backstage.Bank, backstage.Tunes, Settings);
        SettingsPanel panel = new(backstage.Ui, Keys, Settings, sounds, backstage.Graphics) { Theme = backstage.Ui.Theme };
        TestScene.AddChild(sounds);
        TestScene.AddChild(panel);
        panel.Open(SettingsTab.Controls);
        await driver.Frames(2);
        Button jump = Named<Button>(panel, "jump_key");
        jump.Text.ShouldBe("Space");

        jump.EmitSignal(BaseButton.SignalName.Pressed);
        panel.IsCapturing.ShouldBeTrue();
        await driver.Tap(Key.Escape);
        panel.IsCapturing.ShouldBeFalse();
        jump.Text.ShouldBe("Space");

        jump.EmitSignal(BaseButton.SignalName.Pressed);
        await driver.Tap(JoyButton.Y);
        panel.IsCapturing.ShouldBeTrue("a gamepad is no key");
        await driver.Tap(Key.E);
        panel.IsCapturing.ShouldBeFalse();
        jump.Text.ShouldBe("E");
        Named<Button>(panel, "reaction_key").Text.ShouldBe("Space");
        Settings.Bindings.ShouldBe(Keys.Overrides);

        Button pad = Named<Button>(panel, "jump_pad");
        pad.EmitSignal(BaseButton.SignalName.Pressed);
        await driver.Tap(JoyButton.LeftStick);
        pad.Text.ShouldBe("Left stick press");

        driver.Press(panel, "Restore this page");
        Named<Button>(panel, "jump_key").Text.ShouldBe("Space");
        Settings.Bindings.ShouldBeEmpty();
        panel.Free();
        sounds.Hush();
        await driver.Wait(0.2);
        sounds.Free();
        watch.Found.ShouldBeEmpty();
    }

    private T Named<T>(Node screen, string name)
        where T : Control
        => driver.Below(screen).OfType<T>().Single(control => control.Name == name);

    private void Pick(Node screen, string name, int index)
    {
        OptionButton pick = Named<OptionButton>(screen, name);
        pick.Selected = index;
        pick.EmitSignal(OptionButton.SignalName.ItemSelected, index);
    }
}
#endif
