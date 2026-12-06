namespace BossMod.Heavensward.Alliance.A32FerdiadHollow;

public enum OID : uint
{
    Boss = 0x1928,
    FerdiadHollow = 0x192E,
    FerdiadsFool = 0x192D,
    AbyssalScythe = 0x194E,
    Aether = 0x192B,
    WailingAtomos = 0x1929,
    CursingAtomos = 0x192A,
    AetherialChakram = 0x192C,
    Unknown = 0x19AE,
    ElementalPuddle = 0x1EA245,
}

public enum AID : uint
{
    AutoAttack = 7319,
    Blackbolt = 7341,
    Blackfire1 = 7338,
    Blackfire2 = 7339,
    BlackWind = 7340,
    DeathScythe = 7345,
    Debilitator = 7334,
    Explosion = 7329,
    Explosion2 = 7330,
    Fire = 7212,
    Flameflow1 = 7335,
    Flameflow2 = 7336,
    Flameflow3 = 7337,
    Icefall = 7344,
    JestersJig1 = 7332,
    JestersJig2 = 7333,
    JestersReap = 7745,
    JestersReward = 7331,
    JongleursX = 7320,
    JugglingSphere = 7327,
    JugglingSphere2 = 7328,
    LuckyPierrot1 = 7342,
    LuckyPierrot2 = 7343,
    PetrifyingEye = 7779,
    Sleight = 7321,
    AtmosAOE1 = 7241,
    AtmosAOE2 = 7324,
    AtmosDonut = 7325,
    Unknown4 = 7326,
    Unknown5 = 7323,
    Unknown6 = 7766,
    Wormhole = 7322,
}

public enum SID : uint
{
    FleshWound = 264,
    VulnerabilityUp = 202,
    Weakness = 43,
    Transcendent = 418,
    FireResistanceDownII = 1137,
    BrinkOfDeath = 44,
    TheHeatOfBattle = 365,
    ReducedRates = 364,
    Petrification = 610,
    AreaOfInfluenceUp = 618,
    WaterResistanceDownII = 1157,
}

public enum IconID : uint
{
    Icon23 = 23,
    Icon62 = 62,
}

public enum TetherID : uint
{
    Tether1 = 1,
}

class A32FerdiadHollowStates : StateMachineBuilder
{
    public A32FerdiadHollowStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Blackbolt>()
            .ActivateOnEnter<BlackWind>()
            .ActivateOnEnter<Blackfire2>()
            .ActivateOnEnter<JestersJig>()
            .ActivateOnEnter<JestersReap>()
            .ActivateOnEnter<JestersReward>()
            .ActivateOnEnter<JongleursX>()
            .ActivateOnEnter<JugglingSphere>()
            .ActivateOnEnter<JugglingSphere2>()
            .ActivateOnEnter<LuckyPierrot2>()
            .ActivateOnEnter<WormholeExplosion>()
            .ActivateOnEnter<DebilitatorPuddles>()
            .ActivateOnEnter<Icefall>()
            .ActivateOnEnter<AbyssalScythe>()
            .ActivateOnEnter<PetrifyingEye>()
            .ActivateOnEnter<Flameflow1>()
            .ActivateOnEnter<LuckyPierrot1>()
            .ActivateOnEnter<Adds>();
    }
}

class Blackbolt(BossModule module) : Components.StackWithCastTargets(module, AID.Blackbolt, 6, 8);
class Blackfire2(BossModule module) : Components.StandardAOEs(module, AID.Blackfire2, 14f);
class JestersJig(BossModule module) : Components.RaidwideCastDelay(module, AID.JestersJig1, AID.JestersJig2, 2.0f);
class JestersReap(BossModule module) : Components.StandardAOEs(module, AID.JestersReap, new AOEShapeCone(13.4f, 60.Degrees()));
class JestersReward(BossModule module) : Components.StandardAOEs(module, AID.JestersReward, new AOEShapeCone(31.4f, 90.Degrees()));
class JongleursX(BossModule module) : Components.SingleTargetCast(module, AID.JongleursX);
class JugglingSphere(BossModule module) : Components.ChargeAOEs(module, AID.JugglingSphere, 3);
class JugglingSphere2(BossModule module) : Components.ChargeAOEs(module, AID.JugglingSphere2, 3);
class LuckyPierrot2(BossModule module) : Components.ChargeAOEs(module, AID.LuckyPierrot2, 3f);
class PetrifyingEye(BossModule module) : Components.CastGaze(module, AID.PetrifyingEye);
class Flameflow1(BossModule module) : Components.RaidwideCast(module, AID.Flameflow1);
class Icefall(BossModule module) : Components.StandardAOEs(module, AID.Icefall, 5f);
class AbyssalScythe(BossModule module) : Components.Voidzone(module, 4f, (uint)OID.AbyssalScythe);
class Adds(BossModule module) : Components.Adds(module, (uint)OID.FerdiadsFool);

class LuckyPierrot1(BossModule module) : Components.GenericAOEs(module, AID.LuckyPierrot1)
{
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void Update()
    {
        var cutoff = WorldState.CurrentTime.AddSeconds(-1f);
        for (var i = _aoes.Count - 1; i >= 0; --i)
        {
            if (_aoes[i].Activation < cutoff)
            {
                _aoes.RemoveAt(i);
            }
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.Unknown4 or (uint)AID.Unknown6)
        {
            var origin = caster.Position;
            var dir = spell.LocXZ - origin;
            _aoes.Add(new(new AOEShapeRect(dir.Length(), 3f), origin, Angle.FromDirection(dir), Module.CastFinishAt(spell, 0.8f)));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.Unknown4 or (uint)AID.Unknown6)
        {
            var count = _aoes.Count;
            for (var i = 0; i < count; ++i)
            {
                if (_aoes[i].Origin.AlmostEqual(caster.Position, 0.5f))
                {
                    if (_aoes[i].Activation > WorldState.FutureTime(1.5f))
                    {
                        _aoes.RemoveAt(i);
                    }
                    return;
                }
            }
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            var count = _aoes.Count;
            for (var i = 0; i < count; ++i)
            {
                if (_aoes[i].Origin.AlmostEqual(caster.Position, 1f))
                {
                    _aoes.RemoveAt(i);
                    return;
                }
            }
        }
    }
}

class BlackWind(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon23, AID.BlackWind, 5f, 5.3f);

class WormholeExplosion(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shapeCircle = new(20f);
    private static readonly AOEShapeDonut _shapeDonut = new(6f, 60f);
    private readonly List<(ulong id, bool isDonut, WPos pos, DateTime act)> _entries = [];
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        var count = _entries.Count;
        var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_entries);
        for (var i = 0; i < count; ++i)
        {
            ref readonly var e = ref span[i];
            _aoes.Add(new(e.isDonut ? _shapeDonut : _shapeCircle, e.pos, default, e.act));
        }
        return _aoes;
    }

    public override void Update()
    {
        var cutoff = WorldState.CurrentTime.AddSeconds(-2f);
        for (var i = _entries.Count - 1; i >= 0; --i)
        {
            if (_entries[i].act < cutoff)
                _entries.RemoveAt(i);
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.AtmosAOE2:
                _entries.Add((caster.InstanceID, false, spell.LocXZ, Module.CastFinishAt(spell, 3.5f)));
                break;
            case (uint)AID.AtmosDonut:
                _entries.Add((caster.InstanceID, true, spell.LocXZ, Module.CastFinishAt(spell, 3.5f)));
                break;
            case (uint)AID.Explosion:
                RemoveMatching(false, spell.LocXZ);
                _entries.Add((caster.InstanceID, false, spell.LocXZ, Module.CastFinishAt(spell)));
                break;
            case (uint)AID.Explosion2:
                RemoveMatching(true, spell.LocXZ);
                _entries.Add((caster.InstanceID, true, spell.LocXZ, Module.CastFinishAt(spell)));
                break;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.Explosion or (uint)AID.Explosion2)
        {
            for (var i = _entries.Count - 1; i >= 0; --i)
            {
                if (_entries[i].id == caster.InstanceID)
                    _entries.RemoveAt(i);
            }
            ++NumCasts;
        }
    }

    private void RemoveMatching(bool isDonut, WPos pos)
    {
        for (var i = _entries.Count - 1; i >= 0; --i)
        {
            var e = _entries[i];
            if (e.isDonut == isDonut && e.pos.InCircle(pos, 10f))
                _entries.RemoveAt(i);
        }
    }
}

class DebilitatorPuddles(BossModule module) : BossComponent(module)
{
    private readonly List<(ulong id, WPos pos, bool isWater)> _puddles = [];

    private static bool? NeedFlipWater(Actor actor)
    {
        if (actor.FindStatus((uint)SID.WaterResistanceDownII) != null)
            return true;
        if (actor.FindStatus((uint)SID.FireResistanceDownII) != null)
            return false;
        return null;
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID != (uint)OID.ElementalPuddle)
            return;
        if (state == 0x00040008)
        {
            for (var i = _puddles.Count - 1; i >= 0; --i)
            {
                if (_puddles[i].id == actor.InstanceID)
                    _puddles.RemoveAt(i);
            }
            return;
        }
        bool? water = state switch
        {
            0x00400080 or 0x01000200 => true,
            0x00100020 or 0x04000800 => false,
            _ => null
        };
        if (water is not bool isWater)
            return;
        for (var i = 0; i < _puddles.Count; ++i)
        {
            if (_puddles[i].id == actor.InstanceID)
            {
                _puddles[i] = (actor.InstanceID, actor.Position, isWater);
                return;
            }
        }
        _puddles.Add((actor.InstanceID, actor.Position, isWater));
    }

    public override void Update()
    {
        for (var i = _puddles.Count - 1; i >= 0; --i)
        {
            var a = WorldState.Actors.Find(_puddles[i].id);
            if (a == null || a.IsDestroyed)
                _puddles.RemoveAt(i);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (NeedFlipWater(pc) is not bool targetWater)
            return;
        for (var i = 0; i < _puddles.Count; ++i)
        {
            if (_puddles[i].isWater == targetWater)
                Arena.AddCircle(_puddles[i].pos, 2.5f, ArenaColor.Safe);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (NeedFlipWater(actor) is not bool targetWater)
            return;
        for (var i = 0; i < _puddles.Count; ++i)
        {
            if (_puddles[i].isWater == targetWater)
            {
                hints.Add(targetWater ? "Flip Blue (Water) circles to Red!" : "Flip Red (Fire) circles to Blue!");
                break;
            }
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 220, NameID = 5509, Incomplete = true)]
public class A32FerdiadHollow(ModuleInit init) : BossModule(init, new(-350, 225), new ArenaBoundsCircle(30))
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.FerdiadsFool => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.FerdiadsFool), ArenaColor.Enemy);
    }
}
