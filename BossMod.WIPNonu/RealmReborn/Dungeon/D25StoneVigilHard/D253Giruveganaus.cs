namespace BossMod.RealmReborn.Dungeon.D25StoneVigilHard.D253Giruveganaus;

public enum OID : uint
{
    Boss = 0xBBF, // R3.400, x1
    Actor1B2 = 0x1B2, // R0.500, x2
    Giruveganaus = 0xBC0, // R3.400, x1
}

public enum AID : uint
{
    RipperClaw = 2310, // Boss->self, 2.2s cast, range 5+R ?-degree cone
    Fireball = 2311, // Boss/Giruveganaus->location, 3.2s cast, range 6 circle
    HeatBreath = 2312, // Boss/Giruveganaus->self, no cast, range 8+R ?-degree cone
    TailSmash = 2313, // Boss/Giruveganaus->self, 3.0s cast, range 12+R ?-degree cone
    WildCharge = 2314, // Boss/Giruveganaus->Actor1B2, 3.5s cast, width 8 rect charge
    Bloodboil = 2315, // Boss/Giruveganaus->self, 3.0s cast, single-target
}

// TODO: angles not pinned down; ripper claw hit to 12 degrees and missed from 83, tail smash hit 11 degrees off his rear and missed at 41
class RipperClaw(BossModule module) : Components.StandardAOEs(module, AID.RipperClaw, new AOEShapeCone(8.4f, 45.Degrees()));
class TailSmash(BossModule module) : Components.StandardAOEs(module, AID.TailSmash, new AOEShapeCone(15.4f, 45.Degrees(), 180.Degrees()));
class Fireball(BossModule module) : Components.StandardAOEs(module, AID.Fireball, 6);
class WildCharge(BossModule module) : Components.ChargeAOEs(module, AID.WildCharge, 4);

class D253GiruveganausStates : StateMachineBuilder
{
    public D253GiruveganausStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<RipperClaw>()
            .ActivateOnEnter<TailSmash>()
            .ActivateOnEnter<Fireball>()
            .ActivateOnEnter<WildCharge>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 25, NameID = 2774, Incomplete = true)]
public class D253Giruveganaus(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(-128f, -55.9f);
    // vnavmesh floor (inflated 0.5y), cut at the east entrance
    private static readonly ArenaBoundsCustom ArenaShape = new(29, new([new RelPolygonWithHoles([new(23.75f, -16.06f), new(23.75f, 16.11f), new(15.96f, 23.9f), new(-15.96f, 23.9f), new(-23.75f, 15.85f), new(-23.75f, 6.64f), new(-23.5f, -1.81f), new(-23.75f, -5.33f), new(-23.75f, -16.06f), new(-17.23f, -22.56f), new(-15.25f, -23.85f), new(15.96f, -23.85f)])]));
}
