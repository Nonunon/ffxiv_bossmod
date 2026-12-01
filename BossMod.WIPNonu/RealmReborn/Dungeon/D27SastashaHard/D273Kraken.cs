namespace BossMod.RealmReborn.Dungeon.D27SastashaHard.D273Kraken;

public enum OID : uint
{
    Boss = 0xCC0, // R18.000, x1, at the deck's west edge
    Tentacle = 0xCC1, // R7.500, x4, two per wave
    KrakensArm = 0xCC2, // R7.200, x12, two to four per wave
}

public enum AID : uint
{
    InkJet = 3069, // Boss->self, 3.0s cast, range 16+R 120-degree cone
    InkBlot = 3070, // Boss->location, 2.5s cast, range 5 circle
    Wallop = 3071, // Tentacle->player, no cast, single-target
    WaterCannon = 3075, // Tentacle->player, no cast, single-target
    ArmWallop = 3076, // KrakensArm->self, no cast, range 20+R width 8 rect, at its target
    Clearout = 3077, // KrakensArm->self, no cast, range 13+R cone, at its target
    StrangerTides = 3266, // Boss->self, 3.0s cast, no damage; a new wave of arms and tentacles ~8s later
}

class InkJet(BossModule module) : Components.StandardAOEs(module, AID.InkJet, new AOEShapeCone(34, 60.Degrees()));
class InkBlot(BossModule module) : Components.StandardAOEs(module, AID.InkBlot, 5);
// Each arm attacks its target with no cast: a 27y line 8y wide (hits within 8 degrees of its aim, out to 27.7y), late in the
// fight also a cone (hits up to 42 degrees off, 17.1y out). The first comes 4-6.3s after the arm appears, then every ~6.1s; the
// last wave swings every ~2.2s, alternating line and cone (2026-11-30 run). Shown from 2s before each is due, at its target.
class ArmAttacks(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeRect _line = new(27.2f, 4);
    private static readonly AOEShapeCone _cone = new(20.2f, 50.Degrees());
    private readonly Dictionary<ulong, (DateTime Next, float Interval, bool Cones)> _arms = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var arm in Module.Enemies(OID.KrakensArm).Where(a => !a.IsDead))
        {
            if (!_arms.TryGetValue(arm.InstanceID, out var a) || a.Next > WorldState.FutureTime(2) || WorldState.Actors.Find(arm.TargetID) is not { } target)
                continue;
            var dir = Angle.FromDirection(target.Position - arm.Position);
            yield return new(_line, arm.Position, dir, a.Next, Risky: target != actor);
            if (a.Cones)
                yield return new(_cone, arm.Position, dir, a.Next, Risky: target != actor);
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.KrakensArm)
            _arms[actor.InstanceID] = (WorldState.FutureTime(4), 6.1f, false);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.ArmWallop or AID.Clearout && _arms.TryGetValue(caster.InstanceID, out var a))
        {
            // the last wave is the big one (six arms, against two and four before): fast, line and cone, from its first swing
            var cones = a.Cones || (AID)spell.Action.ID == AID.Clearout || Module.Enemies(OID.KrakensArm).Count(e => !e.IsDead) >= 5;
            var interval = cones ? 2.2f : a.Interval;
            _arms[caster.InstanceID] = (WorldState.FutureTime(interval), interval, cones);
        }
    }
}
class StrangerTides(BossModule module) : Components.CastHint(module, AID.StrangerTides, "New arms and tentacles soon");
// kill the arms, ignore the tentacles (wiki)
class Arms(BossModule module) : Components.Adds(module, (uint)OID.KrakensArm, 1);
class Tentacles(BossModule module) : Components.AddsPointless(module, (uint)OID.Tentacle);

// Ink Jet blinds whoever it hits (571): cleanse it (wiki)
class Blind(BossModule module) : BossComponent(module)
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var (i, p) in Raid.WithSlot())
            if (p.FindStatus(571) != null)
                hints.ShouldCleanse.Set(i);
    }
}

class D273KrakenStates : StateMachineBuilder
{
    public D273KrakenStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<InkJet>()
            .ActivateOnEnter<InkBlot>()
            .ActivateOnEnter<ArmAttacks>()
            .ActivateOnEnter<StrangerTides>()
            .ActivateOnEnter<Arms>()
            .ActivateOnEnter<Tentacles>()
            .ActivateOnEnter<Blind>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 28, NameID = 2904, Incomplete = true)]
public class D273Kraken(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y) of the ship's deck round its mast, with the two gangways west toward him, capped at 45y
    // (the round north-east edge is the cap, not a wall); every position from the 2026-11-30 run is inside
    // outline hand-edited in Arena Workbench (2026-12-01), 119 points
    private static readonly WPos ArenaCenter = new(-321.6f, 316.6f);
    private static readonly ArenaBoundsCustom ArenaShape = new(47, new([new RelPolygonWithHoles([new(23.96f, -38.4f), new(25.6f, -36.55f), new(26.87f, -36.31f), new(28.31f, -34.58f), new(28.76f, -32.74f), new(30.54f, -32.24f), new(31.1f, -28.89f), new(31.1f, -22.37f), new(31.35f, -16.09f), new(30.82f, -9.18f), new(27.82f, -8.63f), new(25.73f, -6.77f), new(24.31f, -5.12f), new(24.1f, -4.07f), new(24.34f, 0.51f), new(25.5f, 2.83f), new(27.55f, 4.42f), new(31.71f, 5.02f), new(30.85f, 6.31f), new(30.85f, 10.28f), new(31.35f, 11.28f), new(31.42f, 25.22f), new(28.99f, 27.47f), new(24.1f, 31.14f), new(23.63f, 29.11f), new(21.79f, 26.81f), new(19.24f, 25.65f), new(15.46f, 25.89f), new(13.85f, 26.58f), new(12.46f, 27.51f), new(11.02f, 29.68f), new(10.35f, 31.02f), new(10.35f, 33.07f), new(11.44f, 36.81f), new(7.29f, 37.74f), new(2.91f, 38.28f), new(0.7f, 38.39f), new(-3.71f, 38.28f), new(-6.65f, 37.86f), new(-6.65f, 33.79f), new(-7.47f, 32.42f), new(-6.4f, 30.28f), new(-6.4f, 25.75f), new(-7.08f, 24.15f), new(-8.93f, 22.07f), new(-11.5f, 20.9f), new(-15.02f, 21.14f), new(-17.3f, 22.12f), new(-17.61f, 19.88f), new(-17.85f, 19.65f), new(-20.08f, 19.65f), new(-25.75f, 20.94f), new(-27.35f, 19.86f), new(-29.65f, 19.29f), new(-29.65f, 17.61f), new(-27.49f, 16.38f), new(-25.98f, 16.63f), new(-23.26f, 15.4f), new(-17.19f, 15.4f), new(-14.11f, 15.16f), new(-13.18f, 14.22f), new(-9.91f, 12.96f), new(-8.05f, 11.33f), new(-6.39f, 8.01f), new(-5.9f, 2.65f), new(-7.61f, -6.37f), new(-9.11f, -8.12f), new(-9.36f, -9.36f), new(-10.71f, -10.71f), new(-13.8f, -12.85f), new(-15.18f, -12.85f), new(-21.66f, -13.59f), new(-26.7f, -13.11f), new(-28.22f, -11.85f), new(-30.17f, -11.85f), new(-30.67f, -12.6f), new(-31.79f, -12.6f), new(-30.52f, -17.67f), new(-27.01f, -17.08f), new(-24.86f, -16.13f), new(-23.15f, -16.62f), new(-21.4f, -16.12f), new(-18.96f, -16.85f), new(-14.89f, -16.6f), new(-10.58f, -16.84f), new(-8.29f, -18.67f), new(-6.65f, -21.72f), new(-6.65f, -25.5f), new(-8.22f, -29.43f), new(-7.17f, -30.74f), new(-7.41f, -32.36f), new(-7.12f, -33.79f), new(-4.17f, -38.35f), new(0.62f, -38.35f), new(1.13f, -37.58f), new(3.96f, -37.38f), new(4.21f, -38.35f), new(7.91f, -38.35f), new(8.44f, -37.28f), new(11.61f, -36.49f), new(11.59f, -35.68f), new(8.58f, -35.13f), new(5.31f, -31.86f), new(4.85f, -29.8f), new(5.09f, -25.99f), new(6.7f, -23.23f), new(9.97f, -21.6f), new(14.88f, -21.83f), new(17.22f, -24.17f), new(18.38f, -25.56f), new(18.84f, -27.62f), new(18.36f, -31.43f), new(16.74f, -33.98f), new(14.64f, -35.37f), new(12.58f, -35.67f), new(12.62f, -36.57f), new(16.49f, -36.84f), new(18.73f, -37.74f), new(19.05f, -38.37f), new(7.05f, -3.64f), new(4.98f, -2.02f), new(3.58f, 0.07f), new(3.35f, 2.65f), new(3.59f, 6f), new(4.71f, 7.8f), new(6.81f, 9.43f), new(9.89f, 10.14f), new(13.14f, 9.67f), new(14.53f, 8.75f), new(16.88f, 5.93f), new(17.34f, 3.63f), new(17.1f, 1.26f), new(15.46f, -2.26f), new(13.19f, -3.85f), new(11.56f, -3.85f), new(9.85f, -4.1f)], [119])]));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.KrakensArm), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Tentacle), ArenaColor.Enemy);
    }
}
