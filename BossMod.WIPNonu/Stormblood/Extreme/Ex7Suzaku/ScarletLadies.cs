namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

class AshesToAshes(BossModule module) : Components.RaidwideCast(module, AID.AshesToAshes, "Kill the ladies! Raidwide each");
class ScarletPlume(BossModule module) : Components.Adds(module, (uint)OID.ScarletPlume, 2);
class ScarletTailFeather(BossModule module) : Components.AddsPointless(module, (uint)OID.ScarletTailFeather);
class WingAndAPrayer(BossModule module) : Components.GroupedAOEs(module, [AID.WingAndAPrayerPlume, AID.WingAndAPrayerTailFeather], new AOEShapeCircle(9));

// a lady that dies inside one of the feather circles gets back up when it goes off
class ScarletLady(BossModule module) : Components.Adds(module, (uint)OID.ScarletLady)
{
    private readonly WingAndAPrayer _feathers = module.FindComponent<WingAndAPrayer>()!;

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var lady in ActiveActors)
            hints.SetPriority(lady, InCircle(lady) ? AIHints.Enemy.PriorityForbidden : 1);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any(InCircle))
            hints.Add("Pull the ladies out of the circles before they die!");
    }

    private bool InCircle(Actor lady) => _feathers.Casters.Any(c => c.CastInfo is { } spell && lady.Position.InCircle(spell.LocXZ, 9));
}

// raises any dead lady it touches. Nobody wants that the first time, but once the feathers are out each marked player should wake one up
class Rekindle(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Spreadmarker, AID.Rekindle, 6, 5.1f)
{
    private bool _raise;

    private IEnumerable<Actor> Corpses => Module.Enemies(OID.ScarletLady).Where(l => l.IsDead);

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.ScarletTailFeather)
            _raise = true;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (!IsSpreadTarget(actor) || !Corpses.Any())
            return;

        var touched = Corpses.Count(l => l.Position.InCircle(actor.Position, 6 + l.HitboxRadius));
        if (_raise)
            hints.Add("Raise one lady!", touched != 1);
        else if (touched > 0)
            hints.Add("Stay away from the ladies!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (!_raise && IsSpreadTarget(actor))
            foreach (var lady in Corpses)
                hints.AddForbiddenZone(ShapeDistance.Circle(lady.Position, 6 + lady.HitboxRadius), Spreads[0].Activation);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        if (IsSpreadTarget(pc))
            foreach (var lady in Corpses)
                Arena.AddCircle(lady.Position, lady.HitboxRadius, _raise ? ArenaColor.Safe : ArenaColor.Danger);
    }
}
