namespace BossMod.RealmReborn.Dungeon.D22BrayfloxHard.D223GobmachineG6;

public enum OID : uint
{
    Boss = 0xAEC, // R4.000, x1
    Helper = 0x1B2, // R0.500, x4, Hit and Run
    IlluminatiSniper = 0xAED, // R0.700, add each intermission, tethers a player
    IlluminatiSoldier = 0xAB4, // R0.700, add each intermission
    Bomb = 0xAEE, // R0.400, 18 per Carpet Bomb, burst ~14.8s after landing
    GiantBomb = 0xAEF, // R1.600, x1, after the third intermission
}

public enum AID : uint
{
    Attack = 1930, // Boss->self, no cast, range 6+R width 5 rect, its auto-attack, hits whoever is in front
    FlameThrower = 1931, // Boss->self, no cast, range 8+R 120-degree cone
    Scramble = 1928, // Boss->self, no cast, single-target, starts an intermission (untargetable, circles the room)
    HitAndRun = 1942, // Helper->player, no cast, single-target, the boss running into players
    CarpetBomb = 1933, // Boss->self, no cast, single-target, throws the bombs
    GiantBomb = 1934, // Boss->self, no cast, single-target, throws the Giant Bomb
    Burst = 1935, // Bomb->self, 1.0s cast, range 12 circle
    SniperShot = 2190, // IlluminatiSniper->player, no cast, single-target
    SoldierAttack = 1920, // IlluminatiSoldier->player, no cast, single-target
    Bombardment = 2140, // Helper->location, 2.5s cast, range 5 circle (the wiki gives it to this boss; this run had none)
}

// both its auto-attack (a 10y line) and Flame Thrower (a 12y cone) hit in front of it, and the auto lands every ~3s
// (four players hit by one in the 2026-11-29 run): always drawn as the cone
class Frontal(BossModule module) : Components.Cleave(module, AID.Attack, new AOEShapeCone(12, 60.Degrees()));
class Bombardment(BossModule module) : Components.StandardAOEs(module, AID.Bombardment, 5);

// bombs land 4.5s after Carpet Bomb and burst ~14.8s after landing; hitting them knocks them away, so they're drawn where they are
class Bombs(BossModule module) : Components.GenericAOEs(module, AID.Burst)
{
    private static readonly AOEShapeCircle _shape = new(12);
    private readonly List<(Actor bomb, DateTime activation)> _bombs = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var (b, at) in _bombs)
            if (!b.IsDead && !b.IsDestroyed)
                yield return new(_shape, b.Position, default, at);
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Bomb)
            _bombs.Add((actor, WorldState.FutureTime(14.8f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _bombs.RemoveAll(b => b.bomb == caster);
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_bombs.Count > 0)
            hints.Add("Bombs: hit them away from the middle before they burst");
    }
}

class Sniper(BossModule module) : Snipers(module, (uint)OID.IlluminatiSniper);
class Soldier(BossModule module) : Components.Adds(module, (uint)OID.IlluminatiSoldier, 1);

class GiantBomb(BossModule module) : Components.Adds(module, (uint)OID.GiantBomb, 3)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add("Kill the Giant Bomb!");
    }
}

class Intermission(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (!Module.PrimaryActor.IsTargetable && !Module.PrimaryActor.IsDead)
            hints.Add("Gobmachine is charging around: keep out of its way");
    }
}

class D223GobmachineG6States : StateMachineBuilder
{
    public D223GobmachineG6States(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Frontal>()
            .ActivateOnEnter<Bombardment>()
            .ActivateOnEnter<Bombs>()
            .ActivateOnEnter<Sniper>()
            .ActivateOnEnter<Soldier>()
            .ActivateOnEnter<GiantBomb>()
            .ActivateOnEnter<Intermission>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 20, NameID = 2547, Incomplete = true)]
public class D223GobmachineG6(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the round room, closed at the west corridor
    private static readonly WPos ArenaCenter = new(-28.2f, -238.4f);
    private static readonly ArenaBoundsCustom ArenaShape = new(22, new([new RelPolygonWithHoles([new(-19.73f, -2.96f), new(-18.77f, -7.04f), new(-16.72f, -10.37f), new(-13.39f, -15.24f), new(-7.73f, -18.07f), new(-4.12f, -19.1f), new(-1.61f, -19.1f), new(-1.36f, -19.6f), new(1.14f, -19.6f), new(3.4f, -19.88f), new(4.98f, -18.03f), new(10.16f, -16.56f), new(12.78f, -14.73f), new(15.88f, -11.62f), new(18.94f, -2.96f), new(19.71f, 3.97f), new(18.62f, 6.7f), new(16.34f, 8.71f), new(13.06f, 13.25f), new(8.2f, 17.09f), new(5.29f, 18.15f), new(3.97f, 18.15f), new(3.51f, 18.83f), new(-0.55f, 19.92f), new(-9.53f, 17.61f), new(-12.44f, 15.23f), new(-13.96f, 12.42f), new(-18.76f, 7.4f)])]));
}
