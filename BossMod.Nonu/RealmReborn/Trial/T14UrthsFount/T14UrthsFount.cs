namespace BossMod.RealmReborn.Trial.T14UrthsFount;

public enum OID : uint
{
    Boss = 0xD35, // R4.200, x1
    GungnirSpear = 0xD36, // R1.200, spawn during fight, lands on a gungnir target and stays as an add, bleed while alive
    GagnrathSpear = 0xD37, // R1.200, x5, untargetable, dashes across the arena
    Helper = 0xD38, // R0.500, x10, Helper type
}

public enum AID : uint
{
    AutoAttack = 3162, // Boss->player, no cast, single-target
    SanngetallVisual = 3141, // Boss->self, 2.7s cast, single-target
    Sanngetall = 3142, // Boss->player, no cast, single-target, tankbuster on the main target 0.2-1.8s after the visual
    HallOfSorrow = 3143, // Boss->self, no cast, range 40 circle, raidwide
    Einherjar = 3144, // Boss->self, 2.2s cast, range 40+R circle, raidwide, bleed
    Valknut = 3145, // Boss->self, 2.7s cast, range 6+R circle
    HallOfStoneVisual = 3147, // Boss->self, 2.7s cast, single-target
    HallOfStone = 3148, // Helper->location, 2.7s cast, range 6 circle, petrify; a second set can start 1.8s after the first
    HallOfLeadVisual = 3149, // Boss->self, no cast, single-target
    HallOfLead = 3150, // Helper->player, no cast, range 6 circle, slow; untelegraphed
    GungnirVisual = 3151, // Boss->self, no cast, single-target, precedes both gagnrath and the gungnir drop
    Gagnrath = 3152, // GagnrathSpear->self, 2.2s cast, range 40 width 8 rect, knockback
    Gungnir = 3153, // GungnirSpear->self, no cast, range 10 circle, 5.0s after the icon
    ShinZantetsuken = 3155, // Boss->self, 29.7s cast, range 40+R circle, enrage
}

public enum SID : uint
{
    Slow = 561, // Helper->player, extra=0x0, hall of lead
    Petrification = 610, // Helper->player, extra=0x0, hall of stone
    Bleeding = 273, // Boss->player, extra=0x0, einherjar
}

public enum IconID : uint
{
    Gungnir = 38, // player
}

class Valknut(BossModule module) : Components.StandardAOEs(module, AID.Valknut, new AOEShapeCircle(10.2f));
class HallOfStone(BossModule module) : Components.StandardAOEs(module, AID.HallOfStone, 6);
// odin's gungnir animation comes 4.0s before the spears glow and 9.5s before the first hit (13 of 13), unless a gungnir icon came
// with it (0.1s before), then it's the drop instead; the spears teleport to the edge already facing their dash (sides, diagonals,
// parallel rows) and glow (action timeline 0x8D) 3s before the cast, 5.5s before the hit
class Gagnrath(BossModule module) : Components.GenericAOEs(module, AID.Gagnrath)
{
    private static readonly AOEShapeRect Shape = new(40, 4);
    private readonly List<(Actor Spear, DateTime Activation)> _spears = [];
    private DateTime _lastIcon;
    private DateTime _soon;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _spears.Select(s => new AOEInstance(Shape, s.Spear.Position, s.Spear.Rotation, s.Activation));

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_spears.Count == 0 && WorldState.CurrentTime < _soon)
            hints.Add("Gagnrath soon!");
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Gungnir)
            _lastIcon = WorldState.CurrentTime;
    }

    public override void OnActorPlayActionTimelineEvent(Actor actor, ushort id)
    {
        if ((OID)actor.OID == OID.GagnrathSpear && id == 0x8D)
        {
            _spears.Add((actor, WorldState.FutureTime(5.5f)));
            _soon = default;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _spears.RemoveAll(s => s.Spear == caster);
        }
        else if ((AID)spell.Action.ID == AID.GungnirVisual && (WorldState.CurrentTime - _lastIcon).TotalSeconds > 1.5f)
        {
            _soon = WorldState.FutureTime(4.5f);
        }
    }
}
// the drop is the spear's self-cast, so the stock main-target check never clears it; the spear spawns on and targets its player
class Gungnir(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Gungnir, AID.Gungnir, 10, 5)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action != SpreadAction)
            return;
        ++NumFinishedSpreads;
        if (Spreads.RemoveAll(s => s.Target.InstanceID == caster.TargetID) == 0 && Spreads.Count > 0)
            Spreads.Remove(Spreads.MinBy(s => (s.Target.Position - caster.Position).LengthSq()));
    }
}
class GungnirSpear(BossModule module) : Components.Adds(module, (uint)OID.GungnirSpear, 1);
class Sanngetall(BossModule module) : Components.SingleTargetCast(module, AID.SanngetallVisual);
class Einherjar(BossModule module) : Components.RaidwideCast(module, AID.Einherjar);
class ShinZantetsuken(BossModule module) : Components.CastHint(module, AID.ShinZantetsuken, "Enrage!", true);

class T14UrthsFountStates : StateMachineBuilder
{
    public T14UrthsFountStates(BossModule module) : base(module)
    {
        // shin-zantetsuken replaces his first action after 6:00 (cast at 360.8s and 365.6s), and lands 30s later
        TrivialPhase(0, 390)
            .ActivateOnEnter<Valknut>()
            .ActivateOnEnter<HallOfStone>()
            .ActivateOnEnter<Gagnrath>()
            .ActivateOnEnter<Gungnir>()
            .ActivateOnEnter<GungnirSpear>()
            .ActivateOnEnter<Sanngetall>()
            .ActivateOnEnter<Einherjar>()
            .ActivateOnEnter<ShinZantetsuken>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 82, NameID = 887, Incomplete = true)]
public class T14UrthsFount(ModuleInit init) : BossModule(init, new(623, 79.24f), new ArenaBoundsCircle(20));
