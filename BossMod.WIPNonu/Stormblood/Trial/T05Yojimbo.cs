namespace BossMod.Stormblood.Trial.T05Yojimbo;

public enum OID : uint
{
    Boss = 0x25FD, // R1.800-2.000, x1
    Helper = 0x233C, // R0.500, x18, mixed types
    Embodiment = 0x25FF, // R2.000, x2
    Gilgamesh = 0x2600, // R0.000, x1
    Inoshikacho = 0x25FE, // R0.600, x0 (spawn during fight)
    DragonsHead = 0x2601, // R3.000, x0 (spawn during fight)
    ElectrogeneticForce = 0x2603, // R1.000, x0 (spawn during fight)
    IronChain = 0x2602 // R1.000, x0 (spawn during fight)
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/Embodiment->player, no cast, single-target

    AmeNoMurakumo = 14397, // Gilgamesh->self, 4.0s cast, range 100 circle

    BitterEnd1 = 12766, // Boss->self, no cast, range 8+R ?-degree cone
    BitterEnd2 = 14382, // Boss/Embodiment->self, no cast, range 8+R ?-degree cone

    Bunshin = 14394, // Boss->self, no cast, single-target
    DragonNight = 14392, // Helper->self, no cast, range 40+R circle
    DragonsLair = 14390, // Boss->self, no cast, single-target

    ElectrogeneticForce1 = 14399, // Boss->self, no cast, single-target
    ElectrogeneticForce2 = 14400, // ElectrogeneticForce->self, 2.0s cast, range 8 circle

    Enchain = 14401, // Boss->self, 5.0s cast, ???
    EpicStormsplitter = 14405, // Boss->self, 5.0s cast, range 40+R width 4 rect
    Fragility = 14378, // Inoshikacho->self, 3.0s cast, range 8 circle

    Gekko1 = 14384, // Boss/Embodiment->self, no cast, single-target
    Gekko2 = 14387, // Helper->players, no cast, range 5 circle

    GigaJump1 = 14396, // Embodiment->players, no cast, range 50 circle
    GigaJump2 = 14398, // Boss->players, no cast, range 50 circle

    HellsGate = 14402, // Boss->location, 20.0s cast, single-target
    Inoshikacho = 14377, // Boss->self, 3.0s cast, single-target

    Kasha1 = 14385, // Boss/Embodiment->self, no cast, single-target
    Kasha2 = 14388, // Helper->location, 4.0s cast, range ?-10 donut

    Masamune = 14403, // Boss->location, 2.5s cast, width 8 rect charge
    MettaGiri = 14376, // Boss->self, 3.0s cast, range 80 circle
    TinySong = 14389, // Boss->self, 5.0s cast, ???
    Unknown = 14410, // Helper->self, no cast, ???
    UnknownAbility = 14395, // Embodiment->self, no cast, single-target
    UnknownWeaponskill = 14379, // Boss->location, no cast, single-target

    Unveiling1 = 14380, // Boss->self, 3.0s cast, single-target
    Unveiling2 = 14381, // Boss->self, no cast, single-target

    Wakizashi = 14375, // Boss->player, no cast, single-target

    Yukikaze1 = 14383, // Boss->self, no cast, single-target
    Yukikaze2 = 14386, // Helper->self, 3.0s cast, range 44+R width 4 rect

    ZanmaZanmai = 14404, // Boss->self, 3.0s cast, range 80 circle

    Seasplitter1 = 14409, // Helper->self, 5.0s cast, range 21+R width 40 rect
    Seasplitter2 = 14406, // Helper->self, no cast, range 7+R width 40 rect
    Seasplitter3 = 14407, // Helper->self, no cast, range 7+R width 40 rect
    Seasplitter4 = 14408, // Helper->self, no cast, range 7+R width 40 rect
    MightyBlow = 14393 // Helper->player, no cast, single-target
}

public enum SID : uint
{
    Unveiled = 1620, // none->Boss, extra=0xC4
    Fetters = 668 // Boss->player, extra=0xEC4
}

public enum IconID : uint
{
    Icon144 = 144, // player
    DoritoStack = 55, // player
    Icon87 = 87, // player
    Icon5 = 5 // player
}

public enum TetherID : uint
{
    Tether57 = 57, // player->Boss
    Tether1 = 1, // player->Boss
    Tether81 = 81 // player->Boss
}

class DragonNight(BossModule module) : BossComponent(module)
{
    private DateTime _hintExpire;

    public override void OnActorPlayActionTimelineEvent(Actor actor, ushort id)
    {
        if (id == 0x008F && actor.OID == (uint)OID.DragonsHead)
            _hintExpire = WorldState.FutureTime(5.5f);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (WorldState.CurrentTime < _hintExpire)
            hints.Add("Raidwide after dragon heads leave arena");
    }
}

class DragonsLair(BossModule module) : Components.Exaflare(module, _rect)
{
    private static readonly AOEShapeRect _rect = new(3f, 3f);

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.DragonsHead)
        {
            Lines.Add(new() { Next = actor.Position, Advance = 3f * actor.Rotation.ToDirection(), Rotation = actor.Rotation, NextExplosion = WorldState.FutureTime(5.7f), TimeToMove = 0.6f, ExplosionsLeft = 20, MaxShownExplosions = 20 });
        }
    }

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        foreach (var line in Lines)
        {
            if (line.ExplosionsLeft > 0 && now >= line.NextExplosion)
                AdvanceLine(line, line.Next);
        }
        base.Update();
    }
}

class ElectrogeneticForce2(BossModule module) : Components.StandardAOEs(module, AID.ElectrogeneticForce2, _circle)
{
    private static readonly AOEShapeCircle _circle = new(8f);
    private const float _electrogeneticForce2Delay = 6.7f;
    public readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.ElectrogeneticForce)
            _aoes.Add(new(_circle, actor.Position, default, WorldState.FutureTime(_electrogeneticForce2Delay)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ElectrogeneticForce2)
            _aoes.Clear();
    }
}

class Enchain(BossModule module) : BossComponent(module)
{
    private readonly List<Actor> _targets = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if ((tether.ID == 1 || tether.ID == 57) && source.Type == ActorType.Player)
            _targets.Add(source);
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if ((tether.ID == 1 || tether.ID == 57) && source.Type == ActorType.Player)
            _targets.Remove(source);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets.Count > 0)
            hints.Add(_targets.Contains(actor) ? "You're about to be bound" : "Prepare to free bound players");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_targets.Contains(actor))
            hints.AddForbiddenZone(new AOEShapeCircle(20f).Distance(Module.PrimaryActor.Position, default), DateTime.MaxValue);

        foreach (var ironChain in Module.Enemies((uint)OID.IronChain))
            hints.SetPriority(ironChain, 1);
    }
}

class EpicStormsplitter(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _centerRect = new(40f, 2f, 1f);
    private static readonly AOEShapeRect _sideRect = new(40f, 10f, 1f);

    private readonly List<AOEInstance> _aoes = [];
    private DateTime _stormsplitterCastStart;
    private DateTime _seasplitterCastEnd;
    private Actor? _caster;
    private Angle _lockedRotation;
    private WPos _lockedPosition;
    private bool _sideAOEsDisplayed;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.EpicStormsplitter)
        {
            _caster = caster;
            _stormsplitterCastStart = WorldState.CurrentTime;
            _lockedRotation = caster.Rotation;
            _lockedPosition = caster.Position;

            _aoes.Add(new(_centerRect, _lockedPosition, _lockedRotation, _stormsplitterCastStart.AddSeconds(5f), ArenaColor.Danger));
        }
        else if (spell.Action.ID == (uint)AID.Seasplitter1)
        {
            _seasplitterCastEnd = WorldState.CurrentTime.AddSeconds(spell.TotalTime);

            if (!_sideAOEsDisplayed)
            {
                AddSideAOEs();
                _sideAOEsDisplayed = true;
            }
        }
    }

    private void AddSideAOEs()
    {
        var offset = _centerRect.HalfWidth + _sideRect.HalfWidth - 1.5f;
        var perp = _lockedRotation.ToDirection().OrthoR();

        _aoes.Add(new(_sideRect, _lockedPosition - perp * offset, _lockedRotation, _seasplitterCastEnd));
        _aoes.Add(new(_sideRect, _lockedPosition + perp * offset, _lockedRotation, _seasplitterCastEnd));
    }

    private void UpdateSideAOEColors()
    {
        for (var i = 0; i < _aoes.Count; ++i)
        {
            if (_aoes[i].Shape == _sideRect)
            {
                var aoe = _aoes[i];
                aoe.Color = ArenaColor.Danger;
                _aoes[i] = aoe;
            }
        }
    }

    public override void Update()
    {
        if (_caster == null)
            return;

        if (WorldState.CurrentTime >= _stormsplitterCastStart.AddSeconds(5f))
        {
            _aoes.RemoveAll(aoe => aoe.Shape == _centerRect);
            UpdateSideAOEColors();
        }

        if (_sideAOEsDisplayed && WorldState.CurrentTime >= _seasplitterCastEnd)
        {
            _aoes.RemoveAll(aoe => aoe.Shape == _sideRect);
            _sideAOEsDisplayed = false;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.EpicStormsplitter)
        {
            _aoes.RemoveAll(aoe => aoe.Shape == _centerRect);
        }
        else if (spell.Action.ID == (uint)AID.Seasplitter1)
        {
            _aoes.RemoveAll(aoe => aoe.Shape == _sideRect);
            _sideAOEsDisplayed = false;
        }
    }
}

class Fragility(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _circle = new(8f);
    private const float _fragilityDelay = 4.85f;
    public readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Inoshikacho)
            _aoes.Add(new(_circle, actor.Position, actor.Rotation, WorldState.FutureTime(_fragilityDelay)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Fragility)
            _aoes.Clear();
    }
}

class Gekko2(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _circle = new(5f);
    private readonly List<Actor> _targets = [];
    private readonly List<AOEInstance> _aoes = [];
    private const float _gekko2Delay = 4.165f;

    private bool _yukikazeActive;
    private DateTime _yukikazeExpiry;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        foreach (var t in _targets)
        {
            if (!t.IsDestroyed)
                _aoes.Add(new(_circle, t.Position, default, WorldState.FutureTime(_gekko2Delay)));
        }
        return _aoes;
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == 144)
            _targets.Add(actor);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Gekko2)
        {
            _targets.Clear();
            _aoes.Clear();
        }
    }

    public override void Update()
    {
        if (Module.Enemies((uint)OID.Embodiment).All(e => e.IsDeadOrDestroyed))
        {
            _targets.Clear();
            _aoes.Clear();
        }

        if (_yukikazeActive && WorldState.CurrentTime >= _yukikazeExpiry)
            _yukikazeActive = false;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets.Contains(actor))
            hints.Add("Spread out!");
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Yukikaze2 && !_yukikazeActive)
        {
            _yukikazeActive = true;
            _yukikazeExpiry = Module.CastFinishAt(spell, 3.5f);
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var aoe in ActiveAOEs(slot, actor))
        {
            var overlapCount = _targets
                .Where(t => !t.IsDeadOrDestroyed && t.InstanceID != actor.InstanceID)
                .Count(t => _circle.Check(t.Position, aoe.Origin));

            if (_circle.Check(actor.Position, aoe.Origin) && overlapCount >= 1 && !_yukikazeActive)
                hints.AddForbiddenZone(_circle.Distance(aoe.Origin, aoe.Rotation), aoe.Activation);
        }
    }
}

class GigaJump(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon87, null, 25f, 6f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.GigaJump1 or (uint)AID.GigaJump2)
            Spreads.Clear();
    }
}

class HellsGate(BossModule module) : BossComponent(module)
{
    private readonly List<Actor> _targets = [];
    private readonly List<Actor> _ironChains = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == 81 && source.Type == ActorType.Player)
            _targets.Add(source);
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == 81 && source.Type == ActorType.Player)
        {
            _targets.Remove(source);
            _ironChains.RemoveAll(chain => chain.IsDeadOrDestroyed);
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.IronChain)
            _ironChains.Add(actor);
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if (_targets.Count > 0)
        {
            _targets.Remove(actor);
            _ironChains.RemoveAll(chain => chain.IsDeadOrDestroyed);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets.Count > 0 && !_targets.Contains(actor))
            hints.Add("Kill the Iron Chain on bound players!");
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        foreach (var chain in _ironChains)
        {
            Arena.AddCircle(chain.Position, 1.5f, ArenaColor.Danger, 1.5f);
            Arena.Actor(chain, ArenaColor.Enemy);
        }
    }
}

class Kasha2(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeDonut _donut = new(2.9f, 10f);
    private const float _Kasha2Delay = 4.164f;
    public readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.Kasha2)
            _aoes.Add(new(_donut, spell.LocXZ, spell.Rotation, WorldState.FutureTime(_Kasha2Delay)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.Kasha2)
            _aoes.Clear();
    }
}

class T05YojimboStates : StateMachineBuilder
{
    public T05YojimboStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Fragility>()
            .ActivateOnEnter<MettaGiri>()
            .ActivateOnEnter<Yukikaze2>()
            .ActivateOnEnter<Gekko2>()
            .ActivateOnEnter<Kasha2>()
            .ActivateOnEnter<TinySong>()
            .ActivateOnEnter<DragonsLair>()
            .ActivateOnEnter<BitterEnd2>()
            .ActivateOnEnter<DragonNight>()
            .ActivateOnEnter<GigaJump>()
            .ActivateOnEnter<AmeNoMurakumo>()
            .ActivateOnEnter<ElectrogeneticForce2>()
            .ActivateOnEnter<Enchain>()
            .ActivateOnEnter<HellsGate>()
            .ActivateOnEnter<Masamune>()
            .ActivateOnEnter<ZanmaZanmai>()
            .ActivateOnEnter<EpicStormsplitter>();
    }
}

class MettaGiri(BossModule module) : Components.RaidwideCast(module, AID.MettaGiri);
class Yukikaze2(BossModule module) : Components.StandardAOEs(module, AID.Yukikaze2, new AOEShapeRect(44.5f, 2f));
class TinySong(BossModule module) : Components.StackTogether(module, (uint)IconID.DoritoStack, 5f, null, 1f);
class BitterEnd2(BossModule module) : Components.Cleave(module, AID.BitterEnd2, new AOEShapeCone(9.8f, 45f.Degrees()));
class AmeNoMurakumo(BossModule module) : Components.RaidwideCast(module, AID.AmeNoMurakumo);
class Masamune(BossModule module) : Components.ChargeAOEs(module, AID.Masamune, 4f);
class ZanmaZanmai(BossModule module) : Components.RaidwideCast(module, AID.ZanmaZanmai, "Raidwide drop to 1 hp");

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 595, NameID = 6089, Incomplete = true)]
public class T05Yojimbo(ModuleInit init) : BossModule(init, new(100f, 100f), new ArenaBoundsSquare(20f))
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.IronChain => 1,
                _ => 0
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Embodiment), ArenaColor.Enemy);
    }
}
