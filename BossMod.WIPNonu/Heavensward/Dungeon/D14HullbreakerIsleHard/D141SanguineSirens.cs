namespace BossMod.Heavensward.Dungeon.D14HullbreakerIsleHard.D141SanguineSirens;

public enum OID : uint
{
    Boss = 0x1638,
    Targirl = 0x1639,
    Lodeswoman = 0x163B,
    Gunner = 0x163E,
    BattleCoeurl = 0x1641,
    LadyInfernal = 0x1678,
    Helper = 0x1683
}

public enum AID : uint
{
    AutoAttack = 870,
    AutoAttackCoeurl = 872,

    Overpower = 6109,
    IronTempest = 1003,
    DeadOrAlive = 6110,
    Cannonfire = 6112,
    Pounce = 6111
}

public enum SID : uint
{
    HealingMagicDown = 697,
    PhysicalDamageUp = 1018,
    VulnerabilityUp = 893
}

public enum TetherID : uint
{
    BattleCoeurl = 12
}

class DeadOrAlive(BossModule module) : Components.StandardAOEs(module, AID.DeadOrAlive, new AOEShapeRect(40.55f, 1.5f));
class Cannonfire(BossModule module) : Components.StandardAOEs(module, AID.Cannonfire, 7f);
class Overpower(BossModule module) : Components.StandardAOEs(module, AID.Overpower, new AOEShapeCone(6.55f, 45f.Degrees()));
class IronTempest(BossModule module) : Components.StandardAOEs(module, AID.IronTempest, 5.55f);
class Sirens(BossModule module) : Components.AddsMulti(module, [(uint)OID.Targirl, (uint)OID.Lodeswoman, (uint)OID.Gunner], 1);

// TODO: BattleCoeurl (BMR Adds) not ported

class D141SanguineSirensStates : StateMachineBuilder
{
    public D141SanguineSirensStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DeadOrAlive>()
            .ActivateOnEnter<Cannonfire>()
            .ActivateOnEnter<Overpower>()
            .ActivateOnEnter<IronTempest>()
            .ActivateOnEnter<Sirens>()
            .Raw.Update = () => module.PrimaryActor.IsDeadOrDestroyed || module.PrimaryActor.IsTargetable;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 172, NameID = 4848, Incomplete = true)]
public class D141SanguineSirens(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
