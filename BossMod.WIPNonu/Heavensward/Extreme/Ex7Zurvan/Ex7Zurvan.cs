namespace BossMod.Heavensward.Extreme.Ex7Zurvan;

public enum OID : uint
{
    BossP1 = 0x1930, // R7.440, x1
    BossP2 = 0x1931, // R5.270, x1
    SoarHelper = 0x1932, // R5.270, x3
    Helper = 0x1937, // R0.500, x10
    ExecratedWitHelper = 0x19A, // R0.500, x5
    ExecratedWill = 0x1933, // R3.600, x0 (spawn during fight)
    ExecratedWit = 0x1934, // R3.000, x0 (spawn during fight)
    ExecratedWile = 0x1935, // R3.000, x0 (spawn during fight)
    ExecratedThew = 0x1936, // R2.100, x0 (spawn during fight)
    PlatformE = 0x1EA28A, // R2.000, x1, EventObj type
    PlatformN = 0x1EA28B, // R2.000, x1, EventObj type
    PlatformW = 0x1EA28C, // R2.000, x1, EventObj type
    FlamingHalberdVoidzone = 0x1EA2A4, // R0.500, x0 (spawn during fight), EventObj type
    IcyVoidzone = 0x1EA2A5, // R0.500, x0 (spawn during fight), EventObj type
    SouthernCrossVoidzone = 0x1EA2A6, // R0.500, x0 (spawn during fight), EventObj type
    FireTower = 0x1EA2A7, // R0.500, x0 (spawn during fight), EventObj type
    IceTower = 0x1EA2A8 // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    AutoAttackBossP2 = 872, // BossP2->player, no cast, single-target
    AutoAttackAdds = 6498, // ExecratedThew/ExecratedWill->player, no cast, single-target
    MetalCutterP1 = 7743, // BossP1->self, no cast, range 30+R 90-degree cone
    FlareStar = 7246, // BossP1->self, 3.0s cast, single-target
    FlareStarAOE = 7247, // Helper->location, 3.6s cast, range 6 circle
    Purge = 7248, // BossP1->self, no cast, range 100 circle
    Eidos1 = 7249, // BossP2->self, no cast, single-target
    MetalCutterP2 = 7280, // BossP2->self, no cast, range 30+R 90-degree cone
    Soar = 7689, // BossP2->self, 5.0s cast, single-target
    TwinSpiritFirst = 7250, // SoarHelper->location, 5.0s cast, width 10 rect charge
    TwinSpiritSecond = 7251, // SoarHelper->location, 1.0s cast, width 10 rect charge
    FlamingHalberd = 7252, // Helper->location, no cast, range 12 circle
    DemonicDive = 7253, // BossP2->location, no cast, range 7 circle
    CoolFlame = 7254, // Helper->location, no cast, range 8 circle
    DemonsClaw = 7281, // BossP2->player, 3.0s cast, single-target
    WaveCannonShared = 7282, // BossP2->self, 5.0s cast, range 50+R width 10 rect
    Eidos2 = 7255, // BossP2->self, no cast, single-target
    IceAndFire = 7256, // BossP2->self, no cast, single-target
    BitingHalberd = 7257, // BossP2->self, 5.0s cast, range 50+R 270-degree cone
    TailEnd = 7258, // BossP2->self, 5.0s cast, range 15 circle
    Ciclicle = 7259, // BossP2->self, 5.0s cast, range 10-20 donut
    SouthernCross = 7260, // BossP2->self, 3.0s cast, single-target
    SouthernCrossAOE = 7261, // Helper->location, 3.5s cast, range 6 circle
    AddPhaseStart = 7262, // BossP2->self, no cast, single-target
    HardThrust = 7729, // ExecratedWill->player, no cast, single-target
    Berserk = 7730, // ExecratedWill->self, no cast, single-target
    MeracydianMeteor = 7267, // ExecratedWit->location, 20.0s cast, range 100 circle
    Comet = 7268, // ExecratedWitHelper->location, 2.0s cast, range 4 circle
    MeracydianFire = 7733, // ExecratedWile->player, no cast, single-target
    MeracydianFear = 7734, // ExecratedWile->self, 5.0s cast, range 100 circle
    Eidos3 = 7263, // BossP2->self, no cast, single-target
    AhuraMazda = 7264, // BossP2->self, no cast, range 100 circle
    InfiniteFire = 7271, // Helper->player, no cast, single-target
    InfiniteIce = 7272, // Helper->player, no cast, single-target
    WaveCannonSolo = 7283, // BossP2->self, 5.0s cast, range 50+R width 10 rect
    Tyrfing = 7277, // BossP2->player, 3.0s cast, single-target
    TyrfingAOE = 7278, // BossP2->player, no cast, single-target
    TyrfingFire = 7279, // BossP2->player, no cast, range 5 circle
    BrokenSeal = 7623, // BossP2->self, 3.0s cast, single-target
    SouthStar = 7273, // Helper->self, no cast, range 2 circle
    NorthStar = 7274, // Helper->self, no cast, range 2 circle
    SouthStarUnsoaked = 7275, // Helper->self, no cast, range 100 circle
    NorthStarUnsoaked = 7276, // Helper->self, no cast, range 100 circle
    SouthStarWrong = 7780, // Helper->self, no cast, range 2 circle
    NorthStarWrong = 7781, // Helper->self, no cast, range 2 circle
    Enrage = 7769, // BossP2->self, 10.0s cast, single-target
    EnrageAOE = 7768 // Helper->location, no cast, range 12 circle
}

public enum SID : uint
{
    InfiniteFire = 1143, // none->player, extra=0x0
    InfiniteIce = 1144 // none->player, extra=0x0
}

public enum IconID : uint
{
    FlamingHalberd = 44, // player
    DemonicDive = 62, // player
    CoolFlame = 23, // player
    WaveCannon = 14 // player
}

public enum TetherID : uint
{
    InfiniteAnguish = 1, // player->player
    InfiniteFire = 5, // player->player
    InfiniteIce = 8 // player->player
}

class P1Platforms(BossModule module) : Components.GenericAOEs(module)
{
    public List<AOEInstance> ForbiddenPlatforms = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => ForbiddenPlatforms;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        var dir = actor.OID switch
        {
            (uint)OID.PlatformE => 90f.Degrees(),
            (uint)OID.PlatformN => 180f.Degrees(),
            (uint)OID.PlatformW => -90f.Degrees(),
            _ => default
        };
        if (dir == default)
            return;

        switch (state)
        {
            case 0x00040008u:
                ForbiddenPlatforms.Add(new(new AOEShapeCone(20f, 45f.Degrees()), Arena.Center, dir, WorldState.FutureTime(5f)));
                break;
            case 0x00100020u:
                ++NumCasts;
                break;
        }
    }
}

class P2ExecratedWill(BossModule module) : Components.Adds(module, (uint)OID.ExecratedWill);
class P2ExecratedWit(BossModule module) : Components.Adds(module, (uint)OID.ExecratedWit);
class P2ExecratedWile(BossModule module) : Components.Adds(module, (uint)OID.ExecratedWile);
class P2ExecratedThew(BossModule module) : Components.Adds(module, (uint)OID.ExecratedThew);

class P2Comet(BossModule module) : Components.StandardAOEs(module, AID.Comet, 4f);
class P2MeracydianFear(BossModule module) : Components.CastGaze(module, AID.MeracydianFear);

// TODO: P2BrokenSeal (BMR BossComponent) not ported

// TODO: P2DemonsClawKnockback (BMR GenericKnockback) not ported

// TODO: P2DemonsClawWaveCannon (BMR GenericWildCharge) not ported

class P2Eidos : BossComponent
{
    public int PhaseIndex;

    public P2Eidos(BossModule module) : base(module)
    {
        KeepOnPhaseChange = true;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        var nextPhase = spell.Action.ID switch
        {
            (uint)AID.Eidos1 => 1,
            (uint)AID.Eidos2 => 2,
            (uint)AID.Eidos3 => 3,
            _ => 0
        };
        if (nextPhase > PhaseIndex)
            PhaseIndex = nextPhase;
    }
}

// TODO: P2SoarTwinSpirit (BMR GenericAOEs) not ported

class P2SoarFlamingHalberd(BossModule module) : Components.UniformStackSpread(module, default, 12f)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.FlamingHalberd)
            AddSpread(actor, WorldState.FutureTime(5.1f));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.FlamingHalberd)
            Spreads.Clear();
    }
}

class P2SoarFlamingHalberdVoidzone(BossModule module) : Components.Voidzone(module, 8f, (uint)OID.FlamingHalberdVoidzone, a => a.EventState == 7);

class P2SoarDemonicDiveCoolFlame(BossModule module) : Components.UniformStackSpread(module, 7f, 8f, 7)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        switch (iconID)
        {
            case (uint)IconID.DemonicDive:
                AddStack(actor, WorldState.FutureTime(5.1f));
                break;
            case (uint)IconID.CoolFlame:
                AddSpread(actor, WorldState.FutureTime(5.1f));
                break;
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.DemonicDive:
                Stacks.Clear();
                break;
            case (uint)AID.CoolFlame:
                Spreads.Clear();
                break;
        }
    }
}

class Ex7ZurvanStates : StateMachineBuilder
{
    readonly Ex7Zurvan _module;

    public Ex7ZurvanStates(Ex7Zurvan module) : base(module)
    {
        _module = module;
        SimplePhase(0, Phase1, "P1 + P2 until 89%")
            .ActivateOnEnter<P2Eidos>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<P2Eidos>()?.PhaseIndex ?? 0) >= 1;
        SimplePhase(1, Phase2, "P2 until 74%")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<P2Eidos>()?.PhaseIndex ?? 0) >= 2;
        SimplePhase(2, Phase3, "P2 until adds die")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || (Module.FindComponent<P2Eidos>()?.PhaseIndex ?? 0) >= 3;
        DeathPhase(3, Phase4);
    }

    private void Phase1(uint id)
    {
        Phase1Platforms(id, 9.2f);
        Phase2EarlyWaveCannon(id + 0x10000u, 9f);
    }

    private void Phase2(uint id)
    {
        Phase2EarlySoar(id, 6.2f);
        Phase2EarlySoar(id + 0x100000u, 6.2f);
    }

    private void Phase3(uint id)
    {
        MetalCutter(id, 7.3f);
        MetalCutter(id + 0x10000u, 4.1f);
        MetalCutter(id + 0x20000u, 4.1f);
        Phase2Icy(id + 0x30000u, 3.3f);
        Phase2Adds(id + 0x40000u, 6.8f);
    }

    private void Phase4(uint id)
    {
        ActorTargetable(id, _module.BossP2, true, 27.9f, "Reappear");
        Phase2BrokenSeals(id + 0x100000u, 6.2f, 5);
        Phase2BrokenSeals(id + 0x200000u, 6.2f, 7);
    }

    private void Phase1Platforms(uint id, float delay)
    {
        ComponentCondition<P1Platforms>(id, delay, static comp => comp.ForbiddenPlatforms.Count >= 1)
            .ActivateOnEnter<P1Platforms>();
        ActorCastStart(id + 0x10u, _module.BossP1, AID.FlareStar, 3.2f, true);
        ComponentCondition<P1Platforms>(id + 0x20u, 1.8f, static comp => comp.NumCasts >= 1, "Platform E")
            .ActivateOnEnter<P1FlareStar>();
        ActorCastEnd(id + 0x30u, _module.BossP1, 1.2f, true);
        ComponentCondition<P1FlareStar>(id + 0x40u, 0.6f, static comp => comp.NumCasts > 0, "Puddles")
            .DeactivateOnExit<P1FlareStar>();

        ComponentCondition<P1Platforms>(id + 0x100u, 4.5f, static comp => comp.ForbiddenPlatforms.Count >= 2);
        ComponentCondition<P1Platforms>(id + 0x110u, 5.0f, static comp => comp.NumCasts >= 2, "Platform N");

        ComponentCondition<P1Platforms>(id + 0x200u, 5.2f, static comp => comp.ForbiddenPlatforms.Count >= 3);
        ActorCast(id + 0x210u, _module.BossP1, AID.FlareStar, 0.1f, 3, true)
            .ActivateOnEnter<P1FlareStar>();
        ComponentCondition<P1FlareStar>(id + 0x220u, 0.6f, static comp => comp.NumCasts > 0, "Puddles")
            .DeactivateOnExit<P1FlareStar>();
        ComponentCondition<P1Platforms>(id + 0x230u, 1.3f, static comp => comp.NumCasts >= 3, "Platform W");

        ComponentCondition<P1Purge>(id + 0x300u, 3.6f, static comp => comp.NumCasts > 0, "Raidwide")
            .ActivateOnEnter<P1Purge>()
            .DeactivateOnExit<P1Purge>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ActorTargetable(id + 0x310u, _module.BossP1, false, 9f, "Disappear")
            .DeactivateOnExit<P1Platforms>()
            .SetHint(StateMachine.StateHint.DowntimeStart);
    }

    private void Phase2EarlyWaveCannon(uint id, float delay)
    {
        ActorTargetable(id, _module.BossP2, true, delay, "Reappear")
            .SetHint(StateMachine.StateHint.DowntimeEnd);
        SimpleState(id + 0x100u, 3.2f, "??? (until 89%)");
    }

    private void Phase2EarlySoar(uint id, float delay)
    {
        MetalCutter(id, delay);
        MetalCutter(id + 0x10000u, 5.1f);
        Soar(id + 0x20000u, 5.1f);
        MetalCutter(id + 0x30000u, 3.1f);
        MetalCutter(id + 0x40000u, 5.1f);
        DemonsClaw(id + 0x50000u, 5.2f);
    }

    private void Phase2Icy(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP2, AID.BitingHalberd, delay, true);
        ActorCastEnd(id + 1u, _module.BossP2, 5f, true, "Frontal cone")
            .ActivateOnEnter<P2BitingHalberd>()
            .DeactivateOnExit<P2BitingHalberd>();
        SouthernCross(id + 0x100u, 3.2f);
        ActorCastStartMulti(id + 0x200u, _module.BossP2, [AID.BitingHalberd, AID.TailEnd, AID.Ciclicle], 6.8f, true);
        ActorCastEnd(id + 0x201u, _module.BossP2, 5f, true, "Cone/in/out")
            .ActivateOnEnter<P2BitingHalberd>()
            .ActivateOnEnter<P2TailEnd>()
            .ActivateOnEnter<P2Ciclicle>()
            .DeactivateOnExit<P2BitingHalberd>()
            .DeactivateOnExit<P2TailEnd>()
            .DeactivateOnExit<P2Ciclicle>();
        ActorTargetable(id + 0x300u, _module.BossP2, false, 3.2f, "Disappear");
    }

    private void Phase2Adds(uint id, float delay)
    {
        ComponentCondition<P2ExecratedWill>(id, delay, static comp => comp.ActiveActors.Any(), "Add wave 1")
            .ActivateOnEnter<P2ExecratedWill>();
        SimpleState(id + 0x100, 100u, "Wave 1: tank+aoe N; wave 2: tank W, caster E, gaze S; wave 3: tank S, aoe E, caster E, gaze N")
            .ActivateOnEnter<P2ExecratedWit>()
            .ActivateOnEnter<P2ExecratedWile>()
            .ActivateOnEnter<P2ExecratedThew>()
            .ActivateOnEnter<P2Comet>()
            .ActivateOnEnter<P2MeracydianFear>();
    }

    private void Phase2BrokenSeals(uint id, float delay, int firstTyrfings)
    {
        BrokenSeal(id, delay, firstTyrfings);
        MetalCutter(id + 0x10000u, 6.2f);
        BrokenSeal(id + 0x20000u, 5.1f, firstTyrfings + 1);
        MetalCutter(id + 0x30000u, 6.2f);
        Soar(id + 0x40000u, 5.1f);
        DemonsClaw(id + 0x50000u, 3.1f);
    }

    private State MetalCutter(uint id, float delay)
    {
        return Timeout(id, delay, "Cleave")
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Soar(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP2, AID.Soar, delay, true);
        ActorCastEnd(id + 1u, _module.BossP2, 5, true, "Soar");
        ActorTargetable(id + 0x10u, _module.BossP2, false, 0.2f);
        Timeout(id + 0x20u, 9.0f, "Charges")
            .ActivateOnEnter<P2SoarFlamingHalberd>()
            .ActivateOnEnter<P2SoarDemonicDiveCoolFlame>();
        ComponentCondition<P2SoarFlamingHalberd>(id + 0x21u, 0.1f, static comp => !comp.Active)
            .DeactivateOnExit<P2SoarFlamingHalberd>();
        ComponentCondition<P2SoarDemonicDiveCoolFlame>(id + 0x30u, 5.1f, static comp => comp.Stacks.Count == 0, "Stack")
            .ActivateOnEnter<P2SoarFlamingHalberdVoidzone>();
        ComponentCondition<P2SoarDemonicDiveCoolFlame>(id + 0x31u, 0.9f, static comp => !comp.Active, "Spread")
            .DeactivateOnExit<P2SoarDemonicDiveCoolFlame>();
        ActorTargetable(id + 0x40u, _module.BossP2, true, 2.2f, "Reappear")
            .DeactivateOnExit<P2SoarFlamingHalberdVoidzone>();
    }

    private void DemonsClaw(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP2, AID.DemonsClaw, delay, true);
        ActorCastEnd(id + 1u, _module.BossP2, 3f, true, "Knockback tankbuster");
        Timeout(id + 0x10u, 2.1f, "")
            .SetHint(StateMachine.StateHint.BossCastStart);
        ActorCastEnd(id + 0x11u, _module.BossP2, 5, true, "Shared aoe");
    }

    private void SouthernCross(uint id, float delay)
    {
        ActorCast(id, _module.BossP2, AID.SouthernCross, delay, 3f, true, "Puddles bait");
        ComponentCondition<P2SouthernCross>(id + 0x10u, 3.6f, static comp => comp.NumCasts > 0, "Puddles resolve")
            .ActivateOnEnter<P2SouthernCross>()
            .DeactivateOnExit<P2SouthernCross>();
    }

    private void BrokenSeal(uint id, float delay, int tyrfings)
    {
        ActorCastStart(id + 0x100u, _module.BossP2, AID.WaveCannonSolo, delay + 3f, true)
            .ActivateOnEnter<P2WaveCannon>();
        ActorCastEnd(id + 0x101u, _module.BossP2, 5f, true, "Wave cannon")
            .DeactivateOnExit<P2WaveCannon>();

        ActorCast(id + 0x200u, _module.BossP2, AID.Tyrfing, 4.4f, 3, true, $"Multi tankbuster ({tyrfings})")
            .SetHint(StateMachine.StateHint.Tankbuster);
        Timeout(id + 0x210u, tyrfings * 1.0f + 0.3f, "AOE tankbuster")
            .SetHint(StateMachine.StateHint.Tankbuster);

        SouthernCross(id + 0x300u, 3.2f);
        MetalCutter(id + 0x400u, 1.6f);
        ActorCast(id + 0x500u, _module.BossP2, AID.BrokenSeal, 6.2f, 3u, true);
        ActorCastStartMulti(id + 0x510u, _module.BossP2, [AID.BitingHalberd, AID.TailEnd, AID.Ciclicle], 10.5f, true);
        Timeout(id + 0x520u, 1.2f, "Towers")
            .ActivateOnEnter<P2BitingHalberd>()
            .ActivateOnEnter<P2TailEnd>()
            .ActivateOnEnter<P2Ciclicle>();
        ActorCastEnd(id + 0x530u, _module.BossP2, 3.8f, true, "Cone/in/out")
            .DeactivateOnExit<P2BitingHalberd>()
            .DeactivateOnExit<P2TailEnd>()
            .DeactivateOnExit<P2Ciclicle>();
    }
}

// TODO: MetalCutter (BMR Cleave) not ported
// TODO: P1MetalCutter (BMR MetalCutter) not ported

class P1FlareStar(BossModule module) : Components.StandardAOEs(module, AID.FlareStarAOE, 6f);
class P1Purge(BossModule module) : Components.CastCounter(module, AID.Purge);
// TODO: P2MetalCutter (BMR MetalCutter) not ported
// TODO: P2IcyVoidzone (BMR Voidzone) not ported
class P2BitingHalberd(BossModule module) : Components.StandardAOEs(module, AID.BitingHalberd, new AOEShapeCone(55.27f, 135f.Degrees()));
class P2TailEnd(BossModule module) : Components.StandardAOEs(module, AID.TailEnd, 15f);
class P2Ciclicle(BossModule module) : Components.StandardAOEs(module, AID.Ciclicle, new AOEShapeDonut(10f, 20f));
class P2SouthernCross(BossModule module) : Components.StandardAOEs(module, AID.SouthernCrossAOE, 6f);
// TODO: P2SouthernCrossVoidzone (BMR Voidzone) not ported
class P2WaveCannon(BossModule module) : Components.BaitAwayCast(module, AID.WaveCannonSolo, new AOEShapeRect(55.27f, 5f));
// TODO: P2TyrfingFire (BMR Cleave) not ported

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", PrimaryActorOID = (uint)OID.BossP1, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 224, NameID = 5567, Incomplete = true)]
public class Ex7Zurvan(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(20f))
{
    private Actor? _bossP2;

    public Actor? BossP1() => PrimaryActor.IsDestroyed ? null : PrimaryActor;
    public Actor? BossP2() => _bossP2;

    protected override void UpdateModule()
    {
        _bossP2 ??= Enemies(OID.BossP2).FirstOrDefault();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actor(_bossP2, ArenaColor.Enemy);
    }
}
