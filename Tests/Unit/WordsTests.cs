#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>Everything the story writes, says and shows with the camera is there, complete and in one manner.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class WordsTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly StoryWords words = new();
    private readonly GearWords gear = new();
    private readonly int longestLine = 150;

    /// <summary>Every part, task, title, hint and call of the story has its words, and only what stands for nothing has none.</summary>
    [Test]
    public void EverythingHasItsWords()
    {
        foreach (StoryBeat beat in Enum.GetValues<StoryBeat>())
        {
            Check(words.Beat(beat), 60, beat.ToString());
            Check(words.Recap(beat), longestLine, beat.ToString());
        }

        foreach (ObjectiveId id in Enum.GetValues<ObjectiveId>().Where(id => id != ObjectiveId.None))
        {
            Check(words.Objective(id), 60, id.ToString());
        }

        foreach (TitleId id in Enum.GetValues<TitleId>().Where(id => id != TitleId.None))
        {
            Check(words.Title(id).Head, 40, id.ToString());
        }

        foreach (HintId id in Enum.GetValues<HintId>().Where(id => id != HintId.None))
        {
            (string head, string text) = words.Hint(id);
            Check(head, 40, id.ToString());
            Check(text, 220, id.ToString());
            text.Count(letter => letter == '{').ShouldBe(text.Count(letter => letter == '}'), id.ToString());
        }

        foreach (SceneId scene in new[] { SceneId.Town, SceneId.FoldedPlanks, SceneId.DryMere, SceneId.LongRise, SceneId.Train })
        {
            Check(words.Place(scene), 30, scene.ToString());
        }

        for (int hour = 0; hour < 24; hour++)
        {
            Check(words.Hour(hour), 12, hour.ToString(CultureInfo.InvariantCulture));
        }

        words.Days.Select(day => day.From).ShouldBeInOrder();
        words.Days[0].From.ShouldBe(default);
        words.Lessons.Select(entry => entry.Lesson).ShouldBeUnique();

        words.Train(0).ShouldBeEmpty();
        words.Train(1).ShouldNotBeEmpty();
        words.Train(99).ShouldBeEmpty();

        foreach (BarkId id in Enum.GetValues<BarkId>().Where(id => id != BarkId.None))
        {
            Check(words.Bark(id), 90, id.ToString());
        }
    }

    /// <summary>The buttons named in the hints are ones the game has.</summary>
    [Test]
    public void HintsNameRealButtons()
    {
        InputBindings keys = new();
        keys.Install();

        foreach (HintId id in Enum.GetValues<HintId>().Where(id => id != HintId.None))
        {
            foreach (string part in words.Hint(id).Text.Split('{').Skip(1))
            {
                string name = part[..part.IndexOf('}', StringComparison.Ordinal)];
                keys.Name(name).ShouldNotBeNullOrEmpty($"{id} {name}");
            }
        }
    }

    /// <summary>Every charm, skill, dress and find is named and told of.</summary>
    [Test]
    public void EverythingFoundIsTold()
    {
        foreach (CharmId id in Enum.GetValues<CharmId>().Where(id => id != CharmId.None))
        {
            Check(gear.Charm(id).Name, 30, id.ToString());
            Check(gear.Charm(id).Text, longestLine, id.ToString());
        }

        foreach (SkillId id in Enum.GetValues<SkillId>().Where(id => id != SkillId.None))
        {
            Check(gear.Skill(id).Name, 30, id.ToString());
            Check(gear.Skill(id).Text, longestLine, id.ToString());
        }

        foreach (Dress id in Enum.GetValues<Dress>())
        {
            Check(gear.Clothes(id).Name, 30, id.ToString());
            Check(gear.Clothes(id).Text, longestLine, id.ToString());
        }

        foreach (Kit find in Enum.GetValues<Kit>().Where(find => find is not (Kit.None or Kit.All)))
        {
            Check(gear.Find(find), 40, find.ToString());
        }

        foreach (Kit keepsake in new[] { Kit.Top, Kit.OarBlade, Kit.Doll })
        {
            Check(gear.Keepsake(keepsake), longestLine, keepsake.ToString());
        }

        Check(gear.Bread.Text, longestLine, gear.Bread.Name);
        Check(gear.Jam.Text, longestLine, gear.Jam.Name);

        foreach (WeaponDefinition weapon in content.Weapons.All.Where(weapon => weapon.Id > WeaponId.Bare))
        {
            Check(weapon.Text, longestLine, weapon.Name);
        }
    }

    /// <summary>Every talk has lines short enough to be read, by somebody who is in the book, and as many answers as fit.</summary>
    [Test]
    public void EveryTalkCanBeHeard()
    {
        content.Talks.All.Keys.ShouldBe(Enum.GetValues<TalkId>().Where(id => id != TalkId.None), true);
        content.Talks.Find(TalkId.None).ShouldBeNull();
        content.Talks.Find((TalkId)9999).ShouldBeNull();
        FolkBook folk = new(new Wardrobe());

        foreach ((TalkId id, TalkDefinition talk) in content.Talks.All)
        {
            string name = id.ToString();
            talk.Lines.ShouldNotBeEmpty(name);
            talk.Choices.Count.ShouldBeLessThanOrEqualTo(7, name);

            foreach (TalkLine line in talk.Lines.Concat(talk.Choices.Select(choice => choice.Reply).OfType<TalkLine>()))
            {
                Check(line.Text, longestLine, name);

                if (line.Who is { } who)
                {
                    folk[who].Name.ShouldNotBeNullOrEmpty(name);
                }
            }

            foreach (TalkChoice choice in talk.Choices)
            {
                Check(choice.Text, 60, name);
            }
        }
    }

    /// <summary>Every shot of the camera lasts a while, moves without a jump in its order and looks somewhere.</summary>
    [Test]
    public void EveryShotRuns()
    {
        foreach ((ShotId id, ShotCourse shot) in content.Shots.All)
        {
            string name = id.ToString();
            shot.Length.ShouldBeInRange(SimTime.Ticks(1), SimTime.Ticks(30), name);
            shot.Reveal.ShouldBeLessThan(shot.Length, name);

            for (int tick = 0; tick <= shot.Length; tick += 10)
            {
                ShotKey key = shot.At(tick);
                key.Eye.IsFinite().ShouldBeTrue(name);
                key.Eye.DistanceTo(key.Look).ShouldBeGreaterThan(0.2f, name);
                key.Angle.ShouldBeInRange(15, 90, name);
            }
        }

        content.Shots.All.Keys.ShouldBe(Enum.GetValues<ShotId>().Where(id => id != ShotId.None), true);
    }

    private void Check(string text, int most, string name)
    {
        text.ShouldNotBeNullOrWhiteSpace(name);
        text.Length.ShouldBeLessThanOrEqualTo(most, $"{name}: {text}");
        text.ShouldBe(text.Trim(), name);
        text.ShouldNotContain("\u2014", Case.Sensitive, name);
        text.ShouldNotContain("  ", Case.Sensitive, name);
        text.ShouldNotContain("--", Case.Sensitive, name);
    }
}
#endif
