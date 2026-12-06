namespace BossMod.Heavensward.Alliance.A31DeathgazeHollow;

public enum OID : uint
{
    Boss = 0x190F,
    Helper = 0x1911,
    FierceWind = 0x1912,
    VoidSprite = 0x1910,
    Actor1ea2e7 = 0x1EA2E7,
    Actor1ea273 = 0x1EA273,
    IceCrystal1 = 0x1EA233,
    IceCrystal2 = 0x1EA234,
    IceCrystal3 = 0x1EA235,
    IceCrystal4 = 0x1EA236,
    IceCrystal5 = 0x1EA237,
    IceCrystal6 = 0x1EA238,
    DeathSquare1 = 0x1EA239,
    DeathSquare2 = 0x1EA23A,
    DeathSquare3 = 0x1EA23B,
    DeathSquare4 = 0x1EA23C,
    DeathSquare5 = 0x1EA23D,
    DeathSquare6 = 0x1EA23E,
    DeathSquare7 = 0x1EA23F,
    DeathSquare8 = 0x1EA240,
}

public enum AID : uint
{
    Benediction = 6844,
    BitingWind = 7317,
    BoltOfDarkness1 = 7302,
    BoltOfDarkness2 = 7303,
    BoltOfDarkness3 = 7315,
    DarkII = 7318,
    Doomsay = 7301,
    Doomsay2 = 7300,
    Ruin = 2214,
    SpikeOfDarkness = 7761,
    VoidAeroII = 7308,
    VoidAeroII3 = 7288,
    VoidAeroIII1 = 7290,
    VoidAeroIII2 = 7291,
    VoidAeroIIIAOE = 7309,
    VoidAeroIIV = 7289,
    VoidAeroIVKB1 = 7292,
    VoidAeroIVKB2 = 7293,
    Unknown3 = 7310,
    VoidAeroIV2 = 7311,
    VoidBlizzardIII1 = 7284,
    VoidBlizzardIII2 = 7285,
    VoidBlizzardIIIAOE = 7306,
    VoidBlizzardIV1 = 7286,
    VoidBlizzardIV2 = 7287,
    VoidBlizzardIVAOE = 7307,
    VoidDeath = 7312,
    VoidDeathKB = 7313,
    VoidDeathKB2 = 7314,
    VoidDeath3 = 7294,
    Unknown4 = 7297,
    VoidDeathIV1 = 7298,
    VoidDeathIV2 = 7299,
    VoidDeathVisual = 7295,
}

public enum SID : uint
{
    Frostbite = 268,
    Doom = 910,
    Windburn = 269,
    Bleeding = 273,
    Heavy = 1107,
}

public enum IconID : uint
{
    WindSpread = 70,
}

class A31DeathgazeHollowStates : StateMachineBuilder
{
    public A31DeathgazeHollowStates(A31DeathgazeHollow module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DarkII>()
            .ActivateOnEnter<BoltOfDarkness3>()
            .ActivateOnEnter<Benediction>()
            .ActivateOnEnter<VoidDeath>()
            .ActivateOnEnter<VoidDeathPull>()
            .ActivateOnEnter<VoidDeathIV>()
            .ActivateOnEnter<VoidAeroII>()
            .ActivateOnEnter<FierceWind>()
            .ActivateOnEnter<VoidAeroIIIAOE>()
            .ActivateOnEnter<VoidBlizzardIIIAOE>()
            .ActivateOnEnter<VoidBlizzardIVAOE>()
            .ActivateOnEnter<VoidAeroIV>()
            .ActivateOnEnter<Unknown3>()
            .ActivateOnEnter<Doomsay>()
            .ActivateOnEnter<Doomsay2>()
            .ActivateOnEnter<Adds>();
    }
}

class DarkII(BossModule module) : Components.StandardAOEs(module, AID.DarkII, new AOEShapeCone(50, 30.Degrees()));
class BoltOfDarkness3(BossModule module) : Components.StandardAOEs(module, AID.BoltOfDarkness3, new AOEShapeRect(31.5f, 10));
class Benediction(BossModule module) : Components.StandardAOEs(module, AID.Benediction, 6f);
class VoidDeath(BossModule module) : Components.StandardAOEs(module, AID.VoidDeath, 10);
class VoidAeroII(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.WindSpread, AID.VoidAeroII, 5f, 5.9f);
class VoidAeroIIIAOE(BossModule module) : Components.StandardAOEs(module, AID.VoidAeroIIIAOE, 10f);
class VoidBlizzardIIIAOE(BossModule module) : Components.StandardAOEs(module, AID.VoidBlizzardIIIAOE, new AOEShapeCone(60f, 10f.Degrees()));
class VoidBlizzardIVAOE(BossModule module) : Components.ProximityAOEs(module, AID.VoidBlizzardIVAOE, 18f);
class Unknown3(BossModule module) : Components.KnockbackFromCastTarget(module, AID.Unknown3, 20f);
class Doomsay(BossModule module) : Components.RaidwideCast(module, AID.Doomsay, "Raidwide + Doom (esuna!)");
class Doomsay2(BossModule module) : Components.RaidwideCast(module, AID.Doomsay2, "Raidwide + Doom (esuna!)");
class Adds(BossModule module) : Components.Adds(module, (uint)OID.VoidSprite);

// pushes 37y along the cast's facing; an ice crystal ahead of the player stops it (BMR used safe walls, vbm has none,
// so a player with a crystal within 2y of their push line is treated as covered and the AI is sent behind one)
class VoidAeroIV(BossModule module) : Components.Knockback(module, AID.VoidAeroIV2, stopAtWall: false)
{
    private readonly List<Actor> _crystals = [];
    private (WPos pos, Angle rot, DateTime act)? _kb;

    private bool Covered(WPos pos, WDir dir) => _crystals.Any(c => (c.Position - pos).Dot(dir) > 0f && Math.Abs((c.Position - pos).Dot(dir.OrthoL())) <= 2f);

    public override IEnumerable<Source> Sources(int slot, Actor actor)
    {
        if (_kb is var (pos, rot, act) && !Covered(actor.Position, rot.ToDirection()))
            yield return new(pos, 37f, act, null, rot, Kind.DirForward);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_kb is not var (_, rot, act))
            return;
        if (_crystals.Count == 0)
        {
            base.AddAIHints(slot, actor, assignment, hints);
            return;
        }
        var back = (rot + 180f.Degrees()).ToDirection();
        hints.AddForbiddenZone(ShapeDistance.Union([.. _crystals.Select(c => ShapeDistance.Rect(c.Position + 0.5f * back, back, 60f, 0f, 1.5f))]).Inverted(true), act);
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID is (uint)OID.IceCrystal1 or (uint)OID.IceCrystal2 or (uint)OID.IceCrystal3 or (uint)OID.IceCrystal4 or (uint)OID.IceCrystal5 or (uint)OID.IceCrystal6)
        {
            if (state == 0x00040008 && !_crystals.Contains(actor))
                _crystals.Add(actor);
            else if (state == 0x00010002)
                _crystals.Remove(actor);
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _kb = (spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _kb = null;
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        for (var i = 0; i < _crystals.Count; ++i)
            Arena.AddCircle(_crystals[i].Position, 2f, ArenaColor.Safe);
        base.DrawArenaForeground(pcSlot, pc);
    }
}

class VoidDeathPull(BossModule module) : Components.Knockback(module, AID.VoidDeathKB2, stopAtWall: true)
{
    private WPos _origin;
    private DateTime _nextPull;
    private int _pullsLeft;

    public override IEnumerable<Source> Sources(int slot, Actor actor)
    {
        if (_pullsLeft > 0)
            yield return new(_origin, 10f, _nextPull, Kind: Kind.TowardsOrigin);
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.VoidDeath)
        {
            _origin = spell.LocXZ;
            _nextPull = WorldState.FutureTime(1.1f);
            _pullsLeft = 2;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID == (uint)AID.VoidDeathKB && _pullsLeft > 0)
        {
            _pullsLeft = 1;
            _nextPull = WorldState.FutureTime(5f);
        }
        else if (spell.Action.ID == (uint)AID.VoidDeathKB2)
        {
            _pullsLeft = 0;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.VoidDeath)
            _pullsLeft = 0;
    }
}

class VoidDeathIV(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _shape = new(7.5f, 7.5f, 7.5f);
    private readonly List<(ulong id, WPos pos, DateTime act)> _squares = [];
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        var count = _squares.Count;
        var span = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(_squares);
        for (var i = 0; i < count; ++i)
        {
            ref readonly var s = ref span[i];
            _aoes.Add(new(_shape, s.pos, default, s.act));
        }
        return _aoes;
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID is (uint)OID.DeathSquare1 or (uint)OID.DeathSquare2 or (uint)OID.DeathSquare3 or (uint)OID.DeathSquare4 or (uint)OID.DeathSquare5 or (uint)OID.DeathSquare6 or (uint)OID.DeathSquare7 or (uint)OID.DeathSquare8)
        {
            if (state == 0x00100020)
                _squares.Add((actor.InstanceID, actor.Position, WorldState.FutureTime(4.4f)));
            else if (state is 0x00040010 or 0x00010002)
            {
                for (var i = _squares.Count - 1; i >= 0; --i)
                {
                    if (_squares[i].id == actor.InstanceID)
                        _squares.RemoveAt(i);
                }
            }
        }
    }
}

class FierceWind(BossModule module) : Components.Voidzone(module, 4f, (uint)OID.FierceWind, a => a.IsDead);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 220, NameID = 5507, Incomplete = true)]
public class A31DeathgazeHollow(ModuleInit init) : BossModule(init, new(300, 410), new ArenaBoundsRect(30, 15))
{
    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.VoidSprite => 2,
                (uint)OID.Boss => 0,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.VoidSprite), ArenaColor.Enemy);
    }
}
