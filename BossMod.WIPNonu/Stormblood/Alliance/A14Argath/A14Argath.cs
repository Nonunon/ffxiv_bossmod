namespace BossMod.Stormblood.Alliance.A14Argath;

public enum OID : uint
{
    LinaMewrilah = 0x23E,
    ArgathThadalfus = 0x18D6,
    Boss = 0x1F97,
    Heartless = 0x1F98,
    Shade = 0x1F99,
    ShardOfEmptiness = 0x1F9A,
    JudgmentBladeTile = 0x1EA7ED,
    TrepidationTower = 0x1EA7EC,
}

public enum AID : uint
{
    AutoAttack = 870,
    Coldblood1 = 9765,
    Coldblood2 = 9767,

    CripplingBlow = 9773,
    CrushWeapon1 = 9768,
    CrushWeapon2 = 10003,

    DarkUltima = 9760,
    EmptySoul = 9759,
    FireIV = 9774,
    GnawingDread = 9761,
    Heartless = 9778,
    JudgmentBlade = 9769,

    MaskOfLies = 9753,
    MaskOfTruth = 9754,

    RailOfTheRat = 9764,
    RailOfTheRooster = 9763,
    RoyalBlood = 9758,
    SelfDetonate = 9775,
    Soulfix = 9770,
    TheWord = 9376,
    Trepidation = 9762,
    UnholySacrifice = 9776,
    Unknown1 = 9995,
    Unknown2 = 9777,

    Unrelenting1 = 9771,
    Unrelenting2 = 9772,

    Coldblood = 9766,
}

public enum SID : uint
{
    Invincibility = 1570,
    Weakness = 43,
    TheHeatOfBattle = 365,
    ReducedRates = 364,
    Unnerved = 1426,
    DivineCommandmentFlee = 1424,
    DivineCommandmentTurn = 1425,
    TheUpholder = 1446,
    Bleeding = 642,
    Transcendent = 418,
    TheDeceiver = 1445,
    TemporaryMisdirection = 1422,
    Craven = 1421,
    Transfiguration = 1459,
    BrinkOfDeath = 44,
}

public enum IconID : uint
{
    Icon381 = 381,
    Icon123 = 123,
    Icon124 = 124,
    Icon125 = 125,
}

public enum TetherID : uint
{
    Tether17 = 17,
    Tether1 = 1,
}

class A14ArgathStates : StateMachineBuilder
{
    public A14ArgathStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CripplingBlow>()
            .ActivateOnEnter<DarkUltima>()
            .ActivateOnEnter<FireIV>()
            .ActivateOnEnter<UnholySacrifice>()
            .ActivateOnEnter<Coldblood2>()
            .ActivateOnEnter<ColdbloodDonut>()
            .ActivateOnEnter<ColdbloodProximity>()
            .ActivateOnEnter<GnawingDread>()
            .ActivateOnEnter<CrushWeapon2>()
            .ActivateOnEnter<JudgmentBlade>()
            .ActivateOnEnter<Trepidation>()
            .ActivateOnEnter<ShadeTether>()
            .ActivateOnEnter<Soulfix>()
            .ActivateOnEnter<Heartless>()
            .ActivateOnEnter<Unrelenting2>()
            .ActivateOnEnter<SelfDetonate>()
            .ActivateOnEnter<DivineCommandmentFlee>()
            .ActivateOnEnter<DivineCommandmentTurn>()
            .ActivateOnEnter<Adds>();
    }
}

class CripplingBlow(BossModule module) : Components.SingleTargetCast(module, AID.CripplingBlow);
class DarkUltima(BossModule module) : Components.RaidwideCast(module, AID.DarkUltima);
class FireIV(BossModule module) : Components.RaidwideCast(module, AID.FireIV);
class UnholySacrifice(BossModule module) : Components.RaidwideCast(module, AID.UnholySacrifice);
class Coldblood2(BossModule module) : Components.RaidwideCast(module, AID.Coldblood2);
class ColdbloodDonut(BossModule module) : Components.StandardAOEs(module, AID.Coldblood, new AOEShapeDonut(6f, 66f));
class ColdbloodProximity(BossModule module) : Components.StandardAOEs(module, AID.Coldblood2, 30f);
class GnawingDread(BossModule module) : Components.CastHint(module, AID.GnawingDread, "Applies temporary misdirection")
{
    private BitMask _misdirected;

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.TemporaryMisdirection)
            _misdirected.Set(Raid.FindSlot(actor.InstanceID));
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.TemporaryMisdirection)
            _misdirected.Clear(Raid.FindSlot(actor.InstanceID));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_misdirected[slot])
            hints.AddSpecialMode(AIHints.SpecialMode.Misdirection, default);
    }
}
class CrushWeapon2(BossModule module) : Components.StandardAOEs(module, AID.CrushWeapon2, 6f);
class Soulfix(BossModule module) : Components.StandardAOEs(module, AID.Soulfix, 12f);
class Heartless(BossModule module) : Components.StandardAOEs(module, AID.Heartless, new AOEShapeRect(61f, 5.5f));
class Unrelenting2(BossModule module) : Components.StandardAOEs(module, AID.Unrelenting2, new AOEShapeCone(60.5f, 7.5f.Degrees()));
class SelfDetonate(BossModule module) : Components.StandardAOEs(module, AID.SelfDetonate, 7.6f);

class JudgmentBlade(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _shape = new(5.5f, 5.5f, 5.5f);
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.JudgmentBladeTile)
            return;

        if (state == 0x00040008u)
        {
            var pos = actor.Position;
            var count = _aoes.Count;
            for (var i = 0; i < count; ++i)
            {
                if (_aoes[i].Origin.AlmostEqual(pos, 1f))
                    return;
            }
            _aoes.Add(new(_shape, pos, default, WorldState.CurrentTime));
        }
        else if (state == 0x00010040u)
        {
            for (var i = _aoes.Count - 1; i >= 0; --i)
            {
                if (_aoes[i].Origin.AlmostEqual(actor.Position, 1f))
                    _aoes.RemoveAt(i);
            }
        }
    }
}

class Trepidation(BossModule module) : Components.GenericTowers(module)
{
    // BMR lights a tower on an event object state change (EObjSetState 0x0C/0x14) that vbm doesn't record;
    // untested stand-in: every visible tower object becomes a tower when Trepidation is cast
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Trepidation)
        {
            foreach (var t in Module.Enemies((uint)OID.TrepidationTower).Where(t => t.EventState != 7))
                if (!Towers.Any(x => x.Position.AlmostEqual(t.Position, 1f)))
                    Towers.Add(new(t.Position, 5f, 1, 1, default, WorldState.FutureTime(9.7f)));
        }
        else if (spell.Action.ID is (uint)AID.RailOfTheRat or (uint)AID.RailOfTheRooster)
        {
            ++NumCasts;
            var i = Towers.FindIndex(t => t.Position.AlmostEqual(caster.Position, 2f));
            if (i >= 0)
                Towers.RemoveAt(i);
        }
    }

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        for (var i = Towers.Count - 1; i >= 0; --i)
        {
            if (now > Towers[i].Activation.AddSeconds(2f))
                Towers.RemoveAt(i);
        }
    }
}

class ShadeTether(BossModule module) : BossComponent(module)
{
    private readonly List<(Actor source, Actor target, bool enemyPair)> _tethers = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (source.OID != (uint)OID.Shade || tether.ID is not ((uint)TetherID.Tether1 or (uint)TetherID.Tether17))
            return;
        if (WorldState.Actors.Find(tether.Target) is not { } target)
            return;

        var enemyPair = tether.ID == (uint)TetherID.Tether1;
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (s, t, ep) = _tethers[i];
            if (ep == enemyPair && ((s == source && t == target) || (enemyPair && s == target && t == source)))
                return;
        }
        _tethers.Add((source, target, enemyPair));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID is not ((uint)TetherID.Tether1 or (uint)TetherID.Tether17))
            return;

        var enemyPair = tether.ID == (uint)TetherID.Tether1;
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (s, t, ep) = _tethers[i];
            if (ep == enemyPair && (s == source || (enemyPair && t == source)))
                _tethers.RemoveAt(i);
        }
    }

    public override void Update()
    {
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (source, target, _) = _tethers[i];
            if (source.IsDeadOrDestroyed || target.IsDeadOrDestroyed)
                _tethers.RemoveAt(i);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (source, target, _) = _tethers[i];
            Arena.AddLine(source.Position, target.Position, ArenaColor.Danger);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var separateWarn = false;
        var playerWarn = false;
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (source, target, enemyPair) = _tethers[i];
            if (enemyPair)
            {
                if (source.TargetID == actor.InstanceID || target.TargetID == actor.InstanceID)
                    separateWarn = true;
            }
            else if (target == actor)
            {
                playerWarn = true;
            }
        }
        if (separateWarn)
            hints.Add("Separate tethered Shades!");
        if (playerWarn)
            hints.Add("Shade tethered to you!", false);
    }
}

class DivineCommandmentFlee(BossModule module) : Components.StayMove(module)
{
    private bool _truth;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.MaskOfTruth)
            _truth = true;
        else if (spell.Action.ID == (uint)AID.MaskOfLies)
            _truth = false;
    }

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.DivineCommandmentFlee && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0 && slot < PlayerStates.Length)
            PlayerStates[slot] = new(_truth ? Requirement.Move : Requirement.Stay, status.ExpireAt);
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.DivineCommandmentFlee && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0 && slot < PlayerStates.Length)
            PlayerStates[slot] = default;
    }
}

class DivineCommandmentTurn(BossModule module) : Components.GenericGaze(module)
{
    private bool _truth;
    private readonly DateTime[] _activations = new DateTime[PartyState.MaxAllies];
    private readonly Eye[] _eyes = new Eye[1];

    public override IEnumerable<Eye> ActiveEyes(int slot, Actor actor)
    {
        if (slot < 0 || slot >= _activations.Length || _activations[slot] == default)
            return [];
        Inverted = !_truth;
        _eyes[0] = new(Module.PrimaryActor.Position, _activations[slot]);
        return _eyes;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.MaskOfTruth)
            _truth = true;
        else if (spell.Action.ID == (uint)AID.MaskOfLies)
            _truth = false;
    }

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.DivineCommandmentTurn && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0 && slot < _activations.Length)
            _activations[slot] = status.ExpireAt;
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.DivineCommandmentTurn && Raid.FindSlot(actor.InstanceID) is var slot && slot >= 0 && slot < _activations.Length)
            _activations[slot] = default;
    }
}

class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Shade, (uint)OID.ShardOfEmptiness]);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 281, NameID = 6925, Incomplete = true)]
public class A14Argath(ModuleInit init) : BossModule(init, new(106f, -386f), new ArenaBoundsSquare(25.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Shade), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.ShardOfEmptiness), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Boss => 0,
                _ => 1
            };
        }
    }
}
