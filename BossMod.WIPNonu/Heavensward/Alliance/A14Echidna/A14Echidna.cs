namespace BossMod.Heavensward.Alliance.A14Echidna;

public enum OID : uint
{
    Boss = 0x13F3, // R5.000, x?
    EchidnaHelper = 0x1B2, // R0.500, x?, mixed types
    Dexter = 0x1464, // R2.400, x?
    Sinister = 0x13F5, // R2.400, x?
    Echidna = 0x13F4, // R2.400, x?
    Bloodguard = 0x13F6, // R2.000, x?
}

public enum AID : uint
{
    AutoAttack1 = 870, // Boss/Bloodguard->player, no cast, single-target
    AutoAttack2 = 1207, // Dexter/Sinister->self, no cast, range 6+R ?-degree cone
    AutoAttack3 = 5148, // Echidna->player, no cast, range 8+R ?-degree cone

    AbyssalReaper = 5144, // Boss->self, 4.0s cast, range 14 circle
    BloodyHarvest = 5147, // EchidnaHelper->location, 4.0s cast, range 12 circle
    Deathstrike = 5195, // Bloodguard->self, 3.0s cast, range 60+R width 6 rect
    DemonicDescent = 5146, // Boss->self, no cast, range 10 circle
    FlameWreath = 5149, // Echidna->location, 6.0s cast, range 18 circle
    Gehenna = 5152, // Boss->self, no cast, range 100 circle
    NemesisBurst = 5145, // Boss->self, no cast, range 6+R circle
    Petrifaction1 = 5154, // Boss->self, 3.0s cast, range 100 circle
    Petrifaction2 = 5374, // Echidna->self, 3.0s cast, range 60 circle
    SerpentineStrike = 5150, // Sinister/Dexter->self, 3.0s cast, range 20 circle
    SickleSlashVisual = 5142, // Boss->self, 4.0s cast, single-target
    SickleSlash1 = 5143, // EchidnaHelper->self, 4.0s cast, range 18+R width 60 rect
    SickleSlash2 = 5341, // EchidnaHelper->self, 4.0s cast, range 18+R width 60 rect
    SickleStrike = 5153, // Boss->player, 3.5s cast, single-target
    Unknown = 5151, // EchidnaHelper->EchidnaHelper, no cast, single-target
}

public enum SID : uint
{
    TheRoadTo80 = 1411, // none->player, extra=0x0
    ReducedRates = 364, // none->player, extra=0x1E
    TheHeatOfBattle = 365, // none->player, extra=0xA
    Invincibility = 1570, // none->player, extra=0x0
    VulnerabilityUp = 202, // Boss/EchidnaHelper/Echidna->player, extra=0x1/0x2/0x3/0x4
    VulnerabilityDown = 406, // none->Dexter/Sinister, extra=0x2/0x1/0x5/0x4/0x3
    MagicVulnerabilityUp = 60, // Sinister/Dexter->player, extra=0x0
    Petrification = 610, // Boss/Echidna->player, extra=0x0
}

public enum IconID : uint
{
    Icon63 = 63, // player
}

public enum TetherID : uint
{
    Tether2 = 2, // Sinister->Dexter
}

class A14EchidnaStates : StateMachineBuilder
{
    public A14EchidnaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SickleSlash1>()
            .ActivateOnEnter<SickleSlash2>()
            .ActivateOnEnter<SickleStrike>()
            .ActivateOnEnter<AbyssalReaper>()
            .ActivateOnEnter<AbyssalReaperKnockback>()
            .ActivateOnEnter<Petrifaction1>()
            .ActivateOnEnter<Petrifaction2>()
            .ActivateOnEnter<Gehenna>()
            .ActivateOnEnter<BloodyHarvest>()
            .ActivateOnEnter<Deathstrike>()
            .ActivateOnEnter<FlameWreath>()
            .ActivateOnEnter<SerpentineStrike>();
    }
}

class SickleStrike(BossModule module) : Components.SingleTargetCast(module, AID.SickleStrike);

class SickleSlash1(BossModule module) : Components.StandardAOEs(module, AID.SickleSlash1, new AOEShapeRect(18.5f, 30));
class SickleSlash2(BossModule module) : Components.StandardAOEs(module, AID.SickleSlash2, new AOEShapeRect(18.5f, 30));

class AbyssalReaper(BossModule module) : Components.StandardAOEs(module, AID.AbyssalReaper, 14);
class AbyssalReaperKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.AbyssalReaper, 5, stopAtWall: true);
class Petrifaction1(BossModule module) : Components.CastGaze(module, AID.Petrifaction1);
class Petrifaction2(BossModule module) : Components.CastGaze(module, AID.Petrifaction2);
class Gehenna(BossModule module) : Components.RaidwideCast(module, AID.Gehenna);
class BloodyHarvest(BossModule module) : Components.StandardAOEs(module, AID.BloodyHarvest, 12);
class Deathstrike(BossModule module) : Components.StandardAOEs(module, AID.Deathstrike, new AOEShapeRect(62, 3));
class FlameWreath(BossModule module) : Components.StandardAOEs(module, AID.FlameWreath, 18);
class SerpentineStrike(BossModule module) : Components.StandardAOEs(module, AID.SerpentineStrike, 20);

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 120, NameID = 4631, Incomplete = true)]
public class A14Echidna(ModuleInit init) : BossModule(init, new(288, -126), new ArenaBoundsCircle(29.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Dexter), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Sinister), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Bloodguard), ArenaColor.Enemy);
    }
}
