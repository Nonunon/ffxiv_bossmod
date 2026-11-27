namespace BossMod.Shadowbringers.Trial.T05RubyWeapon;

public enum OID : uint
{
    Boss = 0x2CDC, // R8.500, x1
    Helper = 0x233C, // R0.500, x9, Helper type
    Comet = 0x2CDE, // R1.920, x2
    RubyWeaponP2 = 0x2CDF, // R8.500, x1
    RavensImage = 0x2CE0, // R2.550, x1
    RavensImage1 = 0x2CE1, // R2.550, x1
    Comet1 = 0x2D9A, // R1.920, x2
    RavensImage2 = 0x2DAD, // R2.550, x3
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Actor1EA1A1 = 0x1EA1A1, // R2.000, x2, EventObj type
    Actor1EAF4C = 0x1EAF4C, // R0.500, x2, EventObj type
    Actor1EAF52 = 0x1EAF52, // R0.500, x3, EventObj type
}

public enum AID : uint
{
    AutoAttack = 871, // RavensImage/RavensImage1->player, no cast, single-target
    AutoAttack1 = 872, // Boss->player, no cast, single-target
    Flexiclaw = 19090, // Boss->self, 3.0s cast, single-target
    Ravensclaw = 19091, // Boss->self, 7.0s cast, range 8 circle
    SpikeOfFlame = 19092, // Helper->self, 0.5s cast, range 8 circle
    SpikeOfFlame1 = 19093, // Helper->self, 0.5s cast, range 6 circle
    Liquefaction = 19094, // Boss->self, 4.0s cast, single-target
    Undermine = 19095, // Boss->self, 4.0s cast, range 40 ???
    Retract = 19096, // Boss->self, 0.9s cast, single-target
    Helicoclaw = 19097, // Boss->self, 6.0s cast, single-target
    SpikeOfFlame2 = 19098, // Helper->self, 6.7s cast, range 6 circle
    Ability19099 = 19099, // Boss->location, no cast, single-target
    RubyDynamics = 19104, // Boss->self, 5.0s cast, range ?-40 donut
    Ravensflight = 19105, // Boss->self, 8.0s cast, single-target
    Ravensflight1 = 19106, // Boss->location, no cast, single-target
    Ravensflight2 = 19107, // Boss->location, no cast, single-target
    Ravensflight3 = 19108, // Boss->location, no cast, single-target
    Ravensflight4 = 19109, // Boss->location, no cast, single-target
    Ravensflight5 = 19110, // Boss->location, no cast, single-target
    Ravensflight6 = 19111, // Boss->location, no cast, single-target
    OptimizedUltima = 19112, // Boss->self, 4.0s cast, range 40 circle
    OptimizedUltima1 = 19113, // Boss->self, 15.0s cast, range 40 circle
    MeteorProject = 19114, // RubyWeaponP2->self, 3.0s cast, single-target
    MeteorProject1 = 19116, // RubyWeaponP2->self, 3.0s cast, single-target
    DalamudImpact = 19118, // Helper->self, no cast, range 40 circle
    DalamudImpact1 = 19119, // Helper->self, no cast, range 40 circle
    MagitekComet = 19120, // RubyWeaponP2->self, 3.0s cast, single-target
    MagitekMeteor = 19121, // RubyWeaponP2->self, 3.0s cast, single-target
    MagitekMeteor1 = 19122, // Helper->self, no cast, range 50 circle
    Burst = 19124, // Comet1->self, 1.5s cast, range 8 circle
    MarkIIMagitekComet = 19126, // RubyWeaponP2->self, 3.0s cast, single-target
    SunderPressure = 19127, // Comet->player, no cast, single-target
    Impact = 19128, // Comet->player, no cast, single-target
    Bradamante = 19131, // RubyWeaponP2->self, 4.0s cast, single-target
    Bradamante1 = 19132, // Helper->self, 5.0s cast, range 40 width 6 rect
    NegativePersonae = 19133, // RubyWeaponP2->self, 3.0s cast, single-target
    RubyClaw = 19135, // RavensImage/RavensImage1->player, 4.0s cast, single-target
    RubyClaw1 = 19136, // RavensImage/RavensImage1->player, no cast, single-target
    HomingLasers = 19138, // Boss->self, 4.0s cast, single-target
    HomingLasers1 = 19139, // Helper->players, 5.0s cast, range 6 circle
    HighPoweredHomingLasers = 19140, // Boss->self, 5.0s cast, single-target
    HighPoweredHomingLasers1 = 19141, // Helper->players, 5.5s cast, range 6 circle
    RubyRay = 19142, // Boss->self, 5.0s cast, range 40 width 17 rect
    Stamp = 19143, // Boss->player, 5.0s cast, single-target
    Outrage = 19144, // RubyWeaponP2->self, 7.0s cast, range 40 circle
    SpikeOfFlame3 = 19246, // Helper->self, 1.2s cast, range 6 circle
    Ability19405 = 19405, // Boss->self, no cast, single-target
    Ravensflight7 = 19489, // Boss->location, no cast, single-target
    Ravensflight8 = 19498, // Boss->location, no cast, single-target
    AutoAttack2 = 19702, // RubyWeaponP2->player, no cast, single-target
    SpikeOfFlame4 = 19714, // Helper->self, 6.7s cast, range 6 circle
    SpikeOfFlame5 = 19715, // Helper->self, 1.2s cast, range 6 circle
    Ability19726 = 19726, // RavensImage/RavensImage1->self, no cast, single-target
    Ability19799 = 19799, // Boss->self, no cast, single-target
    Ability19996 = 19996, // RubyWeaponP2->self, no cast, single-target
    Landing = 20011, // Comet1->self, 6.0s cast, range 40 circle
    Ability20017 = 20017, // Comet->self, no cast, single-target
    DalamudImpact2 = 20049, // Helper->self, no cast, range 40 circle
    MeteorStream = 20071, // RavensImage2->player, no cast, range 4 circle
    Ravensflight9 = 20073, // Helper->location, 0.5s cast, range 40 width 20 rect
    Ravensflight10 = 20074, // Helper->location, 0.5s cast, range 20 width 20 rect
    MeteorStream1 = 20081, // RubyWeaponP2->self, 4.0s cast, single-target
}

public enum IconID : uint
{
    Icon62 = 62, // player
    Icon139 = 139, // player
    Icon224 = 224, // player
}

public enum TetherID : uint
{
    Tether16 = 16, // RavensImage/RavensImage1->RavensImage/RavensImage1
}

class Ravensclaw(BossModule module) : Components.StandardAOEs(module, AID.Ravensclaw, 8);
class SpikeOfFlame(BossModule module) : Components.StandardAOEs(module, AID.SpikeOfFlame, 8);
class SpikeOfFlame1(BossModule module) : Components.StandardAOEs(module, AID.SpikeOfFlame1, 6);
class SpikeOfFlame2(BossModule module) : Components.StandardAOEs(module, AID.SpikeOfFlame2, 6);
class OptimizedUltima(BossModule module) : Components.RaidwideCast(module, AID.OptimizedUltima);
class OptimizedUltima1(BossModule module) : Components.RaidwideCast(module, AID.OptimizedUltima1);
class Burst(BossModule module) : Components.StandardAOEs(module, AID.Burst, 8);
class Bradamante1(BossModule module) : Components.StandardAOEs(module, AID.Bradamante1, new AOEShapeRect(40, 3));
class RubyClaw(BossModule module) : Components.SingleTargetCast(module, AID.RubyClaw);
class RubyRay(BossModule module) : Components.StandardAOEs(module, AID.RubyRay, new AOEShapeRect(40, 8.5f));
class Stamp(BossModule module) : Components.SingleTargetCast(module, AID.Stamp);
class Outrage(BossModule module) : Components.RaidwideCast(module, AID.Outrage);
class SpikeOfFlame3(BossModule module) : Components.StandardAOEs(module, AID.SpikeOfFlame3, 6);
class SpikeOfFlame4(BossModule module) : Components.StandardAOEs(module, AID.SpikeOfFlame4, 6);
class SpikeOfFlame5(BossModule module) : Components.StandardAOEs(module, AID.SpikeOfFlame5, 6);
class Landing(BossModule module) : Components.RaidwideCast(module, AID.Landing);
class Ravensflight9(BossModule module) : Components.StandardAOEs(module, AID.Ravensflight9, new AOEShapeRect(40, 10));
class Ravensflight10(BossModule module) : Components.StandardAOEs(module, AID.Ravensflight10, new AOEShapeRect(20, 10));

class HighPoweredHomingLasers1Stack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.HighPoweredHomingLasers1, 6, 5.4f);
class HomingLasers1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon139, AID.HomingLasers1, 6, 5);
class MeteorStreamSpread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon224, AID.MeteorStream, 4, 4.1f);

class T05RubyWeaponStates : StateMachineBuilder
{
    public T05RubyWeaponStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HighPoweredHomingLasers1Stack>()
            .ActivateOnEnter<HomingLasers1Spread>()
            .ActivateOnEnter<MeteorStreamSpread>()
            .ActivateOnEnter<Ravensclaw>()
            .ActivateOnEnter<SpikeOfFlame>()
            .ActivateOnEnter<SpikeOfFlame1>()
            .ActivateOnEnter<SpikeOfFlame2>()
            .ActivateOnEnter<OptimizedUltima>()
            .ActivateOnEnter<OptimizedUltima1>()
            .ActivateOnEnter<Burst>()
            .ActivateOnEnter<Bradamante1>()
            .ActivateOnEnter<RubyClaw>()
            .ActivateOnEnter<RubyRay>()
            .ActivateOnEnter<Stamp>()
            .ActivateOnEnter<Outrage>()
            .ActivateOnEnter<SpikeOfFlame3>()
            .ActivateOnEnter<SpikeOfFlame4>()
            .ActivateOnEnter<SpikeOfFlame5>()
            .ActivateOnEnter<Landing>()
            .ActivateOnEnter<Ravensflight9>()
            .ActivateOnEnter<Ravensflight10>()
            .Raw.Update = () => module.Enemies(OID.RubyWeaponP2).Any(e => e.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 717, NameID = 9250, Incomplete = true)]
public class T05RubyWeapon(ModuleInit init) : BossModule(init, new(100.5f, 100.0f), new ArenaBoundsCircle(20)) // TODO: arena from where players stood, not traced
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.RubyWeaponP2), ArenaColor.Enemy);
    }
}
