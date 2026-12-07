namespace BossMod.Heavensward.Extreme.Ex2Ravana;

public enum OID : uint
{
    Boss = 0xEB5, // R3.500, x1
    MoonGana = 0xEB7, // R1.000, x0 (spawn during fight)
    SpiritGana = 0xEB9, // R0.600, x0 (spawn during fight)
    RavanasWill = 0xEBB, // R1.000, x0 (spawn during fight)
    Chandrahas = 0xEBD, // R0.700, x0 (spawn during fight)
    IronGate = 0x10A2, // R7.000, x8
    RavanaClone = 0x1202, // R3.500, x14
    ChandrahasHelper = 0x1336, // R3.500, x1
    Helper = 0x13D3, // R0.500, x18
    LiberationPuddle = 0x1E9C14, // R0.500, x0 (spawn during fight), EventObj type
    BarrierS = 0x1E9989, // R0.500, x1, EventObj type
    BarrierSW = 0x1E998A, // R0.500, x1, EventObj type
    BarrierW = 0x1E998B, // R0.500, x1, EventObj type
    BarrierNW = 0x1E998C, // R0.500, x1, EventObj type
    BarrierN = 0x1E998D, // R0.500, x1, EventObj type
    BarrierNE = 0x1E998E, // R0.500, x1, EventObj type
    BarrierE = 0x1E998F, // R0.500, x1, EventObj type
    BarrierSE = 0x1E9990, // R0.500, x1, EventObj type
    FireFloorCross = 0x1E9991 // R0.500, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 5092, // Boss->player, no cast, single-target

    DragonflyAvatar = 3712, // Boss->self, no cast, single-target
    ScorpionAvatar = 3713, // Boss->self, no cast, single-target
    BeetleAvatar = 3714, // Boss->self, no cast, single-target
    FallingLaughter = 3730, // MoonGana/SpiritGana->self, 9.7s cast, single-target
    ChandrahasSpawn = 3732, // Chandrahas->location, no cast, single-target
    BlindingBlade = 3743, // Boss->self, no cast, range 7+R cone
    TheSeeingLeft = 3744, // Boss->self, 1.2s cast, single-target
    TheSeeingRight = 3745, // Boss->self, 1.2s cast, single-target
    TheSeeingWings = 3746, // Boss->self, 1.2s cast, single-target
    Revengeance = 3747, // Boss->player, no cast, single-target
    Tapasya = 3748, // Boss->self, no cast, range 9+R 120-degree cone, knockback 2 away from source
    TapasyaFollowUp = 3749, // Helper->self, no cast, range 12 120-degree cone, knockback 2 away from source
    AtmaLinga = 3750, // Boss->self, no cast, range 40 circle
    SwiftLiberation = 3751, // Boss->self, 16.7s cast, single-target
    SwiftLiberationDash = 3752, // Boss/RavanaClone->location, no cast, width 8 rect charge
    SwiftLiberationVisual = 3753, // Boss->self, 2.7s cast, single-target
    SwiftLiberationRect = 3754, // Helper->self, 3.7s cast, range 44 width 8 rect
    LiberationSpread = 3755, // RavanaClone->player, no cast, range 12 circle
    FinalLiberation = 3756, // Boss->self, 16.7s cast, single-target
    FinalLiberationDash = 3757, // Boss/RavanaClone->location, no cast, width 8 rect charge
    LiberationDonut = 3758, // Boss->self, 2.7s cast, range 6-20 donut
    LiberationCircle = 3759, // Boss->self, 2.7s cast, range 15 circle, knockback 30 away from source
    BlessingOfFireVisual = 3760, // Boss->self, no cast, single-target
    WarlordShell = 3761, // Boss->self, 1.7s cast, single-target
    WarlordFlame = 3762, // Boss->self, no cast, range 40 circle, knockback 40 away from source
    BloodyFuller = 3763, // Boss->self, 4.7s cast, range 100 circle
    LaughingMoonFirst = 3764, // RavanaClone->location, no cast, range 40 width 0 rect
    Chandrahas = 3765, // ChandrahasHelper->self, no cast, range 40 circle
    TheRoseOfConviction = 3766, // Boss->self, no cast, single-target
    TheRoseOfConquest = 3767, // RavanasWill->self, no cast, range 6 circle
    PillarsOfHeaven = 3768, // Boss->self, 2.7s cast, range 40 circle, knockback 40 away from source
    LaughingRose = 3769, // Boss->player, no cast, range 6 circle
    Surpanakha = 3770, // Boss->self, no cast, range 40+R cone
    TheRoseOfHate = 3771, // Boss->self, 2.7s cast, range 40+R width 8 rect
    PreludeToLiberation = 3772, // Boss->self, 15.7s cast, range 15 circle
    PreludeToLiberationVisual = 3773, // Boss->self, 2.7s cast, single-target
    PreludeToLiberationRect = 3774, // Helper->self, no cast, range 40 width 8 rect
    PreludeToLiberationSpread = 3775, // RavanaClone->player, no cast, range 12 circle
    Liberation = 3776, // Boss->self, 15.7s cast, range 40+R 270-degree cone, knockback 10 away from source
    LiberationClone = 3777, // Boss/RavanaClone->self, no cast, range 12 circle
    LiberationCharge = 3778, // Boss/RavanaClone->self, 0.7s cast, range 44 width 16 rect
    PhaseVisual1 = 4761, // Helper->self, no cast, single-target
    LaughingMoon = 4767, // RavanaClone->location, no cast, range 40 width 0 rect
    BladesOfCarnageAndLiberation = 4986, // Boss->self, no cast, single-target
    Fire = 5017, // MoonGana->player, 0.7s cast, single-target
    Blizzard = 5018, // SpiritGana->player, 0.7s cast, single-target
    PreludeToLiberationLine = 5052, // Helper->self, 3.7s cast, range 40 width 8 rect
    LiberationDonutHelper = 5060, // Helper->self, 2.7s cast, range 6-20 donut
    FinalLiberationSpread = 5135, // RavanaClone->player, no cast, range 12 circle
    PhaseVisual2 = 5055, // Helper->self, no cast, single-target
    PhaseVisual3 = 5056 // Helper->self, no cast, single-target
}

public enum SID : uint
{
    Prey = 420, // Boss->player, extra=0x0
    DirectionalParry = 680, // Boss->Boss, extra=0x7/0xB/0xE
    BlessingOfEarth = 683, // Boss->Boss, extra=0x0
    BlessingOfFire = 684, // Boss->Boss, extra=0x0
    Fetters = 770 // Boss->player, extra=0x0
}

public enum IconID : uint
{
    LaughingRose = 32, // player
    Prey = 41, // player
    SwiftLiberation1 = 50, // player
    SwiftLiberation2 = 51, // player
    SwiftLiberation3 = 52, // player
    SwiftLiberation4 = 53, // player
    LiberationSpread = 57 // player
}

public enum TetherID : uint
{
    RavanasWill = 17 // RavanasWill->player
}

class Ex2RavanaStates : StateMachineBuilder
{
    private int _numBlades;
    private int _numAtma;

    public Ex2RavanaStates(BossModule module) : base(module)
    {
        SimplePhase(default, Phase1, "P1: Dragonfly")
            .ActivateOnEnter<Avatars>()
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<AtmaLinga>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumScorpion ?? 0) >= 1;
        SimplePhase(1u, Phase2, "P2: Prelude & Liberation")
            .ActivateOnEnter<PreludeToLiberation>()
            .ActivateOnEnter<PreludeToLiberationLine>()
            .ActivateOnEnter<Liberation>()
            .ActivateOnEnter<LiberationClones>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumDragonfly ?? 0) >= 1;
        SimplePhase(2u, Phase3, "P3: Gana")
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<AtmaLinga>()
            .ActivateOnEnter<BloodyFuller>()
            .ActivateOnEnter<Chandrahas>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumBeetle ?? 0) >= 1;
        SimplePhase(3u, Phase4, "P4: Beetle")
            .ActivateOnEnter<PillarsOfHeaven>()
            .ActivateOnEnter<TheRoseOfConquestOrbs>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumScorpion ?? 0) >= 2;
        SimplePhase(4u, Phase5, "P5: Swift & Final Liberation")
            .ActivateOnEnter<SwiftLiberation>()
            .ActivateOnEnter<SwiftLiberationCharges>()
            .ActivateOnEnter<FinalLiberation>()
            .ActivateOnEnter<LiberationDonut>()
            .ActivateOnEnter<LiberationCircle>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumDragonfly ?? 0) >= 2;
        SimplePhase(5u, Phase6, "P6: Dragonfly")
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<AtmaLinga>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<Avatars>()?.NumBeetle ?? 0) >= 2;
        SimplePhase(6u, Phase4, "P7: Beetle")
            .ActivateOnEnter<PillarsOfHeaven>()
            .ActivateOnEnter<TheRoseOfConquestOrbs>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.FindComponent<Avatars>() is Avatars a && (a.NumScorpion >= 3 || a.NumDragonfly >= 3);
        DeathPhase(7u, PhaseLoop)
            .ActivateOnEnter<Chandrahas>()
            .ActivateOnEnter<BlindingBlade>()
            .ActivateOnEnter<AtmaLinga>()
            .ActivateOnEnter<BloodyFuller>()
            .ActivateOnEnter<PreludeToLiberation>()
            .ActivateOnEnter<PreludeToLiberationLine>()
            .ActivateOnEnter<Liberation>()
            .ActivateOnEnter<LiberationClones>()
            .ActivateOnEnter<SwiftLiberation>()
            .ActivateOnEnter<SwiftLiberationCharges>()
            .ActivateOnEnter<FinalLiberation>()
            .ActivateOnEnter<LiberationDonut>()
            .ActivateOnEnter<LiberationCircle>()
            .ActivateOnEnter<PillarsOfHeaven>()
            .ActivateOnEnter<TheRoseOfConquestOrbs>();
    }

    private void Phase1(uint id)
    {
        for (var i = 0u; i < 5u; ++i)
        {
            var cid = id + i * 0x100000u;
            BladeSeeingAtma(cid, i == 0u ? 6.2f : 9.2f, 4.2f);
            Tapasya(cid + 0x10000u, 6.2f);
            AtmaLinga(cid + 0x20000u, 7.2f);
            BladeSeeingAtma(cid + 0x30000u, 3.1f, 5.2f);
        }
        SimpleState(id + 0x800000u, 100f, "Scorpion");
    }

    private void Phase2(uint id)
    {
        Cast(id, AID.PreludeToLiberation, 9.4f, 16f, "Out of center");
        ComponentCondition<PreludeToLiberationLine>(id + 0x10u, 4.2f, static comp => comp.Casters.Count != 0);
        ComponentCondition<PreludeToLiberationLine>(id + 0x11u, 3.9f, static comp => comp.NumCasts != 0, "Lines");
        Timeout(id + 0x20u, 6.2f, "Spreads");
        Cast(id + 0x30u, AID.Liberation, 9.8f, 16f, "Behind boss");
        ComponentCondition<LiberationClones>(id + 0x40u, 4.2f, static comp => comp.NumCasts >= 1, "Clone 1");
        ComponentCondition<LiberationClones>(id + 0x41u, 3f, static comp => comp.NumCasts >= 4, "Clone 4");
        Timeout(id + 0x50u, 4f, "Charge 1");
        Timeout(id + 0x51u, 4.5f, "Charge 4");
        SimpleState(id + 0x60u, 100f, "Dragonfly");
    }

    private void Phase3(uint id)
    {
        Cast(id, AID.WarlordShell, 5.1f, 2f, "Shell");
        Seeing(id + 0x10u, 3.6f);
        Seeing(id + 0x20u, 6.4f);
        ComponentCondition<BloodyFuller>(id + 0x100u, 80.9f, static comp => comp.Casters.Count != 0, "Bloody Fuller");
        ComponentCondition<BloodyFuller>(id + 0x101u, 5f, static comp => comp.NumCasts != 0, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<Chandrahas>(id + 0x110u, 10.7f, static comp => comp.NumCasts != 0, "Chandrahas", 15f)
            .SetHint(StateMachine.StateHint.Raidwide);
        SimpleState(id + 0x120u, 100f, "Beetle");
    }

    private void Phase4(uint id)
    {
        Cast(id, AID.PillarsOfHeaven, 5f, 3f, "Knockback")
            .SetHint(StateMachine.StateHint.Raidwide);
        Timeout(id + 0x10u, 7.1f, "Stack");
        Timeout(id + 0x20u, 16.2f, "Surpanakha 1")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Timeout(id + 0x21u, 6.5f, "Surpanakha 4")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Cast(id + 0x30u, AID.TheRoseOfHate, 5.5f, 3f, "Line");
        Timeout(id + 0x40u, 5.7f, "Surpanakha 5")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Timeout(id + 0x41u, 15.8f, "Surpanakha 12")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Cast(id + 0x50u, AID.PillarsOfHeaven, 2.1f, 3f, "Knockback")
            .SetHint(StateMachine.StateHint.Raidwide);
        Timeout(id + 0x60u, 7.1f, "Stack");
        SimpleState(id + 0x70u, 100f, "Scorpion");
    }

    private void Phase5(uint id)
    {
        Cast(id, AID.SwiftLiberation, 9.4f, 17f, "Swift Liberation");
        ComponentCondition<SwiftLiberationCharges>(id + 0x10u, 0.2f, static comp => comp.NumCasts >= 1, "Charge 1");
        ComponentCondition<SwiftLiberationCharges>(id + 0x11u, 9f, static comp => comp.NumCasts >= 4, "Charge 4");
        Timeout(id + 0x20u, 4.2f, "Lines");
        Timeout(id + 0x30u, 3.2f, "Spreads");
        Cast(id + 0x40u, AID.FinalLiberation, 9.6f, 17f, "Final Liberation");
        Timeout(id + 0x50u, 0.1f, "Charges 1");
        Timeout(id + 0x60u, 8f, "Spreads");
        Timeout(id + 0x70u, 0.1f, "Charges 2");
        Cast(id + 0x80u, AID.LiberationDonut, 3f, 3f, "In");
        Cast(id + 0x90u, AID.LiberationCircle, 3.1f, 3f, "Out");
        SimpleState(id + 0xA0u, 100f, "Dragonfly");
    }

    private void Phase6(uint id)
    {
        _numAtma = 0;
        Cast(id, AID.WarlordShell, 5f, 2f, "Shell");
        Seeing(id + 0x10u, 3.6f);
        AtmaLinga(id + 0x20u, 4.2f);
        Seeing(id + 0x30u, 2.3f);
        SimpleState(id + 0x40u, 100f, "Beetle");
    }

    private void PhaseLoop(uint id)
    {
        ComponentCondition<BloodyFuller>(id, 60f, static comp => comp.Casters.Count != 0, "Enrage", 10000f)
            .SetHint(StateMachine.StateHint.Raidwide);
        SimpleState(id + 0x10u, 10000f, "Chandrahas loop");
    }

    private void BladeSeeingAtma(uint id, float delay, float atmaDelay)
    {
        BlindingBlade(id, delay);
        Seeing(id + 0x100u, 3.3f);
        AtmaLinga(id + 0x200u, atmaDelay);
    }

    private void BlindingBlade(uint id, float delay)
    {
        var n = ++_numBlades;
        ComponentCondition<BlindingBlade>(id, delay, comp => comp.NumCasts >= n, "Cleave")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Seeing(uint id, float delay)
    {
        CastMulti(id, [AID.TheSeeingLeft, AID.TheSeeingRight, AID.TheSeeingWings], delay, 1.5f, "Parry");
    }

    private void AtmaLinga(uint id, float delay)
    {
        var n = ++_numAtma;
        ComponentCondition<AtmaLinga>(id, delay, comp => comp.NumCasts >= n, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void Tapasya(uint id, float delay)
    {
        Timeout(id, delay, "Tapasya");
    }
}

class Avatars : BossComponent
{
    public Avatars(BossModule module) : base(module)
    {
        KeepOnPhaseChange = true;
    }

    public int NumScorpion;
    public int NumDragonfly;
    public int NumBeetle;
    public bool Dragonfly = true;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.ScorpionAvatar:
                ++NumScorpion;
                Dragonfly = false;
                break;
            case (uint)AID.DragonflyAvatar:
                ++NumDragonfly;
                Dragonfly = true;
                break;
            case (uint)AID.BeetleAvatar:
                ++NumBeetle;
                Dragonfly = false;
                break;
        }
    }
}

// TODO: IronGates (BMR BossComponent) not ported

class BlindingBlade(BossModule module) : Components.Cleave(module, AID.BlindingBlade, new AOEShapeCone(10.5f, 45f.Degrees()))
{
    private bool Active => Module.FindComponent<Avatars>()?.Dragonfly ?? true;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Active)
            base.AddHints(slot, actor, hints);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Active)
            base.AddAIHints(slot, actor, assignment, hints);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (Active)
            base.DrawArenaForeground(pcSlot, pc);
    }
}
class AtmaLinga(BossModule module) : Components.CastCounter(module, AID.AtmaLinga);
class BloodyFuller(BossModule module) : Components.RaidwideCast(module, AID.BloodyFuller);
class Chandrahas(BossModule module) : Components.CastCounter(module, AID.Chandrahas);

// TODO: TheSeeing (BMR DirectionalParry) not ported

// TODO: Tapasya (BMR GenericAOEs) not ported

// TODO: WarlordFlame (BMR GenericKnockback) not ported

class PreludeToLiberation(BossModule module) : Components.StandardAOEs(module, AID.PreludeToLiberation, 15f);
class PreludeToLiberationLine(BossModule module) : Components.StandardAOEs(module, AID.PreludeToLiberationLine, new AOEShapeRect(40f, 4f));
class Liberation(BossModule module) : Components.StandardAOEs(module, AID.Liberation, new AOEShapeCone(43.5f, 135f.Degrees()));
class LiberationDonut(BossModule module) : Components.StandardAOEs(module, AID.LiberationDonut, new AOEShapeDonut(6f, 20f));
class LiberationCircle(BossModule module) : Components.StandardAOEs(module, AID.LiberationCircle, 15f);

// TODO: AOEBarrierKnockback (BMR KnockbackFromCastTarget) not ported

// TODO: LiberationKnockback (BMR AOEBarrierKnockback) not ported
// TODO: LiberationCircleKnockback (BMR AOEBarrierKnockback) not ported
class SwiftLiberation(BossModule module) : Components.CastHint(module, AID.SwiftLiberation, "Numbered targets: go to your edge, then back to the center", true);
class FinalLiberation(BossModule module) : Components.CastHint(module, AID.FinalLiberation, "Prey targets: go to opposite edges, others stay off the charge lines", true);

// TODO: LiberationPuddles (BMR GenericAOEs) not ported

// TODO: LocationSpread (BMR SpreadFromIcon) not ported

// TODO: LiberationSpread (BMR LocationSpread) not ported

class LiberationClones(BossModule module) : Components.GenericAOEs(module, AID.LiberationClone)
{
    private DateTime _activation;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => [];

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Liberation)
            _activation = WorldState.FutureTime(4.2f);
        else if (spell.Action == WatchedAction && ++NumCasts >= 4)
            _activation = default;
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_activation != default)
            hints.AddForbiddenZone(ShapeDistance.InvertedCircle(Arena.Center, 5f), _activation);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_activation != default)
            hints.Add("Stay in the center for the clone landings!", (actor.Position - Arena.Center).LengthSq() > 25f);
    }
}

// TODO: LiberationCharges (BMR GenericAOEs) not ported

// TODO: SwiftLiberationRect (BMR GenericAOEs) not ported

class SwiftLiberationCharges(BossModule module) : Components.GenericAOEs(module, AID.SwiftLiberationDash)
{
    private const float HalfWidth = 4f;
    private const float EdgeDistance = 19.2f;
    private readonly Actor?[] _targets = new Actor?[4];
    private readonly List<AOEInstance> _aoes = [];
    private DateTime _first;
    private WPos _start;

    private int OrderOf(Actor actor)
    {
        for (var i = 0; i < 4; ++i)
        {
            if (_targets[i] == actor)
                return i;
        }
        return -1;
    }

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        if (_first == default)
            return [];
        var center = Arena.Center;
        var from = _start;
        for (var i = NumCasts; i < 4; ++i)
        {
            if (_targets[i] is not Actor t)
                break;
            var to = center + EdgeDistance * (t.Position - center).Normalized();
            var dir = to - from;
            var len = dir.Length();
            if (t != actor && len > 0.5f)
                _aoes.Add(new(new AOEShapeRect(len, HalfWidth, 3.5f), from, Angle.FromDirection(dir), _first.AddSeconds(3f * i), i == NumCasts ? ArenaColor.Danger : default));
            from = to;
        }
        return _aoes;
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        var order = OrderOf(actor);
        if (order >= NumCasts && _first != default)
            hints.Add($"Charge #{order + 1}: go to the edge, away from the raid!", false);
    }

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID is >= (uint)IconID.SwiftLiberation1 and <= (uint)IconID.SwiftLiberation4)
        {
            if (_first == default || NumCasts >= 4)
            {
                Array.Clear(_targets);
                NumCasts = 0;
                _first = WorldState.FutureTime(7.3f);
                _start = Module.PrimaryActor.Position;
            }
            _targets[iconID - (uint)IconID.SwiftLiberation1] = actor;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction && _first != default)
        {
            ++NumCasts;
            _start = spell.TargetXZ;
            if (NumCasts >= 4)
                _first = default;
        }
    }
}

// TODO: FinalLiberationCharges (BMR GenericAOEs) not ported

class PillarsOfHeaven(BossModule module) : Components.ProximityAOEs(module, AID.PillarsOfHeaven, 12f);

// TODO: PillarsOfHeavenKnockback (BMR KnockbackFromCastTarget) not ported

// TODO: LaughingRose (BMR StackWithIcon) not ported

// TODO: TheRoseOfHate (BMR StandardAOEs) not ported

// TODO: Surpanakha (BMR GenericBaitAway) not ported

// TODO: TheRoseOfConquest (BMR BaitAwayTethers) not ported

class TheRoseOfConquestOrbs(BossModule module) : Components.GenericAOEs(module, AID.TheRoseOfConquest)
{
    private static readonly AOEShapeCircle _shape = new(6f);
    private readonly Dictionary<Actor, ulong> _orbs = [];
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        _aoes.Clear();
        foreach (var o in _orbs.Keys)
        {
            if (!o.IsDead)
                _aoes.Add(new(_shape, o.Position));
        }
        return _aoes;
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var (o, targetID) in _orbs)
        {
            if (o.IsDead)
                continue;
            var dir = WorldState.Actors.Find(targetID) is Actor t && t.Position != o.Position ? (t.Position - o.Position).Normalized() : default;
            hints.AddForbiddenZone(ShapeDistance.Capsule(o.Position, dir, 6f, 7f));
        }
    }

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID == (uint)TetherID.RavanasWill)
            _orbs[source] = tether.Target;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
            _orbs.Remove(caster);
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 87, NameID = 3660, Incomplete = true)]
public class Ex2Ravana(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(20f))
{
    private static readonly uint[] _adds = [(uint)OID.MoonGana, (uint)OID.SpiritGana];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(_adds.SelectMany(Enemies), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            var casting = e.Actor.CastInfo != null ? 1 : 0;
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.MoonGana => 3 + casting,
                (uint)OID.SpiritGana => 2 + casting,
                (uint)OID.IronGate => AIHints.Enemy.PriorityForbidden,
                _ => e.Priority
            };
        }
    }
}
