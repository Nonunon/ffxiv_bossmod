namespace BossMod.Shadowbringers.Dungeon.D07Twinning.D073TheTycoon;

public enum OID : uint
{
    Boss = 0x2805, // R7.2
    Lasers = 0x1EAC39, // R0.5
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 15869, // Boss->player, no cast, single-target

    MagitekCrossray = 15864, // Boss->self, 5.0s cast, single-target
    TemporalParadoxVisual = 15862, // Helper->self, no cast, range 10 width 8 rect, explodes when entering rect
    TemporalParadox = 15863, // Helper->player, no cast, range 40 circle
    MagitekRay = 15859, // Helper->self, no cast, range 40 width 8 rect
    TemporalFlow = 15861, // Boss->self, no cast, single-target

    DefensiveArray = 15858, // Boss->self, 5.0s cast, single-target
    ArtificialGravity = 15865, // Boss->self, 1.0s cast, single-target
    HighGravity = 15866, // Helper->location, 6.0s cast, range 1 circle, expanding AOE, max size 8
    RailCannon = 15867, // Boss->player, 3.0s cast, single-target
    Magicrystal = 15884, // Boss->self, 1.0s cast, single-target
    ShatteredCrystal = 17306, // Helper->player, 6.0s cast, range 5 circle, spread
    HighTensionDischarger = 15868, // Boss->self, 3.0s cast, range 40 circle
}

class HighTensionDischarger(BossModule module) : Components.RaidwideCast(module, AID.HighTensionDischarger);
class RailCannon(BossModule module) : Components.SingleTargetCast(module, AID.RailCannon);
class HighGravity(BossModule module) : Components.StandardAOEs(module, AID.HighGravity, 8f);
class ShatteredCrystal(BossModule module) : Components.SpreadFromCastTargets(module, AID.ShatteredCrystal, 5f);

// TODO: TemporalParadoxMagitekRay (BMR GenericAOEs) not ported

class D073TheTycoonStates : StateMachineBuilder
{
    public D073TheTycoonStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HighTensionDischarger>()
            .ActivateOnEnter<RailCannon>()
            .ActivateOnEnter<HighGravity>()
            .ActivateOnEnter<ShatteredCrystal>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 655, NameID = 8167, Incomplete = true)]
public class D073TheTycoon(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos ArenaCenter = new(default, -329f);
    private static readonly ArenaBounds arena = new ArenaBoundsCircle(19.5f * MathF.Cos(MathF.PI / 36));
}
