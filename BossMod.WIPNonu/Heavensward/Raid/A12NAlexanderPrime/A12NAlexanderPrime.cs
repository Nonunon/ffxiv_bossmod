namespace BossMod.Heavensward.Raid.A12NAlexanderPrime;

public enum OID : uint
{
    Boss = 0x180E, // R8.000, x1
    AlexanderPrime = 0x17C1, // R8.000, x1
    Actor17C2 = 0x17C2, // R0.750, x8
    Actor17F6 = 0x17F6, // R0.750, x1
    Actor17F7 = 0x17F7, // R0.750, x1
    Actor17F8 = 0x17F8, // R1.000, x1
    ArrhidaeussLanner = 0x180F, // R1.275, x6
    TheGeneralsMight = 0x1810, // R2.040, x2
    TheGeneralsWing = 0x1811, // R1.700, x4
    ArrhidaeussLanner1 = 0x1812, // R1.275, x8
    Helper = 0x1813, // R0.500, x57, Helper type
    Exit = 0x1E850B, // R0.500, x2, EventObj type
    Actor1EA1AC = 0x1EA1AC, // R0.500, x6, EventObj type
    Actor1EA1CB = 0x1EA1CB, // R0.500, x21, EventObj type
    Actor1EA1EE = 0x1EA1EE, // R0.500, x4, EventObj type
}

public enum AID : uint
{
    AutoAttack = 872, // ArrhidaeussLanner/TheGeneralsMight->player, no cast, single-target
    AutoAttack1 = 6499, // ArrhidaeussLanner1->player, no cast, single-target
    Chronofoil = 6650, // Boss->self, 3.0s cast, single-target
    Timegate = 6659, // Boss->self, 4.0s cast, single-target
    SummonAlexander = 6666, // Boss->self, 3.0s cast, single-target
    DivineJudgment = 6680, // Helper->location, no cast, range 80 circle
    AutoAttack2 = 6882, // Boss->player, no cast, single-target
    DivineSpear = 6883, // Boss->self, no cast, range 17+R ?-degree cone
    PunishingHeat = 6884, // Boss->player, 4.0s cast, range 5 circle
    Sacrament = 6885, // Boss->self, 5.0s cast, single-target
    Sacrament1 = 6886, // Helper->self, no cast, range 60+R width 16 rect
    MegaHoly = 6887, // Boss->self, 4.0s cast, range 80+R circle
    BlazingScourge = 6888, // Boss->self, 3.0s cast, single-target
    BlazingScourge1 = 6889, // Helper->players, no cast, range 4 circle
    GravitationalAnomaly = 6890, // Boss->self, 3.0s cast, single-target
    GravitationalAnomaly1 = 6891, // Helper->location, 5.0s cast, range 8 circle
    Smash = 6892, // TheGeneralsMight->player, no cast, single-target
    AlmostHoly = 6893, // TheGeneralsWing->self, 3.0s cast, range 80+R circle
    DivineJudgment1 = 6895, // Helper->self, no cast, range 80+R circle
    TemporalStasis = 6896, // Boss->self, 5.0s cast, single-target
    PlaintOfSeverity = 6897, // Helper->player, no cast, single-target
    PlaintOfSolidarity = 6898, // Helper->players, no cast, range 4 circle
    Communion = 6908, // Helper->players, no cast, range 4 circle
}

public enum IconID : uint
{
    Icon16 = 16, // player
    Icon30 = 30, // player
    Icon62 = 62, // player
}

public enum TetherID : uint
{
    Tether54 = 54, // Helper->player
}

class MegaHoly(BossModule module) : Components.RaidwideCast(module, AID.MegaHoly);
class GravitationalAnomaly1(BossModule module) : Components.StandardAOEs(module, AID.GravitationalAnomaly1, 8);
class AlmostHoly(BossModule module) : Components.RaidwideCast(module, AID.AlmostHoly);

class BlazingScourge1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon30, AID.BlazingScourge1, 4, 5.3f);
class PlaintOfSolidarityStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.PlaintOfSolidarity, 4, 9.1f);
// TODO: Icon16 -> PlaintOfSolidarity (cast type 2, range 4): 6/32 marks, 9.1s later, 5 hit, 4 marked at once

class CommunionSpread(BossModule module) : Components.UniformStackSpread(module, 0, 4, alwaysShowSpreads: true)
{
    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Tether54 && WorldState.Actors.Find(tether.Target) is var target && target != null)
            AddSpread(target, WorldState.FutureTime(5.1f));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Tether54)
        {
            var id = tether.Target;
            Spreads.RemoveAll(sp => sp.Target.InstanceID == id);
        }
    }

    public override void Update()
    {
        Spreads.RemoveAll(sp => sp.Activation.AddSeconds(1) < WorldState.CurrentTime);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Communion)
            Spreads.RemoveAll(sp => spell.Targets.Any(t => t.ID == sp.Target.InstanceID));
    }
}

class PunishingHeat(BossModule module) : Components.SpreadFromCastTargets(module, AID.PunishingHeat, 5);

class ArrhidaeussLannerAdds(BossModule module) : Components.Adds(module, (uint)OID.ArrhidaeussLanner);
class TheGeneralsMightAdds(BossModule module) : Components.Adds(module, (uint)OID.TheGeneralsMight);
class TheGeneralsWingAdds(BossModule module) : Components.Adds(module, (uint)OID.TheGeneralsWing);
class ArrhidaeussLanner1Adds(BossModule module) : Components.Adds(module, (uint)OID.ArrhidaeussLanner1);

class A12NAlexanderPrimeStates : StateMachineBuilder
{
    public A12NAlexanderPrimeStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ArrhidaeussLannerAdds>()
            .ActivateOnEnter<TheGeneralsMightAdds>()
            .ActivateOnEnter<TheGeneralsWingAdds>()
            .ActivateOnEnter<ArrhidaeussLanner1Adds>()
            .ActivateOnEnter<PunishingHeat>()
            .ActivateOnEnter<CommunionSpread>()
            .ActivateOnEnter<BlazingScourge1Spread>()
            .ActivateOnEnter<PlaintOfSolidarityStack>()
            .ActivateOnEnter<MegaHoly>()
            .ActivateOnEnter<GravitationalAnomaly1>()
            .ActivateOnEnter<AlmostHoly>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 189, NameID = 5193, Incomplete = true)]
public class A12NAlexanderPrime(ModuleInit init) : BossModule(init, new(-0.2f, 2.0f), new ArenaBoundsCircle(26)); // TODO: arena from where players stood, not traced
