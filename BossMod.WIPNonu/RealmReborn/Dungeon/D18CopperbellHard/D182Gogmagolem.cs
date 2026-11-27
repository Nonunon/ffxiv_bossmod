namespace BossMod.RealmReborn.Dungeon.D18CopperbellHard.D182Gogmagolem;

public enum OID : uint
{
    Boss = 0x94D, // R2.200, x1
    BlastingCap = 0x94F, // R0.600, x4
    KindlingSprite = 0x951, // R0.800, x6
    WaymakerBomb = 0xA7B, // R0.500, x1
    WaymakerBomb1 = 0x1E8FB7, // R0.500, x6, EventObj type
    Actor1E8FEA = 0x1E8FEA, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    StoneSkull = 443, // Boss->player, no cast, single-target
    AutoAttack = 872, // Boss->player, no cast, single-target
    Fire = 966, // KindlingSprite->player, 1.0s cast, single-target
    Rockslide = 1681, // Boss->self, no cast, range 45+R width 8 rect
    Plaincracker = 1682, // Boss->self, 1.0s cast, range 6+R circle
    EarthenHeart = 1683, // Boss->location, 2.5s cast, range 6 circle
    DarkFireIII = 1685, // KindlingSprite->location, no cast, range 5 circle
    Burst = 1691, // WaymakerBomb->location, no cast, range 6 circle
    SelfDestruct = 1693, // BlastingCap->self, 2.0s cast, range 6+R circle
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

class Plaincracker(BossModule module) : Components.StandardAOEs(module, AID.Plaincracker, 8.2f);
class EarthenHeart(BossModule module) : Components.StandardAOEs(module, AID.EarthenHeart, 6);
class SelfDestruct(BossModule module) : Components.StandardAOEs(module, AID.SelfDestruct, 6.6f);

// Icon1 marks the player a Kindling Sprite targets with Fire (1s single-target cast); nothing to dodge

// Someone works the Improved Blasting Device, carries the Waymaker Bomb it makes and puts it down in the boss's path. A placed
// bomb's timeline state goes to 0x10 and it bursts (6y) 3.1s later (both times in the 2026-11-27 run).
class WaymakerBomb(BossModule module) : Components.GenericAOEs(module, AID.Burst)
{
    private static readonly AOEShapeCircle _shape = new(6);
    private readonly List<(Actor Bomb, DateTime Burst)> _armed = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _armed.Select(b => new AOEInstance(_shape, b.Bomb.Position, default, b.Burst));

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID == (uint)OID.WaymakerBomb1 && state == 0x00100000) // timeline state 0x10 (vbm packs it as state << 16 | mask)
            _armed.Add((actor, WorldState.FutureTime(3.1f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _armed.RemoveAll(b => b.Bomb.Position.AlmostEqual(spell.TargetXZ, 1));
        }
    }

    public override void OnActorDestroyed(Actor actor) => _armed.RemoveAll(b => b.Bomb == actor);
}

// Rockslide (instant 45y line, 8y wide) has no cast, marker or visual tell in the logs: the boss turns to a player and fires.

class KindlingSpriteAdds(BossModule module) : Components.Adds(module, (uint)OID.KindlingSprite);

class D182GogmagolemStates : StateMachineBuilder
{
    public D182GogmagolemStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<KindlingSpriteAdds>()
            .ActivateOnEnter<WaymakerBomb>()
            .ActivateOnEnter<Plaincracker>()
            .ActivateOnEnter<EarthenHeart>()
            .ActivateOnEnter<SelfDestruct>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 18, NameID = 2285, Incomplete = true)]
public class D182Gogmagolem(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor, closed at the west and north corridors (the east hook and south lobe are closed alcoves)
    private static readonly WPos ArenaCenter = new(30f, 112.1f);
    private static readonly WDir[] Floor = [new(4.73f, -35.53f), new(8.89f, -34.42f), new(8.79f, -34.13f), new(9.24f, -33.24f), new(9.52f, -30.16f), new(8.75f, -29.39f), new(8.75f, -27.92f), new(9.5f, -25.42f), new(9.5f, -23.96f), new(10.64f, -21.68f), new(9.63f, -21f), new(9.04f, -19.82f), new(9.4f, -18.93f), new(11.14f, -17.77f), new(10.27f, -16.04f), new(11.44f, -11.62f), new(14.73f, -8.85f), new(15.3f, -3.86f), new(19.6f, -4.12f), new(20.5f, -1.43f), new(20.5f, 0.01f), new(19.75f, 0.25f), new(19.75f, 3.44f), new(21.5f, 5.19f), new(21.5f, 7.4f), new(15.6f, 7.4f), new(18.25f, 5.62f), new(18.25f, 4.6f), new(17.55f, 3.9f), new(16.68f, 3.9f), new(15.5f, 4.88f), new(15.5f, 5.9f), new(13.42f, 5.9f), new(12.69f, 6.43f), new(12.42f, 7.54f), new(11.75f, 7.75f), new(11.75f, 8.36f), new(10.79f, 9.3f), new(11.05f, 10.59f), new(9.5f, 11.88f), new(9.5f, 12.36f), new(10.78f, 13.13f), new(10.25f, 18.82f), new(11.22f, 21.4f), new(9.45f, 21.4f), new(8.41f, 22.44f), new(7.01f, 22.16f), new(3.28f, 23.16f), new(-0.38f, 22.6f), new(-1.44f, 19.41f), new(-3.39f, 17.46f), new(-2.2f, 15.67f), new(-1.83f, 14.35f), new(-3.99f, 12.84f), new(-6.49f, 11.93f), new(-7.32f, 12.26f), new(-7.7f, 13.75f), new(-9.67f, 12.27f), new(-8.25f, 10.01f), new(-8.29f, 9.43f), new(-8.64f, 9.55f), new(-9.23f, 10.74f), new(-14.1f, 9.45f), new(-15.54f, 11.25f), new(-16.36f, 10.01f), new(-17.94f, 9.11f), new(-22.75f, 7.78f), new(-22.75f, 6.31f), new(-24.06f, 4.57f), new(-25.3f, 4.15f), new(-29.9f, 4.39f), new(-32.66f, 5.4f), new(-33.93f, 5.4f), new(-34.95f, 5.75f), new(-35.89f, 4.34f), new(-36.56f, 4.79f), new(-36.93f, 2.23f), new(-37.09f, -0.53f), new(-35.81f, -0.85f), new(-35.14f, -0.85f), new(-32.4f, -2.6f), new(-30.25f, -2.6f), new(-30.25f, -1.7f), new(-29.14f, -1.4f), new(-27.96f, -2.6f), new(-26.5f, -2.6f), new(-26.5f, -2.85f), new(-25.32f, -2.85f), new(-24.04f, -3.27f), new(-23f, -4.52f), new(-23f, -8f), new(-21.73f, -6.1f), new(-20.64f, -6.1f), new(-15.54f, -9.25f), new(-15.81f, -10.58f), new(-15.05f, -11.08f), new(-15.32f, -12.38f), new(-14.18f, -12.94f), new(-13.45f, -15.87f), new(-11.46f, -17.61f), new(-11.2f, -19.5f), new(-9.04f, -20.04f), new(-7.78f, -21.82f), new(-2.18f, -22.57f), new(1.41f, -24.73f), new(2.01f, -25.53f), new(2.24f, -27.85f), new(2.05f, -29.01f), new(1.5f, -29.29f), new(1.5f, -32.81f), new(1.26f, -36.03f)];
    private static readonly (WDir A, WDir B, WDir Out)[] Exits = [(new(-21.4f, -12.1f), new(-21.4f, 9.9f), new(-1f, 0f)), (new(-2f, -23.1f), new(14f, -23.1f), new(0f, -1f))];
    private static readonly ArenaBoundsCustom ArenaShape = NavArena.Build(27, Floor, Exits, new(-2.1f, -1.2f));
}
