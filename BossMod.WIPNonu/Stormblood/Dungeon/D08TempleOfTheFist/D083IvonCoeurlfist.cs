namespace BossMod.Stormblood.Dungeon.D08TempleOfTheFist.D083IvonCoeurlfist;

public enum OID : uint
{
    Boss = 0x1B56, // R2.500, x1
    Arbuda = 0x18D6, // R0.500, x45
    Twister = 0x1B57, // R1.000, x3
    HeadOfTheCoeurl = 0x1B58, // R3.000, x23
    SpiritOrb = 0x1B59, // R0.500, x16
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    HurricaneKick = 8165, // Boss->self, 2.5s cast, range 6+R 270-degree cone
    TouchOfSlaughter = 8166, // Boss->player, 4.0s cast, single-target
    SpiritWave = 8167, // Boss->self, 4.0s cast, range 60+R circle
    Windburn = 8168, // Twister->self, no cast, range 6 circle
    CoeurlWhisper = 8169, // Boss->self, no cast, single-target
    MightyBlow = 8170, // Arbuda->player, no cast, single-target
    SilentRoar = 8171, // Boss->self, 3.0s cast, range 60+R width 12 rect
    Ability8172 = 8172, // Boss->location, no cast, single-target
    RhalgrsPiece = 8173, // Boss->self, 4.5s cast, range 80+R circle
    TheRoseOfDestruction = 8174, // Boss->player, 5.0s cast, range 5 circle
    FuriousFists = 8175, // Boss->self, 15.0s cast, single-target
    RhalgrsFist = 8176, // Arbuda->self, no cast, range 80 circle
    Impact = 8177, // Arbuda->self, no cast, range 80 circle
    ChakraDrain = 8178, // SpiritOrb->Boss, no cast, single-target
    ChakraDrain1 = 8179, // SpiritOrb->player, no cast, single-target
}

public enum IconID : uint
{
    Icon16 = 16, // player
    Icon93 = 93, // player
}

public enum TetherID : uint
{
    Tether2 = 2, // SpiritOrb->Boss
}

class HurricaneKick(BossModule module) : Components.StandardAOEs(module, AID.HurricaneKick, new AOEShapeCone(8.5f, 135.Degrees()));
class TouchOfSlaughter(BossModule module) : Components.SingleTargetCast(module, AID.TouchOfSlaughter);
class SpiritWave(BossModule module) : Components.RaidwideCast(module, AID.SpiritWave);
class SilentRoar(BossModule module) : Components.StandardAOEs(module, AID.SilentRoar, new AOEShapeRect(62.5f, 6));
class RhalgrsPiece(BossModule module) : Components.RaidwideCast(module, AID.RhalgrsPiece);

// TODO: Icon16 -> TouchOfSlaughter (cast type 1, range 0): 2/2 marks, 4.0s later, 1 hit, 1 marked at once
// TODO: Icon93 -> MightyBlow (cast type 1, range 0): 1/1 marks, 3.0s later, 1 hit, 1 marked at once

class D083IvonCoeurlfistStates : StateMachineBuilder
{
    public D083IvonCoeurlfistStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HurricaneKick>()
            .ActivateOnEnter<TouchOfSlaughter>()
            .ActivateOnEnter<SpiritWave>()
            .ActivateOnEnter<SilentRoar>()
            .ActivateOnEnter<RhalgrsPiece>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 236, NameID = 6117, Incomplete = true)]
public class D083IvonCoeurlfist(ModuleInit init) : BossModule(init, new(-248.9f, -458.6f), new ArenaBoundsCircle(23)); // TODO: arena from where players stood, not traced
