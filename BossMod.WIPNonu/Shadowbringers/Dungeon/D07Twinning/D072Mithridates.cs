namespace BossMod.Shadowbringers.Dungeon.D07Twinning.D072Mithridates;

public enum OID : uint
{
    Boss = 0x2803, // R3.6
    Levinball = 0x2804, // R1.0
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target

    ThunderBeam = 15853, // Boss->player, 3.0s cast, single-target
    ElectricDischarge = 15856, // Boss->self, 1.0s cast, single-target
    Shock = 15857, // Levinball->self, no cast, range 6 circle

    LaserbladeVisual = 15851, // Boss->self, 5.0s cast, single-target
    Laserblade = 15852, // Helper->self, 5.5s cast, range 50 width 8 rect

    AllaganThunderVisual = 15854, // Boss->self, 4.5s cast, single-target
    AllaganThunder = 15855, // Helper->player, 5.0s cast, range 5 circle
}

class ThunderBeam(BossModule module) : Components.SingleTargetCast(module, AID.ThunderBeam);
class Laserblade(BossModule module) : Components.StandardAOEs(module, AID.Laserblade, new AOEShapeRect(50f, 4f));
class AllaganThunder(BossModule module) : Components.SpreadFromCastTargets(module, AID.AllaganThunder, 5f);

class Shock(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle circle = new(6f);
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Levinball)
            _aoes.Add(new(circle, actor.Position, default, WorldState.FutureTime(7.7f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Shock)
            _aoes.Clear();
    }
}

class D072MithridatesStates : StateMachineBuilder
{
    public D072MithridatesStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ThunderBeam>()
            .ActivateOnEnter<Laserblade>()
            .ActivateOnEnter<AllaganThunder>()
            .ActivateOnEnter<Shock>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 655, NameID = 8165, Incomplete = true)]
public class D072Mithridates(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
