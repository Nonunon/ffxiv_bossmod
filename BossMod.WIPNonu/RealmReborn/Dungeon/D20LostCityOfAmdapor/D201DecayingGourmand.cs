namespace BossMod.RealmReborn.Dungeon.D20LostCityOfAmdapor.D201DecayingGourmand;

public enum OID : uint
{
    Boss = 0xA80, // R2.850, x1
    VoraciousMaw = 0xA81, // R2.850, x1, Part type, appears when someone is devoured
    Hecteyes = 0xA93, // R1.800, x3
    PollenPuddle = 0x1E8FC7, // R0.500, EventObj type, left by Moldy Phlegm, stays until the boss dies
    Exit = 0x1E850B, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    AutoAttack1 = 872, // Hecteyes->player, no cast, single-target
    MoldyPhlegm = 941, // Boss->location, 2.2s cast, range 6 circle, leaves a Pollen puddle
    Attractant = 1845, // Boss->player, no cast, single-target, marks the next meal (Prey)
    Devour = 1846, // Boss->player, no cast, single-target, eats whoever holds Prey ~10s later
    DirtySneeze = 1847, // Boss->player, no cast, single-target
    Beatdown = 1848, // Boss->self, 1.7s cast, range 3+R width 3 rect
    SporeCloud = 1849, // Boss->self, no cast, range 40+R circle, Poison
    Spit = 1850, // Boss->self, no cast, frees the devoured player (alive if the Maw died, KO'd if not)
    Inhale = 1854, // Boss->player, no cast, single-target, 2s before Devour
    DeathRay = 1913, // Hecteyes->player, no cast, single-target
    HexEye = 1914, // Hecteyes->self, 2.5s cast, range 3+R circle
}

public enum SID : uint
{
    Pollen = 19, // puddle DoT
    Prey = 420, // passes to any party member who comes within ~2y
    Devoured = 421,
    ReducedImmunity = 323, // hit by Moldy Phlegm
    SlipperyPrey = 475, // can't take Prey back
}

public enum TetherID : uint
{
    Prey = 17, // Boss->player holding Prey
}

class Beatdown(BossModule module) : Components.StandardAOEs(module, AID.Beatdown, new AOEShapeRect(5.85f, 1.5f));
class HexEye(BossModule module) : Components.StandardAOEs(module, AID.HexEye, 4.8f);
class MoldyPhlegm(BossModule module) : Components.StandardAOEs(module, AID.MoldyPhlegm, 6);
// puddles measured from Pollen gains and losses (4.5-6y from the centre, status lag included), drawn as the phlegm's 6y
class PollenPuddle(BossModule module) : Components.Voidzone(module, 6, (uint)OID.PollenPuddle);

// Attractant marks a player with Prey; about 10s later the boss inhales and devours whoever holds it. Prey jumps to anyone who
// comes within ~2y (it passed at 1.5y and not at 2.4y in the 2026-11-28 run), so the holder keeps clear of the party.
class Prey(BossModule module) : BossComponent(module)
{
    private BitMask _prey;

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Prey && Raid.TryFindSlot(actor, out var slot))
            _prey.Set(slot);
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.Prey && Raid.TryFindSlot(actor, out var slot))
            _prey.Clear(slot);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_prey[slot])
            hints.Add("Prey: stay away from the party, you'll be devoured");
        else if (_prey.Any())
            hints.Add("Keep away from the Prey!", Raid.WithSlot().IncludedInMask(_prey).Any(p => p.Item2.Position.InCircle(actor.Position, 3)));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_prey[slot])
            foreach (var (_, p) in Raid.WithSlot().ExcludedFromMask(_prey).Exclude(actor))
                hints.AddForbiddenZone(ShapeDistance.Circle(p.Position, 3));
        else
            foreach (var (_, p) in Raid.WithSlot().IncludedInMask(_prey))
                hints.AddForbiddenZone(ShapeDistance.Circle(p.Position, 3));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var (_, p) in Raid.WithSlot().IncludedInMask(_prey))
            Arena.AddCircle(p.Position, 2, ArenaColor.Danger);
    }
}

// the Voracious Maw holds the devoured player: kill it and they come out alive (9s in the 2026-11-28 run); left up, the boss
// spits them out KO'd (18s)
class VoraciousMaw(BossModule module) : Components.Adds(module, (uint)OID.VoraciousMaw, 2)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add("Kill the Voracious Maw to free the devoured player!");
    }
}

class HecteyesAdds(BossModule module) : Components.Adds(module, (uint)OID.Hecteyes);

class D201DecayingGourmandStates : StateMachineBuilder
{
    public D201DecayingGourmandStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HecteyesAdds>()
            .ActivateOnEnter<VoraciousMaw>()
            .ActivateOnEnter<Prey>()
            .ActivateOnEnter<MoldyPhlegm>()
            .ActivateOnEnter<PollenPuddle>()
            .ActivateOnEnter<Beatdown>()
            .ActivateOnEnter<HexEye>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 22, NameID = 2556, Incomplete = true)]
public class D201DecayingGourmand(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    // vnavmesh floor (inflated 0.5y), closed at the northwest corridor and the south doorway
    private static readonly WPos ArenaCenter = new(96, -32.1f);
    private static readonly ArenaBoundsCustom ArenaShape = new(41, new([new RelPolygonWithHoles([new(-7.25f, -19.98f), new(-6.14f, -19.54f), new(-5.44f, -18.15f), new(-4.32f, -18.15f), new(-3.06f, -18.56f), new(-2.23f, -19.68f), new(2.91f, -19.16f), new(4.99f, -20.08f), new(6.78f, -21.36f), new(9.84f, -22.19f), new(15.79f, -18.06f), new(17.55f, -17.06f), new(21.22f, -13.65f), new(21.75f, -10.45f), new(22f, -1.22f), new(23f, 6.1f), new(22.73f, 8f), new(21.75f, 9.96f), new(21.75f, 11.72f), new(22.73f, 13.44f), new(23.25f, 17.32f), new(23.25f, 31.78f), new(22.39f, 31.91f), new(21.9f, 30.2f), new(21.75f, 30.24f), new(21.75f, 31.85f), new(18f, 31.85f), new(17.91f, 30.22f), new(17.68f, 31.85f), new(16.25f, 31.85f), new(16.16f, 30.22f), new(15.93f, 31.85f), new(12.25f, 31.85f), new(12.25f, 30.74f), new(12.13f, 30.71f), new(11.91f, 31.85f), new(8.34f, 31.85f), new(8.09f, 30.6f), new(7.2f, 30.6f), new(7f, 32.16f), new(-2.5f, 32.16f), new(-2.7f, 30.6f), new(-3.84f, 30.6f), new(-4.09f, 31.85f), new(-7.25f, 31.85f), new(-7.25f, 30.74f), new(-7.36f, 30.71f), new(-7.59f, 31.85f), new(-11.41f, 31.85f), new(-11.63f, 30.71f), new(-11.75f, 30.74f), new(-11.75f, 31.85f), new(-15.25f, 31.85f), new(-15.25f, 30.49f), new(-15.69f, 30.49f), new(-15.36f, 31.85f), new(-18.25f, 31.85f), new(-18.25f, 22.87f), new(-16.5f, 21.36f), new(-16.5f, 19f), new(-17.5f, 17.5f), new(-17.5f, 16.05f), new(-18.25f, 15.31f), new(-18.25f, -11.32f), new(-16.46f, -13.61f), new(-15.7f, -16.9f), new(-14.66f, -17.93f), new(-13.86f, -19.54f)])]));
}
