namespace BossMod.RealmReborn.Trial.T07Hydra;

public enum OID : uint
{
    Boss = 0x6A1, // R4.000, x1
    Wyvern = 0x6A2, // R2.880, x3, spawn during fight
    FirePatch = 0x1E8D9B, // R0.500, EventObj type, left by ball of fire, ~53s
    IcePatch = 0x1E8D9C, // R0.500, EventObj type, left by ball of ice, ~53s
}

public enum AID : uint
{
    Dissever = 682, // Boss->player, no cast, range 6+R cone, auto-attack
    AutoAttackWyvern = 870, // Wyvern->player, no cast, single-target
    WhiteBreath = 683, // Boss->self, 2.5s cast, range 10+R 120-degree cone, infirmity
    BallOfFire = 685, // Boss->location, 3.0s cast, range 6 circle, burns, leaves a fire patch
    BallOfIce = 687, // Boss->location, 3.0s cast, range 6 circle, heavy, leaves an ice patch
    RadiantBreath = 689, // Boss->self, 3.0s cast, sheet: range 20 circle; hits only past melee (safe at 5.8, hit at 9.4-19.3)
    BlazingTrail = 1277, // Wyvern->self, no cast, range 15+R width 11 rect
    Triumvirate = 1278, // Boss->self, 0.5s cast, range 9+R cone, damage split between everyone hit
    MeanThrash = 1279, // Boss->self, 2.0s cast, range 6+R 120-degree cone, on someone behind him
    FearItself = 1280, // Boss->self, 6.0s cast, sheet: range 54+R circle; hits only past melee (safe at 2.1, hit at 14.3), hysteria
    Bravery = 1281, // Wyvern->Boss, 2.5s cast, single-target, buffs him, not interruptible
    SpikedTail = 1309, // Wyvern->player, no cast, single-target
}

public enum SID : uint
{
    Heavy = 14,
    Poison = 18,
    Infirmity = 172,
    Burns = 267,
}

class WhiteBreath(BossModule module) : Components.StandardAOEs(module, AID.WhiteBreath, new AOEShapeCone(14, 60.Degrees()));
class MeanThrash(BossModule module) : Components.StandardAOEs(module, AID.MeanThrash, new AOEShapeCone(10, 60.Degrees())); // TODO: unseen; assumes the cast already points behind him, like chimera's sting
class BallOfFire(BossModule module) : Components.StandardAOEs(module, AID.BallOfFire, 6);
class BallOfIce(BossModule module) : Components.StandardAOEs(module, AID.BallOfIce, 6);
class FirePatch(BossModule module) : Components.Voidzone(module, 6, (uint)OID.FirePatch); // TODO: patch size unmeasured, drawn as the ball's 6y
class IcePatch(BossModule module) : Components.Voidzone(module, 6, (uint)OID.IcePatch);
class RadiantBreath(BossModule module) : Components.StandardAOEs(module, AID.RadiantBreath, new AOEShapeDonut(7, 20)); // TODO: inner edge between 5.8 and 9.4, maybe only his front
class FearItself(BossModule module) : Components.StandardAOEs(module, AID.FearItself, new AOEShapeDonut(6, 60)); // he runs to the middle first; stand in melee
class Wyvern(BossModule module) : Components.Adds(module, (uint)OID.Wyvern, 1);

class T07HydraStates : StateMachineBuilder
{
    public T07HydraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<WhiteBreath>()
            .ActivateOnEnter<MeanThrash>()
            .ActivateOnEnter<BallOfFire>()
            .ActivateOnEnter<BallOfIce>()
            .ActivateOnEnter<FirePatch>()
            .ActivateOnEnter<IcePatch>()
            .ActivateOnEnter<RadiantBreath>()
            .ActivateOnEnter<FearItself>()
            .ActivateOnEnter<Wyvern>();
    }
}

// round room, players reached 29.4-31.2y from the centre in every direction (Nonu's 20:05 unsynced run)
[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 75, NameID = 2161, Incomplete = true)]
public class T07Hydra(ModuleInit init) : BossModule(init, new(-258, 18.5f), new ArenaBoundsCircle(31.5f));
