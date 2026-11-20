namespace BossMod.RealmReborn.Dungeon.D09Cutter.D093Chimera;

public enum OID : uint
{
    Boss = 0x4900, // R3.700, x1
    Cacophony = 0x4901, // R1.000, spawn during fight, chases the icon target
    Helper = 0x233C, // R0.500, x2
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    TheRamsVoice = 44237, // Boss->self, 3.0s cast, range 6+R circle
    TheDragonsVoice = 44238, // Boss->self, 4.5s cast, range 7?-30 donut
    Cacophony = 44239, // Boss->self, 5.0s cast, single-target, summons orb
    ChaoticChorus = 44240, // Cacophony->self, no cast, range 6 circle
    TheLionsBreath = 44241, // Boss->self, no cast, range 6+R 120-degree cone
    TheRamsBreath = 44242, // Boss->self, 2.0s cast, range 6+R 120-degree cone
    TheDragonsBreath = 44243, // Boss->self, 2.0s cast, range 6+R 120-degree cone
    LightningStormVisual = 44244, // Boss->self, 3.0s cast, single-target
    LightningStorm = 44245, // Helper->location, 3.0s cast, range 5 circle
}

public enum IconID : uint
{
    Cacophony = 23, // player
}

class TheRamsVoice(BossModule module) : Components.StandardAOEs(module, AID.TheRamsVoice, new AOEShapeCircle(9.7f));
class TheDragonsVoice(BossModule module) : Components.StandardAOEs(module, AID.TheDragonsVoice, new AOEShapeDonut(7, 30));
class TheLionsBreath(BossModule module) : Components.Cleave(module, AID.TheLionsBreath, new AOEShapeCone(9.7f, 60.Degrees()));
class TheRamsBreath(BossModule module) : Components.StandardAOEs(module, AID.TheRamsBreath, new AOEShapeCone(9.7f, 60.Degrees()));
class TheDragonsBreath(BossModule module) : Components.StandardAOEs(module, AID.TheDragonsBreath, new AOEShapeCone(9.7f, 60.Degrees()));
class LightningStorm(BossModule module) : Components.StandardAOEs(module, AID.LightningStorm, 5);

// orb spawns on the boss right after the icon, chases its target and explodes ~10.7s later
class Cacophony(BossModule module) : Components.GenericAOEs(module, AID.ChaoticChorus)
{
    private readonly List<(Actor orb, DateTime activation)> _orbs = [];
    private BitMask _targets;
    private static readonly AOEShapeCircle _shape = new(6);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _orbs.Select(o => new AOEInstance(_shape, o.orb.Position, default, o.activation));

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets[slot])
            hints.Add("Kite the orb!");
        else
            base.AddHints(slot, actor, hints);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (_targets[slot])
            foreach (var o in _orbs)
                hints.AddForbiddenZone(ShapeDistance.Circle(o.orb.Position, 10));
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Cacophony)
            _orbs.Add((actor, WorldState.FutureTime(10.7f)));
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Cacophony)
            _targets.Set(Raid.FindSlot(actor.InstanceID));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.ChaoticChorus)
        {
            ++NumCasts;
            _orbs.RemoveAll(o => o.orb == caster);
            if (_orbs.Count == 0)
                _targets.Reset();
        }
    }
}

class D093ChimeraStates : StateMachineBuilder
{
    public D093ChimeraStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TheRamsVoice>()
            .ActivateOnEnter<TheDragonsVoice>()
            .ActivateOnEnter<TheLionsBreath>()
            .ActivateOnEnter<TheRamsBreath>()
            .ActivateOnEnter<TheDragonsBreath>()
            .ActivateOnEnter<LightningStorm>()
            .ActivateOnEnter<Cacophony>();
    }
}

[ModuleInfo(GroupType = BossModuleInfo.GroupType.CFC, GroupID = 12, NameID = 1590)]
public class D093Chimera(ModuleInit init) : BossModule(init, new(-180.91f, -210.64f), new ArenaBoundsCircle(30));
