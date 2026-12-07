namespace BossMod.Heavensward.Extreme.Ex4Nidhogg;

public enum OID : uint
{
    Boss = 0x15F0, // R12.000/2.700 (dragon/human form), x1
    NidhoggJump = 0x15F1, // R2.700, x0 (spawn during fight)
    NidhoggsFang = 0x15F3, // R1.000, x0 (spawn during fight)
    NidhoggsClaw = 0x15F4, // R1.000, x0 (spawn during fight)
    TheSablePrice = 0x15F5, // R1.000, x0 (spawn during fight)
    TheScarletPrice = 0x15F6, // R1.500, x0 (spawn during fight)
    ShadowBrobinyak = 0x15F7, // R3.960, x0 (spawn during fight)
    ShadowFalak = 0x15F8, // R4.900, x0 (spawn during fight)
    ShadowDragon = 0x15F9, // R3.400, x0 (spawn during fight)
    Helper = 0x15FA, // R0.500, x32
    HighJumpVoidzone = 0x1EA05C, // R0.500, x0 (spawn during fight), EventObj type
    DarkdragonDiveVoidzone = 0x1EA140 // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    AutoAttackDragon = 870, // Boss->player, no cast, single-target
    AutoAttackHuman = 871, // Boss->player, no cast, single-target
    AutoAttackAdds = 872, // ShadowBrobinyak/ShadowFalak->player, no cast, single-target

    TheScarletWhisper = 6037, // Boss->self, no cast, range 10+R 120-degree cone
    DeafeningBellow = 6038, // Boss->self, no cast, range 80 circle
    Cauterize = 6039, // Boss->self, 4.2s cast, range 80+R width 22 rect
    Touchdown = 6040, // Boss->self, no cast, range 80 circle
    Visual1 = 6041, // Boss->self, no cast, single-target
    HorridRoarFloor = 6042, // Helper->location, 3.2s cast, range 6 circle
    HorridRoarSky = 6043, // Helper->player, no cast, range 6 circle
    HotWingVisual = 6044, // Boss->self, 3.7s cast, single-target
    HotWing = 6045, // Helper->self, 3.7s cast, range 28 width 62 rect
    HotTailVisual = 6046, // Boss->self, 3.7s cast, single-target
    HotTail = 6047, // Helper->self, 3.7s cast, range 62 width 16 rect
    ElectricPredation = 6048, // ShadowFalak->self, no cast, range 8+R 120-degree cone
    TheSerpentsApple = 6051, // ShadowBrobinyak->self, no cast, range 8+R 90-degree cone
    OriginalSin = 6052, // ShadowBrobinyak->player, no cast, single-target
    RipperClaw = 6053, // ShadowDragon->self, 3.2s cast, range 5+R 90-degree cone
    Fireball = 6054, // ShadowDragon->location, 3.2s cast, range 6 circle
    BoneShaker = 6056, // ShadowDragon->self, no cast, range 80 circle
    FinalChorusVisual = 6057, // Boss->self, no cast, single-target
    FinalChorus = 6058, // Helper->self, no cast, range 80 circle
    Visual2 = 6059, // Boss->self, no cast, single-target
    FlareStar = 6060, // TheSablePrice->self, no cast, range 5+R circle
    EyeOfTheTyrant = 6061, // Boss->player, 4.7s cast, range 6 circle
    HighJump = 6062, // NidhoggJump->location, no cast, range 8 circle
    DarkdragonDiveVisual = 6063, // NidhoggJump->self, no cast, single-target
    DarkdragonDive = 6064, // Helper->self, 4.7s cast, range 5 circle
    DarkdragonDiveFail = 6065, // Helper->self, no cast, range 80 circle
    Geirskogul = 6066, // Boss/NidhoggJump->self, 2.7s cast, range 62+R width 8 rect
    SoulTether = 6067, // NidhoggJump->player, no cast, range 5 circle
    AlaMorn = 6068, // Boss->player, 3.7s cast, single-target
    Drachenlance = 6069, // Boss->self, no cast, range 10+R 90-degree cone
    BitterHate = 6070, // Helper->player, no cast, single-target
    DeadlyCurse = 6071, // Helper->player, no cast, single-target
    AkhMornFirst = 6072, // Boss->player, 4.7s cast, range 6 circle
    AkhMornRest = 6073, // Boss->player, no cast, range 6 circle
    FlameBlastVisual = 6074, // TheScarletPrice->self, 5.2s cast, single-target
    FlameBlast = 6075, // Helper->self, 10.2s cast, range 50 width 17 rect
    DeafeningBellowEnrage = 6076, // Boss->self, 9.7s cast, range 80 circle
    SelfDetonate = 6077, // NidhoggsFang/NidhoggsClaw->self, 51.7s cast, single-target
    SuperJumpVisual = 6105, // Boss->location, no cast, single-target
    SuperJump = 6106, // Helper->self, 8.7s cast, range 64 circle
    SelfDetonateAOE = 6211, // Helper->self, no cast, range 100 circle
    MortalChorus = 6282, // Boss->self, no cast, range 60 circle, knockback 15 away from source
    MortalChorusVisual = 6283, // Helper->self, no cast, single-target
    Bloodrage = 6506, // Helper->self, no cast, range 100 circle
    Visual3 = 6508 // Boss->self, no cast, single-target
}

public enum SID : uint
{
    Hysteria = 296, // Helper->player, extra=0x0
    Burns = 619, // Helper->player, extra=0x1
    BurnsPuddle = 250, // none->player, extra=0x0
    PhysicalVulnerabilityUp = 657, // ShadowBrobinyak->player, extra=0x1
    MagicVulnerabilityUp = 658, // ShadowFalak->player, extra=0x1
    VulnerabilityUp = 444, // ShadowDragon->player, extra=0x0
    Disease = 1114, // ShadowBrobinyak->player, extra=0x28
    BitterHate = 1066 // Helper->player, extra=0x1-0x8
}

public enum IconID : uint
{
    HorridRoar = 23, // player
    EyeOfTheTyrant = 62, // player
    HighJump = 76, // player
    AkhMorn = 305 // player
}

public enum TetherID : uint
{
    SoulTether = 1, // NidhoggJump->player
    Fangbound = 51 // player->NidhoggsFang
}

class Ex4NidhoggStates : StateMachineBuilder
{
    private int _numWhispers;
    private int _numBellows;
    private int _numLances;

    public Ex4NidhoggStates(BossModule module) : base(module)
    {
        SimplePhase(default, Phase1, "P1: Dragon")
            .ActivateOnEnter<Bloodrage>()
            .ActivateOnEnter<TheScarletWhisper>()
            .ActivateOnEnter<DeafeningBellow>()
            .ActivateOnEnter<Cauterize>()
            .ActivateOnEnter<HorridRoarFloor>()
            .ActivateOnEnter<HotWing>()
            .ActivateOnEnter<HotTail>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.Enemies((uint)OID.ShadowDragon).Count != 0;
        SimplePhase(1u, Phase2, "P2: Shadow dragons")
            .ActivateOnEnter<TheSerpentsApple>()
            .ActivateOnEnter<ElectricPredation>()
            .ActivateOnEnter<RipperClaw>()
            .ActivateOnEnter<Fireball>()
            .ActivateOnEnter<MortalChorus>()
            .ActivateOnEnter<FinalChorus>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.PrimaryActor.IsTargetable;
        SimplePhase(2u, Phase3, "P3: Human form")
            .ActivateOnEnter<Drachenlance>()
            .ActivateOnEnter<Geirskogul>()
            .ActivateOnEnter<AlaMorn>()
            .ActivateOnEnter<Fangbound>()
            .ActivateOnEnter<SelfDetonate>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Bloodrage>()?.NumCasts ?? 0) != 0;
        DeathPhase(3u, Phase4)
            .ActivateOnEnter<TheScarletWhisper>()
            .ActivateOnEnter<DeafeningBellow>()
            .ActivateOnEnter<Cauterize>()
            .ActivateOnEnter<HorridRoarFloor>()
            .ActivateOnEnter<HotWing>()
            .ActivateOnEnter<HotTail>();
    }

    private void Phase1(uint id)
    {
        ScarletWhisper(id, 6.2f);
        DeafeningBellow(id + 0x10000u, 7.1f);
        ScarletWhisper(id + 0x20000u, 6.3f);
        for (var i = 1u; i <= 3u; ++i)
            Phase1Cycle(id + i * 0x100000u, i == 1u ? 9.2f : 11.2f);
        SimpleState(id + 0x400000u, 100f, "Adds");
    }

    private void Phase1Cycle(uint id, float delay)
    {
        CauterizeDouble(id, delay);
        ScarletWhisper(id + 0x10000u, 3.1f);
        DeafeningBellow(id + 0x20000u, 5.2f);
        ScarletWhisper(id + 0x30000u, 4.1f);
        HotWingTail(id + 0x40000u, 7.4f);
        DeafeningBellow(id + 0x50000u, 10.2f);
        ScarletWhisper(id + 0x60000u, 4.2f);
        DeafeningBellow(id + 0x70000u, 5.1f);
        ScarletWhisper(id + 0x80000u, 4.2f);
    }

    private void Phase2(uint id)
    {
        ComponentCondition<MortalChorus>(id, 73.3f, static comp => comp.NumCasts != 0, "Knockback", 20f)
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<FinalChorus>(id + 0x10u, 20.3f, static comp => comp.NumCasts != 0, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
        Targetable(id + 0x20u, true, 6.9f, "Boss reappears");
    }

    private void Phase3(uint id)
    {
        Drachenlance(id, 6.2f);
        Timeout(id + 0x10000u, 4.0f, "Jump markers");
        Drachenlance(id + 0x20000u, 2.1f);
        Timeout(id + 0x30000u, 3.0f, "High jumps");
        ComponentCondition<Geirskogul>(id + 0x40000u, 3.1f, static comp => comp.Casters.Count != 0);
        ComponentCondition<Geirskogul>(id + 0x40001u, 3.0f, static comp => comp.Casters.Count == 0, "Lines");
        Timeout(id + 0x50000u, 3.2f, "Soul tether")
            .SetHint(StateMachine.StateHint.Tankbuster);
        AlaMorn(id + 0x60000u, 5.0f);
        Drachenlance(id + 0x70000u, 6.2f);

        ComponentCondition<SelfDetonate>(id + 0x80000u, 8.3f, static comp => comp.Casters.Count != 0, "Fang & Claw");
        AlaMorn(id + 0x90000u, 4.0f);
        EyeOfTheTyrant(id + 0xA0000u, 3.2f);
        EyeOfTheTyrant(id + 0xB0000u, 17.3f);
        AlaMorn(id + 0xC0000u, 3.5f);
        ComponentCondition<SelfDetonate>(id + 0xD0000u, 6.1f, static comp => comp.Casters.Count == 0, "Fang & Claw enrage", 50f);
        AlaMorn(id + 0xE0000u, 6.1f);
        Drachenlance(id + 0xF0000u, 4.2f);

        Targetable(id + 0x100000u, false, 2.0f, "Boss disappears");
        Timeout(id + 0x110000u, 2.3f, "");
        Timeout(id + 0x110001u, 5.0f, "Towers")
            .ActivateOnEnter<SuperJump>();
        Timeout(id + 0x120000u, 3.0f, "Jump markers");
        ComponentCondition<Geirskogul>(id + 0x120010u, 0.3f, static comp => comp.Casters.Count != 0);
        ComponentCondition<Geirskogul>(id + 0x120011u, 3.0f, static comp => comp.Casters.Count == 0, "Lines");
        Timeout(id + 0x120020u, 1.9f, "High jumps");
        ComponentCondition<SuperJump>(id + 0x120030u, 0.1f, static comp => comp.Casters.Count != 0);
        Timeout(id + 0x120040u, 1.0f, "Soul tether")
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<Geirskogul>(id + 0x120050u, 2.0f, static comp => comp.Casters.Count != 0);
        ComponentCondition<Geirskogul>(id + 0x120051u, 3.0f, static comp => comp.Casters.Count == 0, "Lines");
        ComponentCondition<SuperJump>(id + 0x120060u, 2.9f, static comp => comp.NumCasts != 0, "Super jump")
            .DeactivateOnExit<SuperJump>();
        Targetable(id + 0x130000u, true, 3.1f, "Boss reappears");

        Drachenlance(id + 0x140000u, 6.2f);
        AlaMorn(id + 0x150000u, 4.1f);
        Drachenlance(id + 0x160000u, 5.2f);
        Targetable(id + 0x170000u, false, 7.1f, "Boss disappears");
        SimpleState(id + 0x180000u, 100f, "Phase 4");
    }

    private void Phase4(uint id)
    {
        _numWhispers = 0;
        _numBellows = 0;
        Cast(id, AID.Cauterize, 4.6f, 4.5f, "Cauterize")
            .ActivateOnEnter<Touchdown>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<Touchdown>(id + 0x10u, 5.2f, static comp => comp.NumCasts != 0, "Touchdown")
            .DeactivateOnExit<Touchdown>()
            .SetHint(StateMachine.StateHint.Raidwide);
        Targetable(id + 0x20u, true, 2.0f, "Boss reappears");

        AkhMorn(id + 0x10000u, 3.1f, 3);
        FlameBlastWing(id + 0x20000u, 11.2f);
        AkhMorn(id + 0x30000u, 2.6f, 4);
        ScarletWhisper(id + 0x40000u, 6.2f);
        DeafeningBellow(id + 0x50000u, 5.1f);
        ScarletWhisper(id + 0x60000u, 4.2f);
        DeafeningBellow(id + 0x70000u, 5.2f);
        FlameBlastTail(id + 0x80000u, 8.3f);
        DeafeningBellow(id + 0x90000u, 5.3f);
        AkhMorn(id + 0xA0000u, 4.1f, 5);
        ScarletWhisper(id + 0xB0000u, 6.1f);
        DeafeningBellow(id + 0xC0000u, 5.2f);
        ScarletWhisper(id + 0xD0000u, 4.2f);
        DeafeningBellow(id + 0xE0000u, 5.2f);
        FlameBlastWing(id + 0xF0000u, 8.3f);
        AkhMorn(id + 0x100000u, 2.6f, 6);
        Cast(id + 0x110000u, AID.DeafeningBellowEnrage, 1.1f, 10f, "Enrage");
    }

    private void ScarletWhisper(uint id, float delay)
    {
        var n = ++_numWhispers;
        ComponentCondition<TheScarletWhisper>(id, delay, comp => comp.NumCasts >= n, "Cleave");
    }

    private void DeafeningBellow(uint id, float delay)
    {
        var n = ++_numBellows;
        ComponentCondition<DeafeningBellow>(id, delay, comp => comp.NumCasts >= n, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void Drachenlance(uint id, float delay)
    {
        var n = ++_numLances;
        ComponentCondition<Drachenlance>(id, delay, comp => comp.NumCasts >= n, "Cleave");
    }

    private void AlaMorn(uint id, float delay)
    {
        Cast(id, AID.AlaMorn, delay, 4.0f, "Tankbuster")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void EyeOfTheTyrant(uint id, float delay)
    {
        Cast(id, AID.EyeOfTheTyrant, delay, 5.0f, "Stack");
    }

    private void CauterizeDouble(uint id, float delay)
    {
        Targetable(id, false, delay, "Boss disappears")
            .ActivateOnEnter<Touchdown>();
        Cast(id + 0x10u, AID.Cauterize, 3.8f, 4.5f, "Cauterize 1");
        Cast(id + 0x20u, AID.Cauterize, 4.8f, 4.5f, "Cauterize 2");
        ComponentCondition<Touchdown>(id + 0x30u, 5.2f, static comp => comp.NumCasts != 0, "Touchdown")
            .DeactivateOnExit<Touchdown>()
            .SetHint(StateMachine.StateHint.Raidwide);
        Targetable(id + 0x40u, true, 2.0f, "Boss reappears");
    }

    private void HotWingTail(uint id, float delay)
    {
        CastMulti(id, [AID.HotWingVisual, AID.HotTailVisual], delay, 4.0f, "Hot wing/tail 1");
        CastMulti(id + 0x10u, [AID.HotWingVisual, AID.HotTailVisual], 3.2f, 4.0f, "Hot wing/tail 2");
    }

    private void AkhMorn(uint id, float delay, int restHits)
    {
        Cast(id, AID.AkhMornFirst, delay, 5.0f, "Akh Morn 1")
            .ActivateOnEnter<AkhMorn>();
        ComponentCondition<AkhMorn>(id + 0x10u, 2.1f + 1.1f * (restHits - 1), comp => comp.NumRestHits >= restHits, $"Akh Morn {restHits + 1}")
            .DeactivateOnExit<AkhMorn>();
    }

    private void FlameBlastWing(uint id, float delay)
    {
        Timeout(id, delay, "Flame blast bait");
        Cast(id + 0x10u, AID.HotWingVisual, 2.4f, 4.0f, "Hot wing");
        Timeout(id + 0x20u, 4.0f, "Flame blast 1");
        Timeout(id + 0x30u, 5.5f, "Flame blast 2");
    }

    private void FlameBlastTail(uint id, float delay)
    {
        Timeout(id, delay, "Flame blast bait");
        Timeout(id + 0x10u, 10.5f, "Flame blast 1");
        CastStart(id + 0x20u, AID.HotTailVisual, 1.7f);
        Timeout(id + 0x30u, 0.3f, "Flame blast 2");
        Timeout(id + 0x40u, 3.5f, "Flame blast 3");
        CastEnd(id + 0x50u, 0.3f, "Hot tail");
    }
}

class TheScarletWhisper(BossModule module) : Components.Cleave(module, AID.TheScarletWhisper, new AOEShapeCone(22f, 60f.Degrees()));
class Drachenlance(BossModule module) : Components.Cleave(module, AID.Drachenlance, new AOEShapeCone(12.7f, 45f.Degrees()));
class DeafeningBellow(BossModule module) : Components.CastCounter(module, AID.DeafeningBellow);
class Touchdown(BossModule module) : Components.CastCounter(module, AID.Touchdown);
class HorridRoarFloor(BossModule module) : Components.StandardAOEs(module, AID.HorridRoarFloor, 6f);
class HotWing(BossModule module) : Components.StandardAOEs(module, AID.HotWing, new AOEShapeRect(28.5f, 31f));
class HotTail(BossModule module) : Components.StandardAOEs(module, AID.HotTail, new AOEShapeRect(62.5f, 8f));

class TheSerpentsApple(BossModule module) : Components.Cleave(module, AID.TheSerpentsApple, new AOEShapeCone(12f, 45f.Degrees()), (uint)OID.ShadowBrobinyak);
class ElectricPredation(BossModule module) : Components.Cleave(module, AID.ElectricPredation, new AOEShapeCone(12.9f, 60f.Degrees()), (uint)OID.ShadowFalak);
class RipperClaw(BossModule module) : Components.StandardAOEs(module, AID.RipperClaw, new AOEShapeCone(8.4f, 45f.Degrees()));
class Fireball(BossModule module) : Components.StandardAOEs(module, AID.Fireball, 6f);
class MortalChorus(BossModule module) : Components.CastCounter(module, AID.MortalChorus);
class FinalChorus(BossModule module) : Components.CastCounter(module, AID.FinalChorus);

class Geirskogul(BossModule module) : Components.StandardAOEs(module, AID.Geirskogul, new AOEShapeRect(64.7f, 4f));
class AlaMorn(BossModule module) : Components.SingleTargetCast(module, AID.AlaMorn);
class SelfDetonate(BossModule module) : Components.CastHint(module, AID.SelfDetonate, "Kill the Fang and the Claw!", true);
class SuperJump(BossModule module) : Components.ProximityAOEs(module, AID.SuperJump, 20f);
// TODO: FlareStar (BMR Voidzone) not ported
// TODO: HighJumpVoidzone (BMR Voidzone) not ported
// TODO: DarkdragonDiveVoidzone (BMR Voidzone) not ported

class Bloodrage : Components.CastCounter
{
    public Bloodrage(BossModule module) : base(module, AID.Bloodrage)
    {
        KeepOnPhaseChange = true;
    }
}

class Cauterize(BossModule module) : Components.GenericAOEs(module, AID.Cauterize)
{
    private static readonly AOEShapeRect _shape = new(92f, 11f);
    private AOEInstance[] _aoe = [];
    private WPos _lastOrigin;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void Update()
    {
        var boss = Module.PrimaryActor;
        if (_aoe.Length != 0 || boss.IsTargetable)
            return;
        var pos = boss.Position;
        var offset = pos - Arena.Center;
        var dist = Math.Max(Math.Abs(offset.X), Math.Abs(offset.Z));
        if (dist is > 30f and < 35f && !pos.AlmostEqual(_lastOrigin, 1f))
        {
            _lastOrigin = pos;
            _aoe = [new(_shape, pos, boss.Rotation, WorldState.FutureTime(6.2f))];
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            _lastOrigin = caster.Position;
            _aoe = [new(_shape, spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell, 0.3f))];
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            _aoe = [];
        }
    }
}

// TODO: LocationSpread (BMR SpreadFromIcon) not ported

// TODO: HorridRoarSky (BMR LocationSpread) not ported

// TODO: HighJump (BMR LocationSpread) not ported

// TODO: SoulTether (BMR BaitAwayTethers) not ported

class Fangbound(BossModule module) : BossComponent(module)
{
    public BitMask Players;

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Fangbound && Raid.FindSlot(source.InstanceID) is var slot && slot >= 0)
            Players.Set(slot);
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.Fangbound && Raid.FindSlot(source.InstanceID) is var slot && slot >= 0)
            Players.Clear(slot);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Players[slot])
            hints.Add("Fangbound: avoid taking damage!", false);
    }
}

// TODO: EyeOfTheTyrant (BMR StackWithCastTargets) not ported

// TODO: DarkdragonDive (BMR CastTowers) not ported

class AkhMorn(BossModule module) : Components.StackWithCastTargets(module, AID.AkhMornFirst, 6f, 6)
{
    private readonly HashSet<ulong> _inProgress = [];
    public int NumRestHits;

    public override void OnCastFinished(Actor caster, ActorCastInfo spell) { }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        var stacks = System.Runtime.InteropServices.CollectionsMarshal.AsSpan(Stacks);
        var len = stacks.Length;
        switch (spell.Action.ID)
        {
            case (uint)AID.AkhMornFirst:
                var idx = -1;
                for (var i = 0; i < len; ++i)
                {
                    var s = stacks[i];
                    if (s.Target.InstanceID == spell.MainTargetID)
                    {
                        idx = i;
                        break;
                    }
                    if (!_inProgress.Contains(s.Target.InstanceID) && (idx < 0 || s.Activation < stacks[idx].Activation))
                        idx = i;
                }
                if (idx >= 0)
                {
                    stacks[idx].Activation = WorldState.FutureTime(2.2f);
                    _inProgress.Add(stacks[idx].Target.InstanceID);
                }
                break;
            case (uint)AID.AkhMornRest:
                ++NumRestHits;
                var next = WorldState.FutureTime(1.1f);
                for (var i = 0; i < len; ++i)
                {
                    if (_inProgress.Contains(stacks[i].Target.InstanceID))
                        stacks[i].Activation = next;
                }
                break;
        }
    }

    public override void Update()
    {
        base.Update();
        var cutoff = WorldState.CurrentTime.AddSeconds(-0.8f);
        for (var i = Stacks.Count - 1; i >= 0; --i)
        {
            var s = Stacks[i];
            if (s.Activation < cutoff)
            {
                _inProgress.Remove(s.Target.InstanceID);
                Stacks.RemoveAt(i);
                ++NumFinishedStacks;
            }
        }
    }
}

// TODO: BitterHate (BMR BossComponent) not ported

// TODO: FlameBlast (BMR GenericAOEs) not ported

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 170, NameID = 3458, Incomplete = true)]
public class Ex4Nidhogg(ModuleInit init) : BossModule(init, default, new ArenaBoundsSquare(21.5f))
{
    private static readonly uint[] _adds = [(uint)OID.ShadowBrobinyak, (uint)OID.ShadowFalak, (uint)OID.ShadowDragon, (uint)OID.NidhoggsFang, (uint)OID.NidhoggsClaw];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        foreach (var oid in _adds)
            Arena.Actors(Enemies(oid), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var e in hints.PotentialTargets)
        {
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.ShadowBrobinyak => 3,
                (uint)OID.ShadowFalak => 2,
                (uint)OID.ShadowDragon or (uint)OID.NidhoggsFang => 1,
                (uint)OID.NidhoggsClaw => AIHints.Enemy.PriorityInvincible,
                _ => 0
            };
        }
    }
}
