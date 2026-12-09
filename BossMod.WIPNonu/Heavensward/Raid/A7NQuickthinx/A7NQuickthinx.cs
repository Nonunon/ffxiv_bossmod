namespace BossMod.Heavensward.Raid.A7NQuickthinx;

public enum OID : uint
{
    Boss = 0x1505, // R4.000, x1
    Helper = 0x1B2, // R0.500, x21
    Actor1e9fb8 = 0x1E9FB8, // R2.000, x4, EventObj type
    SpikeFloor = 0x1E9FAA, // R2.000, x2, EventObj type; timeline 0x00040008 lowers the edge spikes, 0x00100020/0x00010002 raise them
    Actor1e8536 = 0x1E8536, // R2.000, x1, EventObj type
    Actor1e8fb8 = 0x1E8FB8, // R2.000, x1, EventObj type
    Actor1e8f2f = 0x1E8F2F, // R0.500, x1, EventObj type
    Actor1e9fb9 = 0x1E9FB9, // R2.000, x1, EventObj type
    CageWall = 0x1E9FB4, // R2.000, x1 (spawn during fight), EventObj type; one per corner, timeline 0x00010000 when the cage opens
    Actor1e9fab = 0x1E9FAB, // R2.000, x1, EventObj type
    Exit = 0x1E850B, // R0.500, x0 (spawn during fight), EventObj type
    Exit1 = 0x1E9941, // R2.000, x0 (spawn during fight), EventObj type
    PyreticCage = 0x1E9E53, // R0.500, x0 (spawn during fight), EventObj type
    PanzerDoll = 0x150A, // R1.000, x0 (spawn during fight)
    Padlock = 0x150D, // R0.500, x0 (spawn during fight)
    Shanoa = 0x1507, // R2.000, x0 (spawn during fight)
    TrueHeart = 0x1508, // R1.000, x0 (spawn during fight)
    WeightOfTheWorld = 0x150C, // R4.800, x0 (spawn during fight)
    FrostCage = 0x1E9E54, // R0.500, x0 (spawn during fight), EventObj type
    SturmDoll = 0x150B, // R2.500, x0 (spawn during fight)
    Vangob = 0x1506, // R2.100, x0 (spawn during fight)
    PoisonVent = 0x1E9FAE, // R0.500, x0 (spawn during fight), EventObj type; the caged player stands on it or the whole party is poisoned
    PoisonCage = 0x1E9E7A // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    AutoAttack = 5565, // Boss->player, no cast, single-target
    Sizzlebeam = 5614, // Boss->self/players, 2.0s cast, range 60+R width 6 rect
    Zoomdoom = 5566, // Boss->self, 3.0s cast, range 6 circle
    Flashthoom = 5567, // Boss->players, no cast, range 6 circle
    GobbieGrab = 5568, // Boss->self, no cast, range 6 circle, everyone hit is carried to a cage
    AutoAttackPanzer = 5933, // PanzerDoll->player, no cast, single-target
    Panzerfaust = 5813, // PanzerDoll->player, no cast, single-target
    GobbieLob = 5569, // Boss->self, no cast, drops the grabbed players in a corner cage
    PerfectLanding = 5570, // Boss->self, no cast, single-target
    UplanderDoomFirst = 3821, // Boss->player, 2.0s cast, single-target
    UplanderDoomRest = 5616, // Boss->player, no cast, single-target
    Sizzlespark = 5615, // Boss->self, 4.0s cast, range 80 circle
    UndyingAffection = 5612, // Shanoa->Boss, 3.0s cast, single-target
    AutoAttackAdd = 871, // SturmDoll/Vangob->player, no cast, single-target
    Kugelblitz = 5815, // SturmDoll->self, 4.0s cast, range 100 circle
    CorporalPunishment = 5613, // Helper->location, range 8 circle
    CermetDrill = 5812 // Vangob->self, range 8+R width 5 rect
}

public enum SID : uint
{
    Electrocution = 666, // Boss->player, extra=0x0
    Prey = 1051, // none->player, extra=0x0
    Stun = 149, // Boss->player, extra=0x0
    Fetters = 1010, // Boss->player, extra=0x18/0xC/0xD/0xE
    Pyretic = 1049, // none->player, extra=0x0
    FleshWound = 624, // none->player, extra=0x0
    VulnerabilityUp = 1054, // none->player, extra=0x0
    PhysicalVulnerabilityUp = 657, // Boss->player, extra=0x1/0x2/0x3/0x4/0x5
    Frostbite = 285, // none->player, extra=0x0
    DirectAttack = 1042, // none->player, extra=0x0
    DeepFreeze = 3479, // none->player, extra=0x1
    ConcentratedPoison = 677 // none->player, extra=0x0
}

public enum IconID : uint
{
    Sizzlebeam = 24, // player->self
    Prey = 41 // player->self
}

class UplanderDoom(BossModule module) : Components.SingleTargetCast(module, AID.UplanderDoomFirst);
class Zoomdoom(BossModule module) : Components.StandardAOEs(module, AID.Zoomdoom, 6f);
class CorporalPunishment(BossModule module) : Components.StandardAOEs(module, AID.CorporalPunishment, 8f);
class Sizzlebeam(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeRect(64f, 3f), (uint)IconID.Sizzlebeam, AID.Sizzlebeam, 5.6f);
class Sizzlespark(BossModule module) : Components.RaidwideCast(module, AID.Sizzlespark);
class CermetDrill(BossModule module) : Components.Cleave(module, AID.CermetDrill, new AOEShapeRect(8.1f, 2.5f), (uint)OID.Vangob);
class Kugelblitz(BossModule module) : Components.CastInterruptHint(module, AID.Kugelblitz);

// prey target gets stunned by Flashthoom, then the boss lands on them and grabs everyone within 6y
class Prey(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Prey, null, 7f, 12.4f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.GobbieGrab)
            Spreads.Clear();
    }
}

// spikes on the four edge strips between the corner cages, up except while Shanoa is out; standing on them bleeds
class Spikes(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _strip = new(15.6f, 7f, 15.6f);
    private static readonly AOEInstance[] _strips = [new(_strip, new(-23f, 0f)), new(_strip, new(23f, 0f)), new(_strip, new(0f, -23f), 90f.Degrees()), new(_strip, new(0f, 23f), 90f.Degrees())];
    private bool _up = true;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _up ? _strips : [];

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID == (uint)OID.SpikeFloor)
        {
            if (state == 0x00040008)
                _up = false;
            else if (state is 0x00100020 or 0x00010002)
                _up = true;
        }
    }
}

// steel ball that rolls once straight across the room along its facing
class WeightOfTheWorld(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _shape = new(60f, 5.5f, 5.5f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var b in Module.Enemies(OID.WeightOfTheWorld))
            if (!b.IsDestroyed)
                yield return new(_shape, b.Position, b.Rotation);
    }
}

class Pyretic(BossModule module) : Components.StayMove(module)
{
    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Pyretic)
            SetState(Raid.FindSlot(actor.InstanceID), new(Requirement.Stay, WorldState.CurrentTime));
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Pyretic)
            ClearState(Raid.FindSlot(actor.InstanceID));
    }
}

// grabbed players are dropped in a corner cage until its add dies (or its timer runs out); the walls freeze on touch
class Cage(BossModule module) : BossComponent(module)
{
    private const float HalfSize = 6.85f;
    private WPos? _center;
    private BitMask _caged;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.GobbieLob)
        {
            _center = new(caster.Position.X < 0 ? -23f : 23f, caster.Position.Z < 0 ? -23f : 23f);
            _caged.Reset();
            foreach (var t in spell.Targets)
                _caged.Set(Raid.FindSlot(t.ID));
        }
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID == (uint)OID.CageWall && state == 0x00010000 && _center != null && actor.Position.InCircle(_center.Value, 3f))
        {
            _center = null;
            _caged.Reset();
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_center != null && _caged[slot])
            hints.Add("Stay off the cage walls!", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_center is not WPos c)
            return;
        if (!_caged[slot])
        {
            hints.AddForbiddenZone(ShapeDistance.Rect(c, new WDir(0f, 1f), HalfSize + 0.5f, HalfSize + 0.5f, HalfSize + 0.5f));
            return;
        }
        hints.AddForbiddenZone(ShapeDistance.InvertedRect(c, new WDir(0f, 1f), HalfSize - 1.5f, HalfSize - 1.5f, HalfSize - 1.5f));
        foreach (var v in Module.Enemies(OID.PoisonVent))
            if (v.Position.InCircle(c, 9f))
                hints.AddForbiddenZone(ShapeDistance.InvertedCircle(v.Position, 0.8f));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_center is WPos c)
            Arena.AddRect(c, new WDir(0f, 1f), HalfSize, HalfSize, HalfSize, ArenaColor.Border);
        if (_center is WPos cc && _caged[pcSlot])
            foreach (var v in Module.Enemies(OID.PoisonVent))
                if (v.Position.InCircle(cc, 9f))
                    Arena.AddCircle(v.Position, 0.8f, ArenaColor.Safe);
    }
}

class A7NQuickthinxStates : StateMachineBuilder
{
    public A7NQuickthinxStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<UplanderDoom>()
            .ActivateOnEnter<Zoomdoom>()
            .ActivateOnEnter<CorporalPunishment>()
            .ActivateOnEnter<Sizzlebeam>()
            .ActivateOnEnter<Sizzlespark>()
            .ActivateOnEnter<Prey>()
            .ActivateOnEnter<CermetDrill>()
            .ActivateOnEnter<Kugelblitz>()
            .ActivateOnEnter<Spikes>()
            .ActivateOnEnter<WeightOfTheWorld>()
            .ActivateOnEnter<Pyretic>()
            .ActivateOnEnter<Cage>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 138, NameID = 3376, Incomplete = true)]
public class A7NQuickthinx(ModuleInit init) : BossModule(init, default, new ArenaBoundsSquare(29.5f))
{
    private static readonly uint[] _adds = [(uint)OID.TrueHeart, (uint)OID.Padlock, (uint)OID.SturmDoll, (uint)OID.PanzerDoll, (uint)OID.Vangob];

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.TrueHeart => 5,
                (uint)OID.Padlock => 4,
                (uint)OID.SturmDoll => 3,
                (uint)OID.PanzerDoll => 2,
                (uint)OID.Vangob => 1,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(_adds.SelectMany(Enemies), ArenaColor.Enemy);
    }
}
