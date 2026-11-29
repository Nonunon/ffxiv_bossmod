namespace BossMod.RealmReborn.Dungeon.D28QarnHard.D283VicegerentToTheWarden;

public enum OID : uint
{
    Boss = 0xD15, // R4.600, x1
    MummyFlamen = 0xD3A, // R1.300, rows of 5 along a wall every ~24s, march across the room
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    SmiteOfFury = 3108, // Boss->player, no cast, range 8 width 4 rect, at the tank
    FlurryOfRage = 3109, // Boss->player, no cast, single-target, at a non-tank
    LightOfAnathema = 3110, // Boss->self, 2.0s cast, range 40+R width 4 rect, gives Curse of the Mummy
    WhispersOfIre = 3116, // Boss->self, no cast, single-target, Damage Up
}

public enum SID : uint
{
    CurseOfTheMummy = 602, // stacks, 4 = Mummification
    Mummification = 603,
}

class LightOfAnathema(BossModule module) : Components.StandardAOEs(module, AID.LightOfAnathema, new AOEShapeRect(44.6f, 2));

// each row of five Mummy Flamens stands at a wall for ~4.75s, then walks straight across at ~6y/s (ACT- ~11.6s after
// spawning) and gives Curse of the Mummy to whoever it touches: drawn as the strip each mummy still has to walk
class Mummies(BossModule module) : Components.GenericAOEs(module)
{
    private const float Crossing = 36;
    private readonly List<(Actor mummy, WPos start, DateTime walk)> _mummies = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var (m, start, walk) in _mummies)
        {
            if (m.IsDestroyed)
                continue;
            var left = Crossing - (m.Position - start).Length();
            if (left > 0)
                yield return new(new AOEShapeRect(left, 1.5f), m.Position, m.Rotation, walk);
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.MummyFlamen)
            _mummies.Add((actor, actor.Position, WorldState.FutureTime(4.75f)));
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if (actor.OID == (uint)OID.MummyFlamen)
            _mummies.RemoveAll(m => m.mummy == actor);
    }
}

class Curse(BossModule module) : BossComponent(module)
{
    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (actor.FindStatus(SID.CurseOfTheMummy) is { } s)
            hints.Add($"Curse of the Mummy {s.Extra}/4: stay clear of the mummies", s.Extra >= 3);
    }
}

class D283VicegerentToTheWardenStates : StateMachineBuilder
{
    public D283VicegerentToTheWardenStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<LightOfAnathema>()
            .ActivateOnEnter<Mummies>()
            .ActivateOnEnter<Curse>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 26, NameID = 3075, Incomplete = true)]
public class D283VicegerentToTheWarden(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the square room (x 93.9-134.8, z -19.8-20), closed at the west side
    private static readonly WPos ArenaCenter = new(114.35f, 0.1f);
    private static readonly ArenaBoundsCustom ArenaShape = new(29, new([new RelPolygonWithHoles([new(-20.45f, -19.9f), new(20.45f, -19.9f), new(20.45f, 19.9f), new(-20.45f, 19.9f)])]));
}
