namespace BossMod.Heavensward.Alliance.A35Diabolos;

public enum OID : uint
{
    Boss = 0x1907,
    Helper = 0x19A,
    Deathgate = 0x190A,
    Lifegate = 0x190C,
}

public enum AID : uint
{
    AutoAttack = 7180,
    Camisado = 7181,
    Nightmare = 7182,
    NightTerror = 7187,
    Noctoshield = 7183,
    RuinousOmen1 = 7184,
    RuinousOmen2 = 7185,
    RuinousOmen3 = 7191,
    UltimateTerror = 7186,
    UnknownAbility = 7190,
    VoidCall = 7188,
}

public enum SID : uint
{
    Nightmare = 423,
    Noctoshield = 426,
    DiabolicCurse = 424,
    HPBoost = 586,
}

public enum IconID : uint
{
    Icon62 = 62,
}

class A35DiabolosStates : StateMachineBuilder
{
    public A35DiabolosStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Nightmare>()
            .ActivateOnEnter<RuinousOmen1>()
            .ActivateOnEnter<RuinousOmen2>()
            .ActivateOnEnter<UltimateTerror>()
            .ActivateOnEnter<NightTerror>()
            .ActivateOnEnter<AutoAttackCleave>()
            .ActivateOnEnter<VoidCall>()
            .ActivateOnEnter<Adds>();
    }
}

class Nightmare(BossModule module) : Components.CastGaze(module, AID.Nightmare);
class RuinousOmen1(BossModule module) : Components.RaidwideCast(module, AID.RuinousOmen1);
class RuinousOmen2(BossModule module) : Components.RaidwideCast(module, AID.RuinousOmen2);
class UltimateTerror(BossModule module) : Components.StandardAOEs(module, AID.UltimateTerror, new AOEShapeDonut(5, 19.5f));
class NightTerror(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.NightTerror, 10f, 5.3f);
class AutoAttackCleave(BossModule module) : Components.Cleave(module, AID.AutoAttack, new AOEShapeCone(10.5f, 60f.Degrees()), activeWhileCasting: false);
class VoidCall(BossModule module) : Components.CastHint(module, AID.VoidCall, "Kill Deathgates!", showCastTimeLeft: true);
class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Deathgate, (uint)OID.Lifegate]);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 220, NameID = 2564, Incomplete = true)]
public class A35Diabolos(ModuleInit init) : BossModule(init, new(-350, -445), new ArenaBoundsCircle(35))
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Deathgate => 3,
                (uint)OID.Lifegate => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Deathgate), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Lifegate), ArenaColor.Enemy);
    }
}
