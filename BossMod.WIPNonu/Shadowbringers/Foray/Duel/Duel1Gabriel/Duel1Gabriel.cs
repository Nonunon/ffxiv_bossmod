namespace BossMod.Shadowbringers.Foray.Duel.Duel1Gabriel;

public enum OID : uint
{
    Boss = 0x2DB7, // R4.0
    Deathwall = 0x1EB02D, // R0.5
    DeathwallHelper = 0x2EE8, // R0.5
    MagitekCannonVoidzone = 0x1EB054, // R0.5
    MagitekMissile = 0x2DB8, // R1.3
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 21329, // Boss->player, no cast, single-target
    Teleport = 20112, // Boss->location, no cast, single-target
    ElectricEntrapment = 20868, // DeathwallHelper->self, no cast, range 15-20 donut

    MagitekCannon = 20108, // Boss->self, 2.0s cast, single-target
    MagitekCannonFirst = 20109, // Boss->location, 2.0s cast, range 3 circle
    MagitekCannonRest = 20110, // Boss->location, 2.0s cast, range 3 circle
    DynamicSensoryJammer = 21396, // Boss->self, 3.0s cast, range 40 circle, apply extreme caution
    MissileLauncherVisual1 = 20114, // Boss->self, no cast, single-target
    MissileLauncherVisual2 = 21479, // Boss->self, no cast, single-target
    MissileLauncher = 20115, // Helper->location, 3.0s cast, range 4 circle

    IntegratedScanner = 20113, // Boss->self, 4.0s cast, single-target

    EnhancedMobility = 20111, // Boss->player, 4.0s cast, single-target, knockback 12, away from source
    Burst = 21480, // Helper->location, 5.5s cast, range 4 circle
    BigBurst = 21481, // Helper->location, no cast, range 60 circle, tower fail

    CruiseMissile = 20116, // Boss->self, 2.0s cast, single-target
    InfraredHomingMissilePrey = 21397, // Boss->self, no cast, range 40 circle, apply prey, damage fall of aoe, optimal around 15
    InfraredHomingMissile = 21398, // Helper->location, 6.0s cast, range 60 circle
    MissileActivation = 10758, // MagitekMissile->self, no cast, single-target

    AreaBombardment = 21482 // Boss->self, 5.0s cast, single-target, enrage sequence start
}

public enum SID : uint
{
    ExtremeCaution = 1269, // Boss->player, extra=0x0
    Prey = 1253, // Boss->player, extra=0x0
    FullyAnalyzed = 2357, // none->player, extra=0x0
    LeftUnseen = 1708, // none->player, extra=0x58
    BackUnseen = 1709, // none->player, extra=0x56
    RightUnseen = 1707 // none->player, extra=0x57
}

public enum IconID : uint
{
    MagitekCannon = 197 // player->self
}

class Burst(BossModule module) : Components.CastTowers(module, AID.Burst, 4f);

// TODO: EnhancedMobility (BMR GenericKnockback) not ported

class EnhancedMobilityFullyAnalyzedHint(BossModule module) : Components.CastHint(module, AID.EnhancedMobility, "Use manawall or tank invuln to survive!");
// TODO: EnhancedMobilityWeakpoint (BMR CastWeakpoint) not ported

// TODO: MagitekCannonVoidzone (BMR VoidzoneAtCastTargetGroup) not ported

// TODO: MagitekCannonChase (BMR StandardChasingAOEs) not ported

class Duel1GabrielStates : StateMachineBuilder
{
    public Duel1GabrielStates(BossModule module) : base(module)
    {
        DeathPhase(0u, SinglePhase);
    }

    private void SinglePhase(uint id) // boss skips mechanics that are player targeted while reraiser is in action... can cause bugs in timeline
    {
        MagitekCannon(id, 8.2f);
        DynamicSensoryJammer(id + 0x10000u, 8.9f);
        EnhancedMobility(id + 0x20000u, 5.4f);
        MagitekCannon(id + 0x30000u, 9.2f);
        IntegratedScannerEnhancedMobility2x(id + 0x40000u, 5.3f);
        CruiseMissile(id + 0x50000u, 12.8f);
        DynamicSensoryJammer(id + 0x60000u, 0.7f);
        IntegratedScannerEnhancedMobilityFullyAnalyzed(id + 0x70000u, 11.1f);
        MagitekCannon(id + 0x80000u, 10f);
        IntegratedScannerEnhancedMobility3x(id + 0x90000u, 5.3f);
        CruiseMissile(id + 0xA0000u, 12.8f);
        DynamicSensoryJammer(id + 0xB0000u, 0.7f);
        MagitekCannon(id + 0xC0000u, 7.1f);
        IntegratedScannerEnhancedMobility3x(id + 0xD0000u, 5.3f);
        CruiseMissile(id + 0xE0000u, 12.8f);
        DynamicSensoryJammer(id + 0xF0000u, 0.7f);
        MagitekCannon(id + 0x100000u, 7.1f);
        IntegratedScannerEnhancedMobility3x(id + 0x110000u, 5.3f);
        CruiseMissile(id + 0x120000u, 12.8f);
        DynamicSensoryJammer(id + 0x130000u, 0.7f);
        MagitekCannon(id + 0x140000u, 7.1f);
        IntegratedScannerEnhancedMobility3x(id + 0x150000u, 5.3f);
        CruiseMissile(id + 0x160000u, 12.8f);
        SimpleState(id + 0x170000u, 2.3f, "Enrage");
    }

    private void DynamicSensoryJammer(uint id, float delay)
    {
        ComponentCondition<DynamicSensoryJammer>(id, delay, static comp => comp.PlayerStates[0].Requirement != Components.StayMove.Requirement.None, "Extreme caution starts")
            .ActivateOnEnter<MissileLauncher>()
            .ActivateOnEnter<DynamicSensoryJammer>();
        ComponentCondition<DynamicSensoryJammer>(id + 0x10u, 5f, static comp => comp.PlayerStates[0].Requirement == Components.StayMove.Requirement.None, "Extreme caution resolves")
            .DeactivateOnExit<DynamicSensoryJammer>();
        ComponentCondition<MissileLauncher>(id + 0x20u, 2.1f, static comp => comp.NumCasts != 0, "Circle AOEs")
            .DeactivateOnExit<MissileLauncher>();
    }

    private void EnhancedMobility(uint id, float delay)
    {
        Timeout(id, delay, "Knockback");
    }

    private void IntegratedScannerEnhancedMobility2x(uint id, float delay)
    {
        Cast(id, AID.IntegratedScanner, delay, 4f, "Apply weakspot");
        Timeout(id + 0x10u, 12.1f, "Knockback 1")
            .ActivateOnEnter<Burst>();
        ComponentCondition<Burst>(id + 0x20u, 1.3f, static comp => comp.NumCasts != default, "Tower 1");
        Timeout(id + 0x30u, 5.1f, "Knockback 2");
        ComponentCondition<Burst>(id + 0x40u, 1.3f, static comp => comp.NumCasts == 2, "Tower 2")
            .DeactivateOnExit<Burst>();
    }

    private void IntegratedScannerEnhancedMobility3x(uint id, float delay)
    {
        Cast(id, AID.IntegratedScanner, delay, 4f, "Apply weakspot");
        Timeout(id + 0x10u, 12.1f, "Knockback 1")
            .ActivateOnEnter<Burst>();
        ComponentCondition<Burst>(id + 0x20u, 1.3f, static comp => comp.NumCasts != default, "Tower 1");
        Timeout(id + 0x30u, 5.1f, "Knockback 2");
        ComponentCondition<Burst>(id + 0x40u, 1.3f, static comp => comp.NumCasts == 2, "Tower 2");
        Timeout(id + 0x50u, 5.1f, "Knockback 3");
        ComponentCondition<Burst>(id + 0x60u, 1.3f, static comp => comp.NumCasts == 3, "Tower 3")
            .DeactivateOnExit<Burst>();
    }

    private void IntegratedScannerEnhancedMobilityFullyAnalyzed(uint id, float delay)
    {
        Cast(id, AID.IntegratedScanner, delay, 4f, "Apply impossible weakspot");
        Timeout(id + 0x10u, 12.1f, "Knockback")
            .ActivateOnEnter<Burst>()
            .ActivateOnEnter<EnhancedMobilityFullyAnalyzedHint>();
        ComponentCondition<Burst>(id + 0x20u, 1.3f, static comp => comp.NumCasts != default, "Tower 1")
            .DeactivateOnExit<Burst>()
            .DeactivateOnExit<EnhancedMobilityFullyAnalyzedHint>();
    }

    private void MagitekCannon(uint id, float delay)
    {
        Cast(id, AID.MagitekCannon, delay, 2f, "Baited voidzones");
        for (var i = 1u; i <= 5; ++i)
        {
            var offset = id + (i - 1u) * 0x10u;
            var desc = $"Baited voidzone {i}";
            Timeout(offset, i == 1u ? 7.1f : 3.3f, desc);
        }
    }

    private void CruiseMissile(uint id, float delay)
    {
        Timeout(id, delay, "Prey + missiles");
        ComponentCondition<InfraredHomingMissile>(id + 0x10u, 4.3f, static comp => comp.Casters.Count != 0, "Proximity AOE appears")
            .ActivateOnEnter<InfraredHomingMissile>();
        ComponentCondition<InfraredHomingMissile>(id + 0x20u, 6f, static comp => comp.NumCasts == 1, "Proximity AOE resolves")
            .DeactivateOnExit<InfraredHomingMissile>();
    }
}

// TODO: MagitekMissile (BMR Voidzone) not ported

class MissileLauncher(BossModule module) : Components.StandardAOEs(module, AID.MissileLauncher, 4f);

class InfraredHomingMissile(BossModule module) : Components.StandardAOEs(module, AID.InfraredHomingMissile, 15f);
// TODO: InfraredHomingMissileBait (BMR GenericBaitAway) not ported

class DynamicSensoryJammer(BossModule module) : Components.StayMove(module, 3f)
{
    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.ExtremeCaution && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0)
            PlayerStates[slot] = new(Requirement.Stay, status.ExpireAt);
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.ExtremeCaution && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0)
            PlayerStates[slot] = default;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 735, NameID = 4, Incomplete = true)]
public class Duel1Gabriel(ModuleInit init) : BossModule(init, new WPos(631f, 687f), new ArenaBoundsCircle(15f))
{
    protected override bool CheckPull() => base.CheckPull() && Raid.Player()!.Position.InCircle(Arena.Center, 15f);
}
