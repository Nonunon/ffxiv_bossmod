namespace BossMod.Shadowbringers.Dungeon.D08AkadaemiaAnyder.D083Quetzalcoatl;

public enum OID : uint
{
    Quetzalcoatl = 0x28DA, // R5.4
    CollectableOrb = 0x28DB, // R0.7
    ExpandingOrb = 0x1EAB51, // R0.5
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // Quetzalcoatl->player, no cast, single-target

    Shockbolt = 15907, // Quetzalcoatl->player, 3.0s cast, single-target, tankbuster
    Thunderbolt = 15908, // Quetzalcoatl->self, 4.0s cast, range 40 circle, raidwide

    ThunderstormVisual = 15898, // Quetzalcoatl->self, 4.0s cast, single-target
    ThunderstormAOE = 15900, // Helper->location, 4.7s cast, range 5 circle
    ThunderstormSpread = 15899, // Helper->player, 4.7s cast, range 5 circle

    CollectedOrb = 15901, // CollectableOrb->player, no cast, single-target, damage buff to player
    UncollectedOrb = 17170, // CollectableOrb->Quetzalcoatl, no cast, single-target, damage buff to Quetzalcoatl

    ShockingPlumageVisual = 15905, // Quetzalcoatl->self, 5.0s cast, single-target
    ShockingPlumage = 15906, // Helper->self, 5.0s cast, range 40 60-degree cone

    ReverseCurrent = 15902, // Quetzalcoatl->self, no cast, range 40 circle, knockback for growing orb mechanic
    ExpandingOrb = 15904, // Helper->self, no cast, range 1 circle, grows 1y per ~1s
    WindingCurrent = 15903 // Quetzalcoatl->self, 15.0s cast, range 5-40 donut
}

class Thunderbolt(BossModule module) : Components.RaidwideCast(module, AID.Thunderbolt);
class Shockbolt(BossModule module) : Components.SingleTargetCast(module, AID.Shockbolt);
class ShockingPlumage(BossModule module) : Components.StandardAOEs(module, AID.ShockingPlumage, new AOEShapeCone(40f, 30f.Degrees()));
class WindingCurrent(BossModule module) : Components.StandardAOEs(module, AID.WindingCurrent, new AOEShapeDonut(5f, 40f));
class ThunderstormAOE(BossModule module) : Components.StandardAOEs(module, AID.ThunderstormAOE, 5f);
class ThunderstormSpread(BossModule module) : Components.SpreadFromCastTargets(module, AID.ThunderstormSpread, 5f);

// TODO: OrbCollecting (BMR BossComponent) not ported

// TODO: ExpandingOrb (BMR GenericAOEs) not ported

class D083QuetzalcoatlStates : StateMachineBuilder
{
    public D083QuetzalcoatlStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Thunderbolt>()
            .ActivateOnEnter<Shockbolt>()
            .ActivateOnEnter<ShockingPlumage>()
            .ActivateOnEnter<WindingCurrent>()
            .ActivateOnEnter<ThunderstormAOE>()
            .ActivateOnEnter<ThunderstormSpread>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.Quetzalcoatl, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 661, NameID = 8273, Incomplete = true)]
public class D083Quetzalcoatl(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos ArenaCenter = new(default, -379f);
    private static readonly ArenaBounds arena = new ArenaBoundsCircle(19.5f * MathF.Cos(MathF.PI / 48));
}
