namespace BossMod.Heavensward.Extreme.Ex6Sophia;

public enum OID : uint
{
    Boss = 0x1791, // R5.000, x1
    AionTeleos = 0x178C, // R5.000, x0 (spawn during fight)
    Barbelo = 0x1792, // R5.000, x1
    Demiurge2 = 0x1793, // R0.750, x0 (spawn during fight)
    Demiurge3 = 0x1794, // R0.750, x0 (spawn during fight)
    Demiurge1 = 0x1795, // R0.750, x0 (spawn during fight)
    Helper1 = 0x19A, // R0.500, x8
    Helper2 = 0x1B2, // R0.500, x21
    ArenaTilt = 0x1EA12C, // R2.000, x1, EventObj type
    RingOfPain = 0x1EA199 // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    AutoAttackDemi1 = 870, // Demiurge1->player, no cast, single-target
    AutoAttackDemi3 = 871, // Demiurge3->player, no cast, single-target
    AutoAttackDemi2 = 872, // Demiurge2->player, no cast, single-target
    AutoAttackBoss = 6595, // Boss->player, no cast, single-target
    RemoveLowerHead = 6531, // Boss->self, no cast, single-target
    RestoreLowerHead = 6532, // Boss->self, no cast, single-target

    Execute = 6570, // Boss->self, 5.0s cast, single-target
    Duplicate = 6571, // AionTeleos->Boss, 3.0s cast, single-target
    ThunderDonut = 6572, // Boss->self, 3.0s cast, range 5-15+R donut
    ExecuteDonut = 6573, // AionTeleos->self, 5.0s cast, range 5-15+R donut
    Aero = 6574, // Boss->self, 3.0s cast, range 5+R circle
    ExecuteAero = 6575, // AionTeleos->self, 5.0s cast, range 5+R circle
    ThunderCone = 6576, // Boss->self, 3.0s cast, range 15+R 90-degree cone
    ExecuteCone = 6577, // AionTeleos->self, 5.0s cast, range 15+R 90-degree cone
    DischordantDamnation1 = 6578, // Helper2->self, no cast, range 40 circle
    DischordantCleansing1 = 6579, // Helper2->player, no cast, single-target
    DischordantDamnation2 = 6580, // Helper2->self, no cast, range 40 circle
    DischordantCleansing2 = 6581, // Helper2->player, no cast, single-target
    DivineSpark = 6582, // Demiurge2->self, 4.0s cast, range 50 circle
    CureII = 6583, // Demiurge2->Boss, 2.0s cast, single-target
    GnosticRant = 6584, // Demiurge3->self, 4.0s cast, range 40+R 270-degree cone
    GnosticSpear = 6585, // Demiurge3->self, 3.0s cast, range 20+R width 4 rect
    RingOfPain = 6586, // Demiurge3->self, 3.0s cast, range 5 circle
    VerticalKenoma = 6587, // Demiurge1->self, 2.0s cast, single-target
    HorizontalKenoma = 6588, // Demiurge1->self, 2.0s cast, single-target
    Revengeance = 6589, // Helper2->player, no cast, single-target
    Infusion = 6536, // Demiurge1->player, 6.0s cast, width 10 rect charge
    CloudyHeavens = 6590, // Boss->self, 3.0s cast, range 50+R circle
    LightDewShort = 6591, // Barbelo->self, 2.0s cast, range 50+R width 18 rect
    LightDewLong = 6592, // Barbelo->self, 7.0s cast, range 50+R width 18 rect
    Onrush = 6593, // Boss->self, 3.0s cast, range 50+R width 16 rect
    Gnosis = 6594, // Barbelo->self, 3.0s cast, range 50+R circle
    ArmsOfWisdom = 6596, // Boss->player, 4.0s cast, single-target
    Cintamani = 6597, // Boss->self, no cast, range 45+R circle

    Quasar1 = 6510, // Boss->self, 2.7s cast, single-target
    ScalesOfWisdomStart = 6529, // Boss->self, no cast, range 60 circle
    QuasarKnockbackMicro = 6537, // Helper1->player, no cast, single-target
    Quasar2 = 6567, // Boss->self, 3.0s cast, single-target
    QuasarLight = 6568, // Helper2->location, 7.2s cast, range 1 circle
    QuasarHeavy = 6569, // Helper2->location, 7.2s cast, range 1 circle
    QuasarTilt = 6732, // Helper2->self, no cast, range 80 circle
    QuasarProximity1 = 6790, // Helper2->location, 5.0s cast, range 15 circle
    QuasarProximity2 = 6791, // Helper2->location, 5.0s cast, range 30 circle
    QuasarKnockbackShort = 6846, // Helper1->player, no cast, single-target
    QuasarKnockbackLong = 6847, // Helper1->player, no cast, single-target
    ScalesOfWisdomRaidwide = 6881, // Helper2->self, no cast, range 80+R circle

    Enrage = 6880 // Boss->self, no cast, range 45+R circle
}

public enum IconID : uint
{
    Pairs1 = 77, // player
    Pairs2 = 78 // player
}

// TODO: ArmsOfWisdom (BMR GenericKnockback) not ported

// TODO: Demiurges (BMR DirectionalParry) not ported

class DivineSpark(BossModule module) : Components.CastGaze(module, AID.DivineSpark);
class GnosticRant(BossModule module) : Components.StandardAOEs(module, AID.GnosticRant, new AOEShapeCone(40f, 135f.Degrees()));
class GnosticSpear(BossModule module) : Components.StandardAOEs(module, AID.GnosticSpear, new AOEShapeRect(20.75f, 2f));
// TODO: RingOfPain (BMR VoidzoneAtCastTarget) not ported

class Infusion(BossModule module) : Components.GenericWildCharge(module, 5f, AID.Infusion)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            Source = caster;
            foreach (var (slot, player) in Raid.WithSlot(false, true, true))
            {
                PlayerRoles[slot] = player.InstanceID == spell.TargetID ? PlayerRole.Target : PlayerRole.Share;
            }
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            Source = null;
    }
}

// TODO: Pairs (BMR BossComponent) not ported

// TODO: Tilt (BMR GenericKnockback) not ported

// TODO: ScalesOfWisdom (BMR Tilt) not ported

// TODO: Quasar (BMR Tilt) not ported

class Ex6SophiaStates : StateMachineBuilder
{
    public Ex6SophiaStates(BossModule module) : base(module)
    {
        SimplePhase(0u, Phase1, "Before adds (until 83%)")
            .ActivateOnEnter<OnrushPrediction>()
            .ActivateOnEnter<LightDewPrediction>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || !Module.PrimaryActor.IsTargetable;
        SimplePhase(1u, Phase2, "Adds + next few mechanics (until 75%)")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.PrimaryActor.CastInfo?.Action.ID ?? 0u) == (uint)AID.ThunderCone;
        SimplePhase(2u, Phase3, "Skippable mechanics (until 68%)")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.Enemies((uint)OID.AionTeleos).Count != 0;
        DeathPhase(3u, Phase4);
    }

    private void Phase1(uint id)
    {
        ThunderCone(id, 8.2f);
        Gnosis(id + 0x10000u, 7.4f);
        ArmsOfWisdom(id + 0x18000u, 14.3f);
        Execute(id + 0x20000u, 19.3f);
        ArmsOfWisdom(id + 0x30000u, 6.2f);
        SimpleState(id + 0x40000u, 15.4f, "Add phase (83% short circuit)");
    }

    private void Phase2(uint id)
    {
        CloudyHeavensScalesOfWisdom(id, 0.1f);
        Proximity(id + 0x10000u, 5.2f);
        ThunderDonutAero(id + 0x20000u, 1.5f);
        Quasar(id + 0x30000u, 3.2f);
        Cintamani(id + 0x40000u, 4.7f, false);
        ArmsOfWisdom(id + 0x50000u, 2.2f);
        SimpleState(id + 0x60000u, 4.5f, "Frontal cone (75% short circuit)");
    }

    private void Phase3(uint id)
    {
        ThunderCone(id, 0f);
        QuasarOnrush(id + 0x10000u, 3.2f);
        PairsCintamani(id + 0x20000u, 10.1f);
        ArmsOfWisdom(id + 0x30000u, 3.1f);
        SimpleState(id + 0x40000u, 8.6f, "Raidwide x3 (68% short circuit)");
    }

    private void Phase4(uint id)
    {
        Cintamani(id, 3.9f, true);
        ExecuteArmsOfWisdomLightDew(id + 0x10000u, 3.1f);
        Cintamani(id + 0x20000u, 10.5f, true);
        ArmsOfWisdom(id + 0x30000u, 3.1f);
        QuasarLightDew(id + 0x40000u, 3.2f);

        ThunderDonut(id + 0x100000u, 9.3f);
        ArmsOfWisdom(id + 0x110000u, 4.2f);
        QuasarOnrushLightDew(id + 0x120000u, 3.3f);
        Cintamani(id + 0x130000u, 7.2f, true);
        ArmsOfWisdom(id + 0x140000u, 3.1f);
        ThunderCone(id + 0x150000u, 4.2f);
        PairsGnosis(id + 0x160000u, 5.1f);
        ArmsOfWisdom(id + 0x170000u, 8.3f);
        PairsQuasar(id + 0x180000u, 11.2f);
        Cintamani(id + 0x190000u, 5.7f, true);
        ArmsOfWisdom(id + 0x1A0000u, 3.1f);
        ExecuteProximityArmsOfWisdomPairs(id + 0x1B0000u, 4.2f);
        Cintamani(id + 0x1C0000u, 12.2f, true);
        ArmsOfWisdom(id + 0x1D0000u, 3.1f);
        QuasarLightDew(id + 0x1E0000u, 3.2f);

        ThunderDonut(id + 0x200000u, 9.3f);
        ArmsOfWisdom(id + 0x210000u, 4.2f);
        QuasarOnrushLightDew(id + 0x220000u, 3.3f);
        Cintamani(id + 0x230000u, 7.2f, true);
        ArmsOfWisdom(id + 0x240000u, 3.1f);
        ThunderCone(id + 0x250000u, 4.2f);
        PairsEnrage(id + 0x260000u, 8.1f);
    }

    private void PairsEnrage(uint id, float delay)
    {
        Timeout(id, delay, "");
        Timeout(id + 1u, 5f, "Color pairs");
        SimpleState(id + 0x100u, 0.3f, "Enrage");
    }

    private void ArmsOfWisdom(uint id, float delay)
    {
        Cast(id, AID.ArmsOfWisdom, delay, 4f, "Tankbuster")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Gnosis(uint id, float delay)
    {
        ActorCast(id, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.Gnosis, delay, 3f, false, "Knockback");
    }

    private void Cintamani(uint id, float delay, bool triple)
    {
        ComponentCondition<Cintamani>(id, delay, static comp => comp.NumCasts > 0, "Raidwide (1)")
            .ActivateOnEnter<Cintamani>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ComponentCondition<Cintamani>(id + 0x10u, triple ? 4.1f : 2.1f, comp => comp.NumCasts >= (triple ? 3 : 2), triple ? "Raidwide (3)" : "Raidwide (2)")
            .DeactivateOnExit<Cintamani>()
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void ThunderCone(uint id, float delay)
    {
        Cast(id, AID.ThunderCone, delay, 3f, "Frontal cone")
            .ActivateOnEnter<ThunderCone>()
            .DeactivateOnExit<ThunderCone>();
    }

    private void ThunderDonut(uint id, float delay)
    {
        Cast(id, AID.ThunderDonut, delay, 3f, "Donut")
            .ActivateOnEnter<ThunderDonut>()
            .DeactivateOnExit<ThunderDonut>();
    }

    private void Aero(uint id, float delay)
    {
        Cast(id, AID.Aero, delay, 3f, "Circle")
            .ActivateOnEnter<Aero>()
            .DeactivateOnExit<Aero>();
    }

    private void RandomThunder(uint id, float delay)
    {
        CastMulti(id, [AID.ThunderDonut, AID.ThunderCone], delay, 3f, "Donut/cone")
            .ActivateOnEnter<ThunderDonut>()
            .ActivateOnEnter<ThunderCone>()
            .DeactivateOnExit<ThunderDonut>()
            .DeactivateOnExit<ThunderCone>();
    }

    private void ThunderDonutAero(uint id, float delay)
    {
        CastMulti(id, [AID.ThunderDonut, AID.Aero], delay, 3f, "Donut/circle")
            .ActivateOnEnter<ThunderDonut>()
            .ActivateOnEnter<Aero>()
            .DeactivateOnExit<ThunderDonut>()
            .DeactivateOnExit<Aero>();
    }

    private void Execute(uint id, float delay)
    {
        RandomThunder(id, delay);
        Aero(id + 0x100u, 3.2f);
        Cast(id + 0x200u, AID.Execute, 5.2f, 5f, "Repeat by copies")
            .ActivateOnEnter<ExecuteDonut>()
            .ActivateOnEnter<ExecuteAero>()
            .ActivateOnEnter<ExecuteCone>()
            .DeactivateOnExit<ExecuteDonut>()
            .DeactivateOnExit<ExecuteAero>()
            .DeactivateOnExit<ExecuteCone>();
    }

    private void ExecuteArmsOfWisdomLightDew(uint id, float delay)
    {
        ThunderDonut(id, delay);
        Aero(id + 0x100u, 3.1f);
        ArmsOfWisdom(id + 0x200u, 5.2f);

        CastStart(id + 0x300u, AID.Execute, 7.3f);
        ActorCastStart(id + 0x301u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.LightDewShort, 2.1f)
            .ActivateOnEnter<ExecuteDonut>()
            .ActivateOnEnter<ExecuteAero>()
            .ActivateOnEnter<ExecuteCone>();
        ActorCastEnd(id + 0x302u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, 2f, false, "Line")
            .ActivateOnEnter<LightDewShort>()
            .DeactivateOnExit<LightDewShort>();
        CastEnd(id + 0x303u, 0.9f, "Repeat by copies")
            .DeactivateOnExit<ExecuteDonut>()
            .DeactivateOnExit<ExecuteAero>()
            .DeactivateOnExit<ExecuteCone>();
    }

    private void CloudyHeavensScalesOfWisdom(uint id, float delay)
    {
        Targetable(id, true, delay);
        Cast(id + 0x10u, AID.CloudyHeavens, 2.1f, 3f, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);
        Timeout(id + 0x1000u, 1.5f, "Adds appear");
        Timeout(id + 0x2000u, 80f, "Adds enrage")
            .ActivateOnEnter<DivineSpark>()
            .ActivateOnEnter<GnosticRant>()
            .ActivateOnEnter<GnosticSpear>()
            .DeactivateOnExit<DivineSpark>()
            .DeactivateOnExit<GnosticRant>()
            .DeactivateOnExit<GnosticSpear>()
            .SetHint(StateMachine.StateHint.DowntimeStart);

        Timeout(id + 0x3000u, 2.4f, "");
        Timeout(id + 0x3001u, 8.0f, "Tilt 1");
        Timeout(id + 0x3002u, 5.0f, "Tilt 2");
        Timeout(id + 0x3003u, 4.5f, "Raidwide")
            .SetHint(StateMachine.StateHint.Raidwide);

        Targetable(id + 0x4000u, true, 5.5f, "Boss reappears");
    }

    private void Proximity(uint id, float delay)
    {
        Cast(id, AID.Quasar1, delay, 2.7f);
        ComponentCondition<QuasarProximity>(id + 0x10u, 1f, static comp => comp.Casters.Count > 0, "Proximity baits")
            .ActivateOnEnter<QuasarProximity>();
        ComponentCondition<QuasarProximity>(id + 0x11u, 5f, static comp => comp.Casters.Count == 0, "Proximity resolve")
            .DeactivateOnExit<QuasarProximity>();
    }

    private void Quasar(uint id, float delay)
    {
        Cast(id, AID.Quasar1, delay, 2.7f);
        Timeout(id + 0x10u, 1f, "");
        Timeout(id + 0x20u, 7.8f, "Tilt");
    }

    private void QuasarOnrush(uint id, float delay)
    {
        Cast(id, AID.Quasar2, delay, 3f);
        Targetable(id + 0x10u, false, 0.9f, "Boss disappear");
        Timeout(id + 0x20u, 0.1f, "");
        Cast(id + 0x30u, AID.Onrush, 3.2f, 3, "Half room aoe")
            .ActivateOnEnter<Onrush>()
            .DeactivateOnExit<Onrush>();
        Timeout(id + 0x40u, 1.6f, "Tilt");
        Targetable(id + 0x50u, true, 3.6f, "Boss reappear");
    }

    private void QuasarLightDew(uint id, float delay)
    {
        Cast(id, AID.Quasar1, delay, 2.7f);
        Timeout(id + 0x10u, 1f, "");
        Timeout(id + 0x20u, 7.8f, "Tilt");
        ActorCast(id + 0x30u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.LightDewShort, 0.5f, 2f, false, "Line")
            .ActivateOnEnter<LightDewShort>()
            .DeactivateOnExit<LightDewShort>();
    }

    private void QuasarOnrushLightDew(uint id, float delay)
    {
        Cast(id, AID.Quasar2, delay, 3f);
        Targetable(id + 0x10u, false, 0.9f, "Boss disappear");
        Timeout(id + 0x20u, 0f, "");
        ActorCastStart(id + 0x30u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, AID.LightDewLong, 3.3f);
        CastStart(id + 0x31u, AID.Onrush, 3.0f)
            .ActivateOnEnter<LightDewLong>();
        Timeout(id + 0x40u, 1.5f, "Tilt")
            .ActivateOnEnter<Onrush>();
        CastEnd(id + 0x42u, 1.5f, "Half room aoe")
            .DeactivateOnExit<Onrush>();
        ActorCastEnd(id + 0x43u, () => Module.Enemies((uint)OID.Barbelo) is [var barbelo, ..] ? barbelo : null, 1f, false, "Line")
            .DeactivateOnExit<LightDewLong>();
        Targetable(id + 0x50u, true, 4.2f, "Boss reappear");
    }

    private void PairsCintamani(uint id, float delay)
    {
        Timeout(id, delay, "");
        Timeout(id + 1u, 5f, "Color pairs");
        Cintamani(id + 0x100u, 0.2f, false);
    }

    private void PairsGnosis(uint id, float delay)
    {
        Timeout(id, delay, "");
        Timeout(id + 1u, 5f, "Color pairs");
        Gnosis(id + 0x100u, 1.3f);
    }

    private void PairsQuasar(uint id, float delay)
    {
        Timeout(id, delay, "");
        Cast(id + 0x10u, AID.Quasar1, 1.1f, 2.7f);
        Timeout(id + 0x20u, 1f, "");
        Timeout(id + 0x21u, 0.2f, "Color pairs");
        Timeout(id + 0x30u, 7.6f, "Tilt");
    }

    private void ExecuteProximityArmsOfWisdomPairs(uint id, float delay)
    {
        ThunderCone(id, delay);
        Aero(id + 0x1000u, 3.1f);
        Proximity(id + 0x2000u, 3.2f);
        ArmsOfWisdom(id + 0x3000u, 2.5f);

        Timeout(id + 0x4000u, 7.1f, "");
        CastStart(id + 0x4001u, AID.Execute, 2.1f);
        Timeout(id + 0x4002u, 2.9f, "Color pairs")
            .ActivateOnEnter<ExecuteDonut>()
            .ActivateOnEnter<ExecuteAero>()
            .ActivateOnEnter<ExecuteCone>();
        CastEnd(id + 0x4003u, 2.1f, "Repeat by copies")
            .DeactivateOnExit<ExecuteDonut>()
            .DeactivateOnExit<ExecuteAero>()
            .DeactivateOnExit<ExecuteCone>();
    }
}

class ThunderDonut(BossModule module) : Components.StandardAOEs(module, AID.ThunderDonut, new AOEShapeDonut(5f, 20f));
class ExecuteDonut(BossModule module) : Components.StandardAOEs(module, AID.ExecuteDonut, new AOEShapeDonut(5f, 20f));
class Aero(BossModule module) : Components.StandardAOEs(module, AID.Aero, 10f);
class ExecuteAero(BossModule module) : Components.StandardAOEs(module, AID.ExecuteAero, 10f);
class ThunderCone(BossModule module) : Components.StandardAOEs(module, AID.ThunderCone, new AOEShapeCone(20f, 45f.Degrees()));
class ExecuteCone(BossModule module) : Components.StandardAOEs(module, AID.ExecuteCone, new AOEShapeCone(20f, 45f.Degrees()));
class LightDewShort(BossModule module) : Components.StandardAOEs(module, AID.LightDewShort, new AOEShapeRect(55f, 9f));
class LightDewLong(BossModule module) : Components.StandardAOEs(module, AID.LightDewLong, new AOEShapeRect(55f, 9f));
class Onrush(BossModule module) : Components.StandardAOEs(module, AID.Onrush, new AOEShapeRect(55f, 8f));
class Cintamani(BossModule module) : Components.CastCounter(module, AID.Cintamani);
class QuasarProximity(BossModule module) : Components.GroupedAOEs(module, [AID.QuasarProximity1, AID.QuasarProximity2], new AOEShapeCircle(15f));

// TODO: Gnosis (BMR KnockbackFromCastTarget) not ported

class OnrushPrediction : Components.GenericAOEs
{
    public OnrushPrediction(BossModule module) : base(module, AID.Onrush)
    {
        KeepOnPhaseChange = true;
    }

    private static readonly AOEShapeRect _shape = new(55f, 8f);
    private AOEInstance[] _aoe = [];
    private bool _armed = true;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void Update()
    {
        var boss = Module.PrimaryActor;
        if (boss.IsTargetable)
        {
            _armed = true;
            _aoe = [];
            return;
        }
        if (_armed && _aoe.Length == 0 && Math.Abs(boss.Position.X - Arena.Center.X) > 18f)
        {
            _aoe = [new(_shape, (boss.Position - 3f * boss.Rotation.ToDirection()), boss.Rotation, WorldState.FutureTime(5.1f))];
            _armed = false;
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoe = [];
    }
}

class LightDewPrediction : Components.GenericAOEs
{
    public LightDewPrediction(BossModule module) : base(module)
    {
        KeepOnPhaseChange = true;
    }

    private static readonly AOEShapeRect _shape = new(55f, 9f);
    private AOEInstance[] _aoe = [];
    private DateTime _pending;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void Update()
    {
        if (_pending == default)
            return;
        if (WorldState.CurrentTime > _pending.AddSeconds(1f))
        {
            _pending = default;
            _aoe = [];
            return;
        }
        if (_aoe.Length == 0 && Module.Enemies((uint)OID.Barbelo) is var barbelo && barbelo.Count != 0)
        {
            var b = barbelo[0];
            if (Math.Abs(b.Position.Z - Arena.Center.Z) > 13f)
                _aoe = [new(_shape, (b.Position - 3.1f * b.Rotation.ToDirection()), b.Rotation, _pending)];
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.RemoveLowerHead:
                _pending = WorldState.FutureTime(6.2f);
                break;
            case (uint)AID.Quasar2:
                _pending = WorldState.FutureTime(11.3f);
                break;
            case (uint)AID.RestoreLowerHead:
                _pending = default;
                _aoe = [];
                break;
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.LightDewShort or (uint)AID.LightDewLong or (uint)AID.Gnosis)
        {
            _pending = default;
            _aoe = [];
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 184, NameID = 5199, Incomplete = true)]
public class Ex6Sophia(ModuleInit init) : BossModule(init, default, new ArenaBoundsRect(20f, 15f))
{
    public const float SafeHalfWidth = 19.5f;
    public const float SafeHalfHeight = 14.5f;
}
