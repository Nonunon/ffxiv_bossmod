namespace BossMod.Stormblood.Extreme.Ex1Susano;

// fine to run across, five seconds inside kills
class Sinkhole(BossModule module) : Components.GenericAOEs(module, default, "Get out of the sinkhole!")
{
    private bool _open;

    private static readonly AOEShapeRect _shape = new(40, 3);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_open)
            yield return new(_shape, Module.Center - new WDir(0, 20), default, WorldState.FutureTime(2));
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if ((OID)actor.OID == OID.Sinkhole)
            _open = state switch
            {
                0x00100020 => true,
                0x00040000 => false,
                _ => _open
            };
    }
}

// everyone on the marked player's side gets hit, so they cross over, unless they're stunned and the rest has to
class Levinbolt(BossModule module) : BossComponent(module)
{
    private Actor? _target;
    private DateTime _activation;
    private float _partySide;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Levinbolt)
        {
            _target = actor;
            _activation = WorldState.FutureTime(5.3f);
            _partySide = Raid.WithoutSlot().Exclude(actor).Sum(Side) switch
            {
                > 0 => 1,
                < 0 => -1,
                _ => -Side(actor)
            };
        }
    }

    public override void Update()
    {
        if (_target?.FindStatus(SID.Stun) != null)
            _partySide = -Side(_target);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Electrocution)
            _target = null;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_target == null)
            return;
        var wrong = Side(actor) != SideFor(actor);
        if (actor == _target)
            hints.Add("Take the lightning to the empty side!", wrong);
        else
            hints.Add("Stay away from the lightning's side!", wrong);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_target != null)
            hints.AddForbiddenZone(ShapeDistance.HalfPlane(Module.Center + new WDir(3 * SideFor(actor), 0), new(SideFor(actor), 0)), _activation);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_target != null)
            Arena.ZoneRect(Module.Center, new WDir(-SideFor(pc), 0), 20, 0, 20, ArenaColor.AOE);
    }

    public override PlayerPriority CalcPriority(int pcSlot, Actor pc, int playerSlot, Actor player, ref uint customColor)
        => player == _target ? PlayerPriority.Danger : PlayerPriority.Irrelevant;

    private float SideFor(Actor actor) => actor == _target ? -_partySide : _partySide;
    private float Side(Actor actor) => actor.Position.X >= Module.Center.X ? 1 : -1;
}
