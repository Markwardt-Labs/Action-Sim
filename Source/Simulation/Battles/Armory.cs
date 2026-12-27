namespace Markwardt.LingeringSky;

/// <summary>
/// Fits heroes out for battle. They bring what they own and have learned in the story, but nobody is tougher or strikes harder for
/// it: health is the same for all, charms stay in the pack, and every weapon is worth as much as the blade that everyone has.
/// </summary>
internal sealed class Armory(World world)
{
    /// <summary>Hands a hero what it brings.</summary>
    /// <param name="state">The hero, which is changed in place.</param>
    /// <param name="hero">What it brings, off the network.</param>
    public void Equip(PlayerState state, HeroRecord hero)
    {
        HeroRecord own = hero.Sanitize();
        state.Kit = own.Kit | KitExtensions.KeepsakeOf(own.Skill);
        state.Weapon = own.Weapon == WeaponId.Bare ? WeaponId.Blade : own.Weapon;
        state.Skill = own.Skill;
        state.Dress = own.Dress;
        Fit(state);
    }

    /// <summary>Takes away what a hero may not use, and works out what it can do.</summary>
    /// <param name="state">The hero, which is changed in place.</param>
    public void Fit(PlayerState state)
    {
        state.Weapon = MayHold(state, state.Weapon) ? state.Weapon : WeaponId.Blade;
        state.Skill = MayLearn(state, state.Skill) ? state.Skill : SkillId.None;
        state.MaxHealth = Tuning.MaxHealth;
        state.Health = Math.Min(state.Health, state.MaxHealth);
        state.Talents = Talents.Battle | state.Skill switch
        {
            SkillId.Roll => Talents.Roll,
            SkillId.Riposte => Talents.Riposte,
            SkillId.SpringUp => Talents.SpringUp,
            _ => Talents.None
        };
    }

    /// <summary>Changes what a hero has in hand, has trained or wears.</summary>
    /// <param name="state">The hero, which is changed in place.</param>
    /// <param name="kind">What to change.</param>
    /// <param name="value">What to, off the network.</param>
    public void Change(PlayerState state, RequestKind kind, int value)
    {
        switch (kind)
        {
            case RequestKind.Hold when MayHold(state, (WeaponId)value) && state.Action == PlayerAction.Idle:
                state.Weapon = (WeaponId)value;
                state.ComboStep = 0;
                break;

            case RequestKind.Learn when MayLearn(state, (SkillId)value):
                state.Skill = (SkillId)value;
                break;

            case RequestKind.Dress when Enum.IsDefined((Dress)value) && state.Kit.Holds((Dress)value):
                state.Dress = (Dress)value;
                break;
        }

        Fit(state);
    }

    private bool MayHold(PlayerState state, WeaponId weapon)
        => weapon == WeaponId.Blade || (weapon != WeaponId.Bare && Enum.IsDefined(weapon) && (world.Match.IsOpen || state.Kit.Holds(weapon)));

    private bool MayLearn(PlayerState state, SkillId skill)
        => skill == SkillId.None || (Enum.IsDefined(skill) && (world.Match.IsOpen || state.Kit.Teaches(skill)));
}
