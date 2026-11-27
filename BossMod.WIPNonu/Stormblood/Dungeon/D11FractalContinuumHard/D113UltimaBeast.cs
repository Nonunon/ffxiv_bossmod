namespace BossMod.Stormblood.Dungeon.D11FractalContinuumHard.D113UltimaBeast;

public enum OID : uint
{
    Boss = 0x20C8, // R8.120, x1
    Motherbit = 0x18D6, // R0.500, x42
    Actor20C5 = 0x20C5, // R0.500, x13
    TheUltimaBeast = 0x20C9, // R0.500, x2
    Actor220C = 0x220C, // R1.200, x70
    Actor220D = 0x220D, // R2.200, x24
    Actor220E = 0x220E, // R4.440, x11
    Actor1EA1A1 = 0x1EA1A1, // R2.000, x25, EventObj type
    Actor1EA8BB = 0x1EA8BB, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    DeathSpin = 10157, // Boss->self, 6.0s cast, range 13 circle
    DeathSpin1 = 10158, // Boss->self, 6.0s cast, range 13 circle
    AetherBend = 10159, // Boss->self, 6.0s cast, range 30 circle
    ForbornBeast = 10161, // Boss->self, 3.0s cast, single-target
    DemiUltima = 10162, // Boss->self, 6.0s cast, range 40 circle
    DemiUltima1 = 10163, // Boss->self, 40.0s cast, range 40 circle
    AllaganFlare = 10164, // Boss->self, 3.0s cast, single-target
    FlareStar = 10166, // Boss->self, 2.0s cast, single-target
    AllaganFlare1 = 10168, // Motherbit->players, 5.0s cast, range 80 circle
    FlareStar1 = 10173, // TheUltimaBeast->self, 7.0s cast, range 40+R circle
}

public enum IconID : uint
{
    Icon87 = 87, // player
}

class DeathSpin(BossModule module) : Components.StandardAOEs(module, AID.DeathSpin, 13);
class DeathSpin1(BossModule module) : Components.StandardAOEs(module, AID.DeathSpin1, 13);
class AetherBend(BossModule module) : Components.RaidwideCast(module, AID.AetherBend);
class DemiUltima(BossModule module) : Components.RaidwideCast(module, AID.DemiUltima);
class DemiUltima1(BossModule module) : Components.RaidwideCast(module, AID.DemiUltima1);
class FlareStar1(BossModule module) : Components.RaidwideCast(module, AID.FlareStar1);

// TODO: Icon87 -> AllaganFlare1 (cast type 2, range 80): 1/2 marks, 5.1s later, 4 hit, 1 marked at once

class AllaganFlare1(BossModule module) : Components.RaidwideCast(module, AID.AllaganFlare1);

class D113UltimaBeastStates : StateMachineBuilder
{
    public D113UltimaBeastStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<AllaganFlare1>()
            .ActivateOnEnter<DeathSpin>()
            .ActivateOnEnter<DeathSpin1>()
            .ActivateOnEnter<AetherBend>()
            .ActivateOnEnter<DemiUltima>()
            .ActivateOnEnter<DemiUltima1>()
            .ActivateOnEnter<FlareStar1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 285, NameID = 7058, Incomplete = true)]
public class D113UltimaBeast(ModuleInit init) : BossModule(init, new(-1.7f, 299.7f), new ArenaBoundsCircle(21)); // TODO: arena from where players stood, not traced
