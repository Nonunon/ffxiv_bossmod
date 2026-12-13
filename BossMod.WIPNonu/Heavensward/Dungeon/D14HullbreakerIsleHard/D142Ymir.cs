namespace BossMod.Heavensward.Dungeon.D14HullbreakerIsleHard.D142Ymir;

public enum OID : uint
{
    Boss = 0x1643,
    YmirIce = 0x1644,
    Icicle = 0x1645,
    Helper = 0x1679,
    Slime = 0x1EA0D7
}

public enum AID : uint
{
    AutoAttack = 872,

    Submerge = 6113,
    Emerge = 6114,
    HeadSnatch = 6123,
    BlanketThunder = 6124,
    LightningChain = 6125,
    ExcretionVisual = 6115,
    Excretion = 6116,
    MegavoltVisual = 6118,
    Megavolt = 6117,
    FlashFreeze = 6119,
    IcebergVisual = 6120,
    Iceberg = 6121,
    Shardstorm = 6122
}

public enum SID : uint
{
    Fetters = 901,
    ThinIce = 911,
    LightningChain = 1077,
    VulnerabilityUp = 64
}

public enum IconID : uint
{
    Megavolt = 23,
    Iceberg = 67
}

public enum TetherID : uint
{
    LightningChain = 50
}

// TODO: HeadSnatch (BMR Cleave) not ported
class BlanketThunder(BossModule module) : Components.RaidwideCast(module, AID.BlanketThunder);
class FlashFreeze(BossModule module) : Components.RaidwideCast(module, AID.FlashFreeze);
// the tether breaks once the pair is about 14-15y apart
class LightningChain(BossModule module) : Components.Chains(module, (uint)TetherID.LightningChain, AID.LightningChain)
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Partners[slot].Partner is Actor partner)
            hints.AddForbiddenZone(ShapeDistance.Circle(partner.Position, 15.5f), WorldState.FutureTime(3));
    }
}
class Excretion(BossModule module) : Components.StandardAOEs(module, AID.Excretion, 3f);
class Iceberg(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Iceberg, AID.Iceberg, 6f, 5.4f);
// TODO: ThinIce (BMR ThinIce) not ported

// marked players stand in a slime puddle: the Fetters it gives makes them immune to the hit 9.2s after the icon
class Megavolt(BossModule module) : BossComponent(module)
{
    private readonly IReadOnlyList<Actor> _slimes = module.Enemies(OID.Slime);
    private BitMask _targets;
    private DateTime _activation;
    private const float SlimeRadius = 2.5f;

    private IEnumerable<Actor> ActiveSlimes => _slimes.Where(s => s.EventState != 7);

    // each marked player without Fetters takes the nearest slime nobody before them took
    private Actor? AssignedSlime(int slot)
    {
        var slimes = ActiveSlimes.ToList();
        foreach (var (s, p) in Raid.WithSlot())
        {
            if (!_targets[s] || p.FindStatus(SID.Fetters) != null)
                continue;
            var best = slimes.MinBy(x => (x.Position - p.Position).LengthSq());
            if (s == slot)
                return best;
            if (best != null)
                slimes.Remove(best);
        }
        return null;
    }

    public override void Update()
    {
        if (_targets.Any() && WorldState.CurrentTime > _activation.AddSeconds(3))
            _targets.Reset();
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Megavolt && Raid.TryFindSlot(actor.InstanceID, out var slot))
        {
            _targets.Set(slot);
            _activation = WorldState.FutureTime(9.2f);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.Megavolt && Raid.TryFindSlot(spell.MainTargetID, out var slot))
            _targets.Clear(slot);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets[slot] && actor.FindStatus(SID.Fetters) == null)
            hints.Add("Stand in a slime puddle!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (actor.FindStatus(SID.Fetters) != null)
            return;
        if (_targets[slot])
        {
            if (AssignedSlime(slot) is Actor slime)
                hints.GoalZones.Add(AIHints.GoalSingleTarget(slime.Position, 1.5f, 10));
            return;
        }
        foreach (var s in ActiveSlimes)
            hints.AddForbiddenZone(ShapeDistance.Circle(s.Position, SlimeRadius + 0.5f));
        foreach (var (s, p) in Raid.WithSlot().Exclude(slot))
            if (_targets[s])
                hints.AddForbiddenZone(ShapeDistance.Circle(p.Position, 3.5f), _activation);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        foreach (var s in ActiveSlimes)
            Arena.ZoneCircle(s.Position, SlimeRadius, _targets[pcSlot] ? ArenaColor.SafeFromAOE : ArenaColor.AOE);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var (s, p) in Raid.WithSlot())
            if (_targets[s])
                Arena.AddCircle(p.Position, 3, ArenaColor.Danger);
    }
}

class Shardstorm(BossModule module) : Components.GenericAOEs(module, AID.Shardstorm)
{
    private readonly List<(Actor icicle, DateTime activation)> _icicles = [];
    private static readonly AOEShapeCircle _shape = new(15);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _icicles.Select(i => new AOEInstance(_shape, i.icicle.Position, default, i.activation));

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Icicle)
            _icicles.Add((actor, WorldState.FutureTime(9.8f)));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            var i = _icicles.FindIndex(i => i.icicle == caster);
            if (i >= 0)
                _icicles[i] = (caster, Module.CastFinishAt(spell));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _icicles.RemoveAll(i => i.icicle == caster);
        }
    }

    public override void OnActorDestroyed(Actor actor) => _icicles.RemoveAll(i => i.icicle == actor);
}

class D142YmirStates : StateMachineBuilder
{
    public D142YmirStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BlanketThunder>()
            .ActivateOnEnter<FlashFreeze>()
            .ActivateOnEnter<LightningChain>()
            .ActivateOnEnter<Excretion>()
            .ActivateOnEnter<Iceberg>()
            .ActivateOnEnter<Shardstorm>()
            .ActivateOnEnter<Megavolt>()
            .Raw.Update = () => AnyDead(module, (uint)OID.Boss) || AnyDead(module, (uint)OID.YmirIce);
    }

    private static bool AnyDead(BossModule module, uint oid)
    {
        var enemies = module.Enemies(oid);
        var count = enemies.Count;
        for (var i = 0; i < count; ++i)
        {
            if (enemies[i].IsDead)
            {
                return true;
            }
        }
        return false;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 172, NameID = 4911, Incomplete = true)]
public class D142Ymir(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos[] vertices = [new(-80f, -104.1f), new(-76.4f, -103.7f), new(-72.8f, -104.3f), new(-71.2f, -105.1f), new(-67.2f, -108.7f), new(-66.2f, -110.2f),
        new(-65.8f, -112.1f), new(-63.4f, -114.4f), new(-61.6f, -117.3f), new(-62.1f, -119.2f), new(-61.4f, -120.7f), new(-61.4f, -129f), new(-61.6f, -130.7f), new(-64f, -133.2f),
        new(-66f, -138f), new(-69.9f, -141.5f), new(-76.5f, -143.6f), new(-80f, -143.3f), new(-83.2f, -142.3f), new(-90f, -141.3f), new(-93f, -139.5f), new(-94.1f, -138.1f),
        new(-97.1f, -135.9f), new(-99.7f, -133.2f), new(-98.8f, -130.8f), new(-99.5f, -114.9f), new(-98.2f, -113.5f), new(-96.1f, -112.7f), new(-94.2f, -109.8f), new(-88.7f, -105.3f),
        new(-87f, -104.8f), new(-85.1f, -104.9f), new(-81.8f, -103.9f)];
    private static readonly WPos ArenaCenter = new(-80.55f, -123.65f);
    private static readonly ArenaBoundsCustom arena = new(21.4f, new PolygonClipper().Simplify(new(vertices.Select(v => v - ArenaCenter))));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actors(Enemies((uint)OID.Boss), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.YmirIce), ArenaColor.Enemy);
    }
}
