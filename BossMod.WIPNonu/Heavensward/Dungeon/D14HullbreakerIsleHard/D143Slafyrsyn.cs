namespace BossMod.Heavensward.Dungeon.D14HullbreakerIsleHard.D143Slafyrsyn;

public enum OID : uint
{
    Boss = 0x1646,
    Mistbeard = 0x1647,
    FiresandKeg = 0x1649,
    TreasureCoffer = 0x167A,
    PotionChest = 0x1EA0D9,
    BombChest = 0x1EA0DA
}

public enum AID : uint
{
    AutoAttackSlafyrsyn = 870,
    AutoAttackMistbeard = 873,

    GaladionRam = 6129,
    Maelstrike = 6130,
    GhomoroSplitterVisual = 6131,
    GhomoroSplitter = 6132,
    SpreadShot = 6133,
    LegGraze = 6134,
    GrenadoShot = 6135,
    PoisonMist = 6136,
    BulletHell = 6137,
    Theriac = 6138,
    BlastTrap = 6139,
    FiresandKegs = 6140,
    Explosion = 6141,
    LeadShot = 6142
}

public enum SID : uint
{
    DirtyVenom = 1067,
    Heavy = 1107
}

public enum IconID : uint
{
    Target = 1
}

class GaladionRam(BossModule module) : Components.Cleave(module, AID.GaladionRam, new AOEShapeCone(20.6f, 45f.Degrees()));
class GhomoroSplitter(BossModule module) : Components.StandardAOEs(module, AID.GhomoroSplitter, 4f);
class SpreadShot(BossModule module) : Components.Cleave(module, AID.SpreadShot, new AOEShapeCone(8.6f, 45f.Degrees()), (uint)OID.Mistbeard);
class BulletHell(BossModule module) : Components.RaidwideCast(module, AID.BulletHell);
class GrenadoShot(BossModule module) : Components.StandardAOEs(module, AID.GrenadoShot, 5f);
// TODO: Heavy was a BMR CleansableDebuff; vbm has no such component

// crosshair on a player (kegs get the same icon), Grenado Shot lands on them 11s later
class GrenadoShotBait(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeCircle(5), (uint)IconID.Target, AID.GrenadoShot, 11, true)
{
    public override Actor? BaitSource(Actor target) => target.Type == ActorType.Player ? Module.Enemies(OID.Mistbeard).FirstOrDefault() : null;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.GrenadoShot)
            CurrentBaits.Clear();
    }
}

class FiresandKegs(BossModule module) : Components.GenericAOEs(module, AID.Explosion)
{
    private readonly Dictionary<ulong, DateTime> _marked = [];
    private static readonly AOEShapeCircle _shape = new(10);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var (id, activation) in _marked)
            if (WorldState.Actors.Find(id) is { IsDead: false } keg)
                yield return new(_shape, keg.Position, default, activation);
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Target && (OID)actor.OID == OID.FiresandKeg)
            _marked[actor.InstanceID] = WorldState.FutureTime(7);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _marked.Remove(caster.InstanceID);
        }
        else if ((AID)spell.Action.ID == AID.LeadShot)
        {
            _marked[spell.MainTargetID] = WorldState.FutureTime(1.6f);
        }
    }

    public override void OnActorDestroyed(Actor actor) => _marked.Remove(actor.InstanceID);
}

// Poison Mist: potion chests each cure one player, bomb chests explode
class TreasureChests(BossModule module) : BossComponent(module)
{
    private readonly IReadOnlyList<Actor> _potions = module.Enemies(OID.PotionChest);
    private readonly IReadOnlyList<Actor> _bombs = module.Enemies(OID.BombChest);
    private readonly HashSet<ulong> _used = [];
    private const float BombRadius = 2.5f;
    private const float PotionRadius = 1.5f;

    private IEnumerable<Actor> Active(IReadOnlyList<Actor> chests) => chests.Where(c => !_used.Contains(c.InstanceID) && c.EventState != 7);

    // each poisoned player takes the nearest potion nobody before them took
    private Actor? AssignedPotion(int slot)
    {
        var potions = Active(_potions).ToList();
        foreach (var (s, p) in Raid.WithSlot())
        {
            if (p.FindStatus(SID.DirtyVenom) == null)
                continue;
            var best = potions.MinBy(x => (x.Position - p.Position).LengthSq());
            if (s == slot)
                return best;
            if (best != null)
                potions.Remove(best);
        }
        return null;
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if ((OID)actor.OID is OID.PotionChest or OID.BombChest && state is 0x01000200u or 0x04000800u)
            _used.Add(actor.InstanceID);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Active(_bombs).Any(b => actor.Position.InCircle(b.Position, BombRadius)))
            hints.Add("Avoid bomb chest!");
        if (actor.FindStatus(SID.DirtyVenom) != null && Active(_potions).Any())
            hints.Add("Touch a potion chest to cure the poison!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var b in Active(_bombs))
            hints.AddForbiddenZone(ShapeDistance.Circle(b.Position, BombRadius));
        if (actor.FindStatus(SID.DirtyVenom) != null && AssignedPotion(slot) is Actor potion)
            hints.GoalZones.Add(AIHints.GoalSingleTarget(potion.Position, 1, 10));
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        foreach (var b in Active(_bombs))
            Arena.ZoneCircle(b.Position, BombRadius, ArenaColor.AOE);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var p in Active(_potions))
            Arena.AddCircle(p.Position, PotionRadius, ArenaColor.Safe);
    }
}

class D143SlafyrsynStates : StateMachineBuilder
{
    public D143SlafyrsynStates(D143Slafyrsyn module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<GaladionRam>()
            .ActivateOnEnter<GhomoroSplitter>()
            .ActivateOnEnter<SpreadShot>()
            .ActivateOnEnter<BulletHell>()
            .ActivateOnEnter<GrenadoShot>()
            .ActivateOnEnter<FiresandKegs>()
            .ActivateOnEnter<GrenadoShotBait>()
            .ActivateOnEnter<TreasureChests>()
            .Raw.Update = module.Finished;
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 172, NameID = 4913, Incomplete = true)]
public class D143Slafyrsyn(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos[] vertices = [new(-354f, 76.5f), new(-350.4f, 76.2f), new(-346.9f, 75.4f), new(-343.7f, 73.9f), new(-340.7f, 71.8f), new(-338.2f, 69.2f),
        new(-335.4f, 64.7f), new(-334.2f, 61.3f), new(-333.6f, 57.8f), new(-333.7f, 54.2f), new(-334.5f, 50.8f), new(-336.6f, 46f), new(-338.7f, 43.2f), new(-340f, 42f),
        new(-348.9f, 37.1f), new(-354f, 36.6f), new(-360.6f, 37.9f), new(-363.7f, 39.3f), new(-367.6f, 42.4f), new(-371.6f, 47.8f), new(-372.7f, 51f), new(-373.5f, 56f),
        new(-373.3f, 59.4f), new(-372.5f, 61f), new(-365.6f, 72.5f), new(-362.6f, 74.4f), new(-359.3f, 75.6f)];
    private static readonly WPos ArenaCenter = new(-353.55f, 56.55f);
    private static readonly ArenaBoundsCustom arena = new(20.1f, new PolygonClipper().Simplify(new(vertices.Select(v => v - ArenaCenter))));

    public bool Finished()
    {
        var mistbeard = Enemies((uint)OID.Mistbeard);
        var count = mistbeard.Count;
        for (var i = 0; i < count; ++i)
        {
            var m = mistbeard[i];
            if (m.IsDeadOrDestroyed || m.HPMP.CurHP <= 1u)
            {
                return true;
            }
        }
        return false;
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Mistbeard), ArenaColor.Enemy);
    }
}
