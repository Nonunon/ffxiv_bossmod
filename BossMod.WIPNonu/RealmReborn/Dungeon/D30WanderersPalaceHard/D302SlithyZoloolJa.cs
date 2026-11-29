namespace BossMod.RealmReborn.Dungeon.D30WanderersPalaceHard.D302SlithyZoloolJa;

public enum OID : uint
{
    Boss = 0xDCC, // R1.800, x1
    Totem = 0x1B2, // R0.500, 4-7 per Sacred Standard, each grips the first player within ~4y once
}

public enum AID : uint
{
    Fire = 3497, // Boss->player, 1.0s cast, single-target, random player
    Firespit = 3217, // Boss->player, 2.0s cast, single-target, tankbuster
    Groundburst = 3218, // Boss->player, no cast, range 3 circle
    Toad = 3219, // Boss->self, 2.5s cast, Toad on a player
    SacredStandard = 3220, // Boss->self, 3.0s cast, single-target, plants the totems 1.4s later
    StandardRetrieval = 3221, // Boss->self, 3.0s cast, single-target, takes back unclaimed totems (and their buffs)
    GripOfFury = 3222, // Totem->player, no cast, Damage Up (61)
    GripOfFire = 3223, // Totem->player, no cast, Fire Resistance Down (670), stacks
    GripOfFens = 3224, // Totem->player, no cast, Toad (439)
    GripOfFerrum = 3225, // Totem->player, no cast, Heavy (14)
}

class Firespit(BossModule module) : Components.SingleTargetCast(module, AID.Firespit);
class Toad(BossModule module) : Components.CastHint(module, AID.Toad, "Toad on someone");
class StandardRetrieval(BossModule module) : Components.CastHint(module, AID.StandardRetrieval, "Unclaimed totems go back to the boss");

// Totems give Damage Up, Fire Resistance Down, Toad or Heavy to the first player within ~4y (hits at 0.1-4.0y in the 2026-11-29
// run); the wiki says the colours change every run, so which is which isn't known ahead. Everyone keeps off them; Fire
// Resistance Down stacks matter most (the boss keeps casting Fire at random players).
// (helpers of the same OID exist outside the totem waves, so only ones appearing within 3s of a Sacred Standard cast count)
class Totems(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle _shape = new(4.5f);
    private readonly List<Actor> _totems = [];
    private DateTime _planted;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _totems.Where(t => !t.IsDestroyed).Select(t => new AOEInstance(_shape, t.Position));

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.SacredStandard)
            _planted = WorldState.CurrentTime;
        else if ((AID)spell.Action.ID is AID.GripOfFury or AID.GripOfFire or AID.GripOfFens or AID.GripOfFerrum)
            _totems.Remove(caster);
    }

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.Totem && _planted != default && _planted.AddSeconds(3) >= WorldState.CurrentTime)
            _totems.Add(actor);
    }

    public override void OnActorDestroyed(Actor actor)
    {
        _totems.Remove(actor);
    }
}

class D302SlithyZoloolJaStates : StateMachineBuilder
{
    public D302SlithyZoloolJaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Firespit>()
            .ActivateOnEnter<Toad>()
            .ActivateOnEnter<StandardRetrieval>()
            .ActivateOnEnter<Totems>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 30, NameID = 3093, Incomplete = true)]
public class D302SlithyZoloolJa(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), the square room, closed at the north gap and the south corridor
    private static readonly WPos ArenaCenter = new(43.1f, -231.6f);
    private static readonly ArenaBoundsCustom ArenaShape = new(27, new([new RelPolygonWithHoles([new(-6.3f, 20.35f), new(-14.9f, 20.35f), new(-14.63f, 17.67f), new(-15.27f, 17.41f), new(-16.37f, 18.24f), new(-19.08f, 15.87f), new(-17.85f, 14.64f), new(-17.85f, 14.04f), new(-19.85f, 13.79f), new(-19.85f, 8.42f), new(-18.03f, 8.16f), new(-17.9f, 7.23f), new(-19.85f, 6.74f), new(-19.85f, 0.35f), new(-18.12f, 0.35f), new(-17.81f, -0.1f), new(-16.68f, -5.79f), new(-19.41f, -6.54f), new(-18.89f, -9.86f), new(-19.85f, -10.34f), new(-19.85f, -14.59f), new(-17.85f, -14.84f), new(-17.85f, -15.19f), new(-19.06f, -16.4f), new(-16.49f, -18.97f), new(-14.41f, -18.27f), new(-14.23f, -18.85f), new(-12.5f, -19.09f), new(-12.24f, -20.15f), new(-8.96f, -20.15f), new(-8.46f, -18.15f), new(-7.74f, -18.15f), new(-7.24f, -20.15f), new(-3.74f, -20.15f), new(-3.49f, -19.4f), new(-2.48f, -19.4f), new(3.26f, -19.4f), new(3.51f, -20.4f), new(7.09f, -20.4f), new(7.35f, -18.33f), new(8.25f, -18.2f), new(8.75f, -20.42f), new(14.09f, -20.13f), new(14.34f, -18.15f), new(14.73f, -18.15f), new(16.65f, -19.69f), new(16.65f, -18.1f), new(17.6f, -17.15f), new(19.19f, -17.15f), new(17.65f, -15.22f), new(17.65f, -14.85f), new(19.9f, -14.6f), new(19.9f, -9.21f), new(17.83f, -8.94f), new(17.7f, -8.04f), new(19.9f, -7.55f), new(19.9f, -1.21f), new(17.82f, -0.94f), new(17.72f, 0.13f), new(19.9f, 0.41f), new(19.9f, 6.75f), new(17.7f, 7.24f), new(17.83f, 8.14f), new(19.9f, 8.41f), new(19.9f, 13.8f), new(17.65f, 14.05f), new(17.65f, 14.42f), new(19.19f, 16.35f), new(17.63f, 16.35f), new(16.04f, 18.2f), new(14.49f, 17.54f), new(14.16f, 18.85f), new(14.54f, 20.35f), new(6.1f, 20.35f)])]));
}
