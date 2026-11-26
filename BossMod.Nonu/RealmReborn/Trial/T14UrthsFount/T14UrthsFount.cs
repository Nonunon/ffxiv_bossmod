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

    // after the push a second wave glows 2s behind the first and fills its gaps (or crosses it), so together they cover the arena:
    // the first wave is drawn bright and is the only one the AI avoids, the second is normal colour until the first has hit
    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_spears.Count == 0)
            yield break;
        var first = _spears.Min(s => s.Activation).AddSeconds(1);
        foreach (var s in _spears)
        {
            var imminent = s.Activation < first;
            yield return new AOEInstance(Shape, s.Spear.Position, s.Spear.Rotation, s.Activation, imminent ? ArenaColor.Danger : 0, imminent);
        }
    }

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
// the spear's bleed hits the whole party for as long as it lives
class GungnirSpear(BossModule module) : Components.Adds(module, (uint)OID.GungnirSpear, 1)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add("Kill Gungnir!");
    }
}
class Sanngetall(BossModule module) : Components.SingleTargetCast(module, AID.SanngetallVisual);
class Einherjar(BossModule module) : Components.RaidwideCast(module, AID.Einherjar);
class ShinZantetsuken(BossModule module) : Components.CastHint(module, AID.ShinZantetsuken, "Enrage!", true);

// counters for the state machine, active one state at a time
class HallOfSorrow(BossModule module) : Components.CastCounter(module, AID.HallOfSorrow);
class HallOfLead(BossModule module) : Components.CastCounter(module, AID.HallOfLeadVisual);
class GungnirVisual(BossModule module) : Components.CastCounter(module, AID.GungnirVisual);
class GungnirDrops(BossModule module) : Components.CastCounter(module, AID.Gungnir);
class GagnrathLines(BossModule module) : Components.CastCounter(module, AID.Gagnrath);

class T14UrthsFountStates : StateMachineBuilder
{
    public T14UrthsFountStates(BossModule module) : base(module)
    {
        // crossing 95%, 80% and 60% each fires a valknut as soon as his current cast ends (0-2.2s), then a new fixed loop starts from
        // its top, faster each time: 12 actions ~6.4s apart, 14 actions ~5.4s apart, then hall of lead, einherjar and a 200s loop
        // ~4.3s apart (orders match in every pull, loops 2 and 3 step for step in 2 and 5 pushes, loop 1 seen in full once);
        // shin-zantetsuken takes his next action slot once he's below 15% (150.1s, 200.8s in synced kills) or past 6:00
        // (360.8s, 365.6s, 364.1s); one hit through two thresholds gets a single valknut and the later loop (100% to 68% in one
        // hit went straight to the 80% loop), so skipped phases just end at once
        Mechanics(SimplePhase(0, Pull, "P1: until 95%"))
            .Raw.Update = () => Ended() || BelowAndIdle(0.95f);
        Mechanics(SimplePhase(1, Phase1A, "P1: until 80%"))
            .Raw.Update = () => Ended() || BelowAndIdle(0.8f);
        Mechanics(SimplePhase(2, Phase1B, "P1: until 60%"))
            .Raw.Update = () => Ended() || BelowAndIdle(0.6f) || (Module.PrimaryActor.CastInfo?.IsSpell(AID.Einherjar) ?? false);
        Mechanics(SimplePhase(3, Phase2, "P2: until 15% hp or 6:00"))
            .Raw.Update = Ended;
        Mechanics(DeathPhase(4, Enrage));
    }

    private bool Ended() => Module.PrimaryActor.IsDeadOrDestroyed || (Module.PrimaryActor.CastInfo?.IsSpell(AID.ShinZantetsuken) ?? false);
    private bool BelowAndIdle(float ratio) => Module.PrimaryActor.HPRatio < ratio && Module.PrimaryActor.CastInfo == null;

    private static Phase Mechanics(Phase phase) => phase
        .ActivateOnEnter<Valknut>()
        .ActivateOnEnter<HallOfStone>()
        .ActivateOnEnter<Gagnrath>()
        .ActivateOnEnter<Gungnir>()
        .ActivateOnEnter<GungnirSpear>()
        .ActivateOnEnter<Sanngetall>()
        .ActivateOnEnter<Einherjar>()
        .ActivateOnEnter<ShinZantetsuken>();

    // he starts on the first hit; a 10-action loop ~7.5s apart, lead only every third sann/sorrow/valknut group (3 full loops in
    // Nonu's slow chip-down pull, every other pull matches as far as it got)
    private void Pull(uint id)
    {
        ValknutCast(id, 5.0f);
        for (var i = 0u; i < 4; ++i)
        {
            var l = id + 0x100000 + i * 0x200000;
            SanngetallCast(l, 7.5f);
            HallOfSorrowHit(l + 0x10000, 7.6f);
            ValknutCast(l + 0x20000, 7.1f);
            HallOfLeadHit(l + 0x30000, 7.5f);
            SanngetallCast(l + 0x40000, 7.2f);
            HallOfSorrowHit(l + 0x50000, 7.6f);
            ValknutCast(l + 0x60000, 7.1f);
            SanngetallCast(l + 0x70000, 7.5f);
            HallOfSorrowHit(l + 0x80000, 7.6f);
            ValknutCast(l + 0x90000, 7.1f);
        }
        SimpleState(id + 0xFF0000, 100, "???");
    }

    private void Phase1A(uint id)
    {
        ValknutCast(id, 1.0f);
        for (var i = 0u; i < 4; ++i)
            Phase1ALoop(id + 0x100000 + i * 0x200000);
        SimpleState(id + 0xFF0000, 100, "???");
    }

    // ~95s, only one full loop logged (run 2), the rest of the pulls match it as far as they got
    private void Phase1ALoop(uint id)
    {
        HallOfLeadHit(id, 6.4f);
        SanngetallCast(id + 0x10000, 6.2f);
        HallOfStoneCast(id + 0x20000, 6.6f);
        HallOfSorrowHit(id + 0x30000, 6.4f);
        ValknutCast(id + 0x40000, 6.1f);
        SanngetallCast(id + 0x50000, 6.5f);
        GagnrathThenValknut(id + 0x60000, 6.6f, 6.1f, 3.4f, 2.7f);
        SanngetallCast(id + 0x70000, 6.5f);
        HallOfSorrowHit(id + 0x80000, 6.6f);
        ValknutCast(id + 0x90000, 6.1f);
    }

    private void Phase1B(uint id)
    {
        ValknutCast(id, 1.0f);
        for (var i = 0u; i < 4; ++i)
            Phase1BLoop(id + 0x100000 + i * 0x200000);
        SimpleState(id + 0xFF0000, 100, "???");
    }

    // ~101s, two full loops in two pulls within 0.1s per step
    private void Phase1BLoop(uint id)
    {
        SanngetallCast(id, 5.5f);
        GagnrathThenValknut(id + 0x10000, 5.7f, 5.1f, 4.4f, 0.7f);
        HallOfStoneCast(id + 0x20000, 5.5f);
        SanngetallCast(id + 0x30000, 5.5f);
        GagnrathThenValknut(id + 0x40000, 5.7f, 5.1f, 4.4f, 0.7f);
        HallOfLeadHit(id + 0x50000, 5.4f);
        SanngetallCast(id + 0x60000, 5.2f);
        HallOfStoneCast(id + 0x70000, 5.7f);
        HallOfSorrowHit(id + 0x80000, 5.5f);
        ValknutCast(id + 0x90000, 5.1f);
    }

    private void Phase2(uint id)
    {
        ValknutCast(id, 1.0f);
        HallOfLeadHit(id + 0x10000, 4.5f);
        Phase2Loop(id + 0x100000, 4.1f);
        Phase2Loop(id + 0x300000, 4.1f);
        SimpleState(id + 0xFF0000, 100, "???");
    }

    private void Phase2Loop(uint id, float delay)
    {
        EinherjarCast(id, delay);
        SanngetallCast(id + 0x10000, 4.5f);
        GungnirDrop(id + 0x20000, 4.7f);
        ValknutCast(id + 0x30000, 3.4f);
        HallOfStoneCast(id + 0x40000, 4.4f);
        SanngetallCast(id + 0x50000, 4.5f);
        GagnrathValknut(id + 0x60000, 4.7f);
        HallOfStoneCast(id + 0x70000, 4.4f);
        EinherjarCast(id + 0x80000, 4.4f);
        SanngetallCast(id + 0x90000, 4.6f);
        GagnrathValknut(id + 0xA0000, 4.8f);
        HallOfLeadHit(id + 0xB0000, 4.4f);
        HallOfStoneCast(id + 0xC0000, 4.1f);
        SanngetallCast(id + 0xD0000, 4.5f);
        GungnirDrop(id + 0xE0000, 4.7f);
        ValknutCast(id + 0xF0000, 3.4f);
        EinherjarCast(id + 0x100000, 4.5f);
        SanngetallCast(id + 0x110000, 4.5f);
        GagnrathValknut(id + 0x120000, 4.8f);
        HallOfStoneCast(id + 0x130000, 4.4f);
        HallOfStoneCast(id + 0x140000, 4.5f);
        SanngetallCast(id + 0x150000, 4.5f);
        GagnrathValknut(id + 0x160000, 4.6f);
        HallOfLeadHit(id + 0x170000, 4.4f);
    }

    private void Enrage(uint id)
    {
        Cast(id, AID.ShinZantetsuken, 0, 29.7f, "Enrage");
        SimpleState(id + 0x10000, 100, "???");
    }

    private void EinherjarCast(uint id, float delay)
    {
        Cast(id, AID.Einherjar, delay, 2.2f, "Raidwide + bleed")
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void SanngetallCast(uint id, float delay)
    {
        Cast(id, AID.SanngetallVisual, delay, 2.7f, "Tankbuster")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void ValknutCast(uint id, float delay)
    {
        Cast(id, AID.Valknut, delay, 2.7f, "Out");
    }

    private void HallOfStoneCast(uint id, float delay)
    {
        Cast(id, AID.HallOfStoneVisual, delay, 2.7f, "Puddles");
    }

    private void HallOfLeadHit(uint id, float delay)
    {
        ComponentCondition<HallOfLead>(id, delay, comp => comp.NumCasts > 0, "Slow circles")
            .ActivateOnEnter<HallOfLead>()
            .DeactivateOnExit<HallOfLead>();
    }

    private void HallOfSorrowHit(uint id, float delay)
    {
        ComponentCondition<HallOfSorrow>(id, delay, comp => comp.NumCasts > 0, "Raidwide")
            .ActivateOnEnter<HallOfSorrow>()
            .DeactivateOnExit<HallOfSorrow>()
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    // before 60% the lines (9.5s after the animation) land before valknut starts
    private void GagnrathThenValknut(uint id, float delay, float sorrowDelay, float linesDelay, float valknutDelay)
    {
        ComponentCondition<GungnirVisual>(id, delay, comp => comp.NumCasts > 0, "Gagnrath soon")
            .ActivateOnEnter<GungnirVisual>()
            .DeactivateOnExit<GungnirVisual>();
        HallOfSorrowHit(id + 0x10, sorrowDelay);
        ComponentCondition<GagnrathLines>(id + 0x20, linesDelay, comp => comp.NumCasts > 0, "Lines")
            .ActivateOnEnter<GagnrathLines>()
            .DeactivateOnExit<GagnrathLines>();
        ValknutCast(id + 0x30, valknutDelay);
    }

    // gungnir icon 0.1s before the animation, raidwide 4.1s after it, the spears land 0.8s later
    private void GungnirDrop(uint id, float delay)
    {
        ComponentCondition<GungnirVisual>(id, delay, comp => comp.NumCasts > 0, "Gungnir targets")
            .ActivateOnEnter<GungnirVisual>()
            .DeactivateOnExit<GungnirVisual>();
        ComponentCondition<HallOfSorrow>(id + 0x10, 4.1f, comp => comp.NumCasts > 0, "Raidwide")
            .ActivateOnEnter<HallOfSorrow>()
            .DeactivateOnExit<HallOfSorrow>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<GungnirDrops>(id + 0x20, 0.8f, comp => comp.NumCasts > 0, "Spreads")
            .ActivateOnEnter<GungnirDrops>()
            .DeactivateOnExit<GungnirDrops>();
    }

    // animation, raidwide 4.1s later, valknut 4.2s after that with the first lines hitting 1.2s into its cast
    private void GagnrathValknut(uint id, float delay)
    {
        ComponentCondition<GungnirVisual>(id, delay, comp => comp.NumCasts > 0, "Gagnrath soon")
            .ActivateOnEnter<GungnirVisual>()
            .DeactivateOnExit<GungnirVisual>();
        ComponentCondition<HallOfSorrow>(id + 0x10, 4.1f, comp => comp.NumCasts > 0, "Raidwide")
            .ActivateOnEnter<HallOfSorrow>()
            .DeactivateOnExit<HallOfSorrow>()
            .SetHint(StateMachine.StateHint.Raidwide);
        CastStart(id + 0x20, AID.Valknut, 4.2f)
            .ActivateOnEnter<GagnrathLines>();
        ComponentCondition<GagnrathLines>(id + 0x30, 1.2f, comp => comp.NumCasts > 0, "Lines")
            .DeactivateOnExit<GagnrathLines>();
        CastEnd(id + 0x40, 1.5f, "Out");
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 82, NameID = 887, Incomplete = true)]
public class T14UrthsFount(ModuleInit init) : BossModule(init, new(623, 79.24f), new ArenaBoundsCircle(20));
