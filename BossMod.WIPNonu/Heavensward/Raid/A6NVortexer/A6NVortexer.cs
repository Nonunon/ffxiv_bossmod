namespace BossMod.Heavensward.Raid.A6NVortexer;

public enum OID : uint
{
    Boss = 0x15D0, // R2.250, x1
    Helper = 0x15D3, // R0.500, x20, mixed types
    Actor1e8fb8 = 0x1E8FB8, // R2.000, x4, EventObj type
    Actor1e8f2f = 0x1E8F2F, // R0.500, x2, EventObj type
    Actor1e9fc8 = 0x1E9FC8, // R2.000, x1, EventObj type
    Swindler = 0x15CF, // R2.250, x1
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Exit1 = 0x1E9941, // R2.000, x1, EventObj type
    SludgeVoidzone = 0x1E958C, // R0.500, x0 (spawn during fight), EventObj type
    Waterspout = 0x15D2, // R3.200, x0 (spawn during fight)
    IceVoidzone = 0x1E958D, // R0.500, x0 (spawn during fight), EventObj type
    GelidGaol = 0x15D1, // R2.880, x0 (spawn during fight)
}

public enum AID : uint
{
    AutoAttack = 5920, // Boss->player, no cast, single-target
    BruteForce = 5921, // Boss->player, no cast, single-target
    ElementalJammer = 5659, // Boss->self, 3.0s cast, single-target
    BallisticMissile = 5666, // Boss->self, no cast, single-target
    EarthMissile = 5926, // Helper->location, 3.0s cast, range 5 circle
    SuperCyclone = 5928, // Boss->self, 3.0s cast, range 80+R circle
    CrashingWave = 5924, // Helper->self, no cast, range 8 circle
    IceMissile = 5927, // Helper->player, no cast, range 6 circle
    UltraFlash = 5922,
}

public enum SID : uint
{
    PhysicalVulnerabilityUp = 657, // Boss->player, extra=0x1/0x2
    CompressedWater = 1023, // Boss->player, extra=0x0
    Sludge = 287, // none->player, extra=0x0
    Leaden = 67, // none->player, extra=0x1E
    Frostbite = 285, // none->player, extra=0x0
}

public enum IconID : uint
{
    CompressedWater = 68, // player->self
    IceMissile = 67, // player->self
}

// Earth Missile lands 4 meteors and leaves a sludge puddle on each ~0.7s later (Sludge + Leaden, ~15s);
// players picked up Sludge up to ~5.8y from the puddle centre, so both are drawn at 6y
class EarthMissile(BossModule module) : Components.StandardAOEs(module, AID.EarthMissile, 6f);
class Sludge(BossModule module) : Components.Voidzone(module, 6f, OID.SludgeVoidzone);
class IcePatch(BossModule module) : Components.Voidzone(module, 6f, OID.IceVoidzone);
class SuperCyclone(BossModule module) : Components.RaidwideCast(module, AID.SuperCyclone);
class SuperCycloneKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.SuperCyclone, 20f, stopAtWall: true);

// Compressed Water: 21s later Crashing Wave (8y) goes off where the marked player stands and a Waterspout spawns there.
// It's meant to be dropped alone (it hit 1, 2 and 3 players in three logs), so it's a spread, not a stack. There's no fixed
// spot, and Super Cyclone always throws everyone ~7.3s before it lands (7 of 7 logs), so the circle and the AI only start after that.
// Crashing Wave is a helper hitting itself at the marked player's spot, so the spread is cleared by the nearest target.
class CrashingWave(BossModule module) : Components.GenericStackSpread(module, alwaysShowSpreads: true)
{
    private const float ShowBefore = 7f;
    private readonly List<(Actor target, DateTime activation)> _marked = [];

    public override void Update()
    {
        for (var i = _marked.Count - 1; i >= 0; --i)
        {
            var (target, activation) = _marked[i];
            if (activation > WorldState.FutureTime(ShowBefore))
                continue;
            Spreads.Add(new(target, 8f, activation));
            _marked.RemoveAt(i);
        }
        Spreads.RemoveAll(s => s.Activation.AddSeconds(2) < WorldState.CurrentTime); // no wave if the marked player died
        base.Update();
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.CompressedWater)
            _marked.Add((actor, WorldState.FutureTime(21.1f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.CrashingWave && Spreads.Count != 0)
            Spreads.Remove(Spreads.MinBy(s => (s.Target.Position - caster.Position).LengthSq()));
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (_marked.Any(m => m.target == actor))
            hints.Add("Water on you: drop it away from the party", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Spreads.Count != 0)
            TankHolds.AddAIHints(this, slot, actor, assignment, hints, () => base.AddAIHints(slot, actor, assignment, hints));
    }
}

// a marked player who is holding the boss would otherwise run from all the melee and drag the boss around (12-07 GNB run):
// the tank stays put and only keeps out of other markers, everyone else steps away from the tank
static class TankHolds
{
    public static void AddAIHints(Components.GenericStackSpread comp, int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints, Action baseHints)
    {
        if (comp.Module.PrimaryActor.TargetID != actor.InstanceID || !comp.IsSpreadTarget(actor))
        {
            baseHints();
            return;
        }
        foreach (var s in comp.ActiveSpreads.Where(s => s.Target != actor))
            hints.AddForbiddenZone(ShapeDistance.Circle(s.Target.Position, s.Radius), s.Activation);
    }
}

// Ice Missile (6y on four players, 5.2s after the icon) leaves an ice patch; one landing within ~5y of the Waterspout
// freezes it into a Gelid Gaol (4.7-5.3y froze it, 9y+ didn't). The ice target nearest the spout takes it there,
// the rest spread as usual.
class IceMissile(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.IceMissile, AID.IceMissile, 6f, 5.2f)
{
    private Actor? Spout => Module.Enemies((uint)OID.GelidGaol).Count == 0 ? Module.Enemies((uint)OID.Waterspout).FirstOrDefault(a => !a.IsDead) : null;

    private Actor? Freezer(Actor spout) => Spreads.Select(s => s.Target).MinBy(t => (t.Position - spout.Position).LengthSq());

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (Spout is { } spout && Freezer(spout) == actor)
            hints.Add("Freeze the waterspout: stand next to it!", !actor.Position.InCircle(spout.Position, 4f));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        TankHolds.AddAIHints(this, slot, actor, assignment, hints, () => base.AddAIHints(slot, actor, assignment, hints));
        if (Spout is { } spout && Freezer(spout) == actor)
            hints.GoalZones.Add(AIHints.GoalSingleTarget(spout.Position, 4f, 5f));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        if (Spout is { } spout && Freezer(spout) == pc)
            Arena.AddCircle(spout.Position, 4f, ArenaColor.Safe);
    }
}

// the Gaol only shadows a narrow line: 12-09 survivors were within 0.75y of the centre line, a player 4.25y off it (6.7y behind) died,
// so the shadow uses 1.2y instead of the 2.88y hitbox
class UltraFlash(BossModule module) : Components.CastLineOfSightAOE(module, AID.UltraFlash, 80f, false, blockerRadius: 1.2f)
{
    public override IEnumerable<Actor> BlockerActors() => Module.Enemies((uint)OID.GelidGaol);
}

class A6NVortexerStates : StateMachineBuilder
{
    public A6NVortexerStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<EarthMissile>()
            .ActivateOnEnter<Sludge>()
            .ActivateOnEnter<IcePatch>()
            .ActivateOnEnter<SuperCyclone>()
            .ActivateOnEnter<SuperCycloneKnockback>()
            .ActivateOnEnter<CrashingWave>()
            .ActivateOnEnter<IceMissile>()
            .ActivateOnEnter<UltraFlash>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4706, Incomplete = true)]
public class A6NVortexer(ModuleInit init) : BossModule(init, new(0f, -312f), new ArenaBoundsCircle(24f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Waterspout), ArenaColor.Object, true);
        Arena.Actors(Enemies((uint)OID.GelidGaol), ArenaColor.Object, true);
    }
}
