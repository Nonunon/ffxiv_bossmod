namespace BossMod.Heavensward.Dungeon.D18SohmAlHard.D183LavaScorpion;

public enum OID : uint
{
    Boss = 0x1918,
    ScorpionsTail = 0x12AC,
    ScorpionsClaw = 0x1919,
    Helper = 0x19A,
    Lava = 0x1EA260,
    LavaPuddleSmall = 0x1EA261,
    LavaPuddleMedium = 0x1EA262,
    LavaPuddleLarge = 0x1EA263
}

public enum AID : uint
{
    AutoAttack = 870,

    FlyingPress = 7230,
    VolcanicActivity = 7231,
    DeadlyThrust = 7232,
    RealmShaker = 7233,
    MoltenSilkDonut = 7234,
    MoltenSilkCone1 = 7235,
    MoltenSilkCone2 = 7236,
    Hiss = 7237,
    Borehole = 7238,
    DeadlyThrustTail = 7240
}

public enum SID : uint
{
    Burns = 284
}

public enum IconID : uint
{
    FlyingPress = 23
}

class FlyingPress(BossModule module) : Components.SpreadFromCastTargets(module, AID.FlyingPress, 6f);
class VolcanicActivity(BossModule module) : Components.StandardAOEs(module, AID.VolcanicActivity, 4f);
class DeadlyThrust(BossModule module) : Components.SingleTargetCast(module, AID.DeadlyThrust);
class DeadlyThrustTail(BossModule module) : Components.SingleTargetCast(module, AID.DeadlyThrustTail);
class RealmShaker(BossModule module) : Components.StandardAOEs(module, AID.RealmShaker, 6.6f);
class MoltenSilkDonut(BossModule module) : Components.StandardAOEs(module, AID.MoltenSilkDonut, new AOEShapeDonut(5f, 13.6f));
class MoltenSilkCone(BossModule module) : Components.GroupedAOEs(module, [AID.MoltenSilkCone1, AID.MoltenSilkCone2], new AOEShapeCone(11.6f, 135f.Degrees()));
class ScorpionsTail(BossModule module) : Components.Adds(module, (uint)OID.ScorpionsTail, 1);

// TODO: ScorpionsClaw (BMR Adds) not ported

// TODO: ArenaChange (BMR BossComponent) not ported

// TODO: LavaPuddleSmall (BMR Voidzone) not ported

// TODO: LavaPuddleMedium (BMR Voidzone) not ported
// TODO: LavaPuddleLarge (BMR Voidzone) not ported

class D183LavaScorpionStates : StateMachineBuilder
{
    public D183LavaScorpionStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<FlyingPress>()
            .ActivateOnEnter<VolcanicActivity>()
            .ActivateOnEnter<DeadlyThrust>()
            .ActivateOnEnter<DeadlyThrustTail>()
            .ActivateOnEnter<RealmShaker>()
            .ActivateOnEnter<MoltenSilkDonut>()
            .ActivateOnEnter<MoltenSilkCone>()
            .ActivateOnEnter<ScorpionsTail>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 221, NameID = 5531, Incomplete = true)]
public class D183LavaScorpion(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
