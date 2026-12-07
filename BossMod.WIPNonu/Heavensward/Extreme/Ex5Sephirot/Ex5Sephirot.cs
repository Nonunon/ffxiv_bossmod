namespace BossMod.Heavensward.Extreme.Ex5Sephirot;

public enum OID : uint
{
    BossP1 = 0x14E2,
    BossP3 = 0x14E3,
    Helper = 0x14E8,
    Binah = 0x14E5,
    Cochma = 0x14E4,
    StormOfWords = 0x14E6,
    CoronalWind = 0x14E7
}

public enum AID : uint
{
    AutoAttack = 872,
    TripleTrial = 5478,
    Tiferet = 5480,

    EinSof = 5486,
    EinSofAOE = 5487,
    FiendishRage = 5485,
    Chesed = 5479,
    Ein = 5481,
    Ratzon = 5482,
    RatzonAOEGreen = 5483,
    RatzonAOEPurple = 5484,

    EmptyHand = 5512,
    SolidStone = 5513,
    GenesisCochma = 5514,
    GenesisBinah = 5515,

    EinSofOhr = 5488,
    EinSofOhrAOE = 5489,
    Yesod = 5502,
    ForceField = 5511,
    GevurahChesed = 5496,
    ChesedGevurah = 5497,
    LifeForce = 5498,
    Spirit = 5499,
    FiendishWail = 5493,
    FiendishWailAOE = 5494,
    FiendishWailFail = 5495,
    DaatTethers = 5492,
    EarthShaker = 5500,
    EarthShakerAOE = 5501,
    DaatMT = 5490,
    DaatRandom = 5491,
    PillarOfMercy = 5503,
    PillarOfMercyKnockback = 5504,
    PillarOfMercyAOE = 5505,
    PillarOfMercyUnknown = 5579,
    Malkuth = 5506,

    Revelation = 5507,
    PillarOfSeverity = 5509,
    ImpactOfHod = 5932,
    Ascension = 5508,
    PillarOfSeverityAOE = 5510
}

public enum SID : uint
{
    ForceAgainstMight = 1005,
    ForceAgainstMagic = 1006
}

public enum IconID : uint
{
    RatzonGreen = 70,
    RatzonPurple = 71,
    FiendishRage = 72,
    Earthshaker = 40,
    Ascension = 62
}

// TODO: EinSof (BMR GenericAOEs) not ported

// TODO: P1FiendishRage (BMR CastCounter) not ported

// TODO: P1Ratzon (BMR BossComponent) not ported

// TODO: P3Daat (BMR CastCounter) not ported

class P3Earthshaker(BossModule module) : Components.GenericAOEs(module, AID.EarthShakerAOE)
{
    private BitMask _targets;

    public bool Active => _targets.Any() && NumCasts < 2;

    private readonly AOEShape _shape = new AOEShapeCone(60f, 15f.Degrees());

    private readonly List<AOEInstance> _aoesBuffer = [];
    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        var origin = Module.Enemies((uint)OID.BossP3) is [var boss, ..] ? boss : null;
        if (origin == null)
            return [];

        var aoes = _aoesBuffer;
        aoes.Clear();
        foreach (var target in Raid.WithSlot(true, true, true).IncludedInMask(_targets))
            aoes.Add(new(_shape, origin.Position, Angle.FromDirection(target.Item2.Position - origin.Position)));
        return aoes;
    }

    public override PlayerPriority CalcPriority(int pcSlot, Actor pc, int playerSlot, Actor player, ref uint customColor) => _targets[playerSlot] ? PlayerPriority.Interesting : PlayerPriority.Irrelevant;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Earthshaker)
            _targets[Raid.FindSlot(actor.InstanceID)] = true;
    }
}

// TODO: P3FiendishWail (BMR CastCounter) not ported

class P3GevurahChesed(BossModule module) : Components.CastCounter(module, AID.LifeForce)
{
    private BitMask _physResistMask;
    private int _physSide;

    private static readonly AOEShape _shape = new AOEShapeRect(40, 10);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var side = ForbiddenSide(slot);
        if (side != 0 && _shape.Check(actor.Position, Origin(side), 0.Degrees()))
            hints.Add("GTFO from aoe!");
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        var side = ForbiddenSide(pcSlot);
        if (side != 0)
            _shape.Draw(Arena, Origin(side), 0.Degrees());
    }

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if (status.ID == (uint)SID.ForceAgainstMight)
            _physResistMask.Set(Raid.FindSlot(actor.InstanceID));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is var id && id is (uint)AID.GevurahChesed or (uint)AID.ChesedGevurah)
            _physSide = id == (uint)AID.GevurahChesed ? -1 : +1;
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID is (uint)AID.GevurahChesed or (uint)AID.ChesedGevurah)
            _physSide = 0;
    }

    private int ForbiddenSide(int slot)
    {
        if (_physSide == 0 || _physResistMask.None())
            return 0;
        return _physResistMask[slot] ? -_physSide : +_physSide;
    }

    private WPos Origin(int side) => new(side * 10, -20);
}

class Ex5SephirotStates : StateMachineBuilder
{
    private readonly Ex5Sephirot _module;

    public Ex5SephirotStates(Ex5Sephirot module) : base(module)
    {
        _module = module;
        SimplePhase(0u, Phase1, "P1")
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || !Module.PrimaryActor.IsTargetable;
        SimplePhase(1u, Phase2, "P2: adds")
            .ActivateOnEnter<P2GenesisCochma>()
            .ActivateOnEnter<P2GenesisBinah>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.FindComponent<P2GenesisCochma>()!.NumCasts >= 2 && Module.FindComponent<P2GenesisBinah>()!.NumCasts >= 12;
        SimplePhase(2u, Phase3, "P3")
            .ActivateOnEnter<P3Yesod>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed && (_module.BossP3()?.IsDestroyed ?? true);
    }

    private void Phase1(uint id)
    {
        Phase1Start(id, 6.1f);
        Phase1Repeat(id + 0x100000u, 6.1f);
        Phase1Repeat(id + 0x200000u, 6.1f);
        Phase1Repeat(id + 0x300000u, 6.1f);
        SimpleState(id + 0xFF0000u, 10000f, "???");
    }

    private void Phase1Start(uint id, float delay)
    {
        ComponentCondition<P1TripleTrial>(id, delay, static comp => comp.NumCasts >= 1, "Cleave 1")
            .ActivateOnEnter<P1TripleTrial>()
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<P1TripleTrial>(id + 0x10u, 14.3f, static comp => comp.NumCasts >= 2, "Cleave 2")
            .DeactivateOnExit<P1TripleTrial>()
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void Phase1Repeat(uint id, float delay)
    {
        P1FiendishRage(id, delay);
        P1Chesed(id + 0x10000u, 11f);
        P1EinRatzon(id + 0x20000u, 8.1f);
        P1Chesed(id + 0x30000u, 5.8f);
    }

    private void P1FiendishRage(uint id, float delay)
    {
        Timeout(id, delay, "");
        Timeout(id + 2u, 4f, "Orbs");
        Timeout(id + 0x10u, 6.3f, "Hit 1");
        Timeout(id + 0x11u, 3.3f, "Hit 2");
        Timeout(id + 0x20u, 2.4f, "Orbs disappear");
    }

    private void P1Chesed(uint id, float delay)
    {
        ActorCast(id, _module.BossP1, AID.Chesed, delay, 4f, true, "Tankbuster")
            .ActivateOnEnter<P1TripleTrial>()
            .SetHint(StateMachine.StateHint.Tankbuster);
        ComponentCondition<P1TripleTrial>(id + 0x10u, 2.2f, static comp => comp.NumCasts > 0, "Cleave")
            .DeactivateOnExit<P1TripleTrial>()
            .SetHint(StateMachine.StateHint.Tankbuster);
    }

    private void P1EinRatzon(uint id, float delay)
    {
        Timeout(id, delay, "");
        Timeout(id + 2u, 4f, "Orbs");
        ActorCastStart(id + 0x10u, _module.BossP1, AID.Ein, 2.2f, true, "Bait");
        ActorCastEnd(id + 0x11u, _module.BossP1, 4f, true)
            .ActivateOnEnter<P1Ein>()
            .DeactivateOnExit<P1Ein>();
        Timeout(id + 0x20u, 5.7f, "Orbs disappear");
    }

    private void Phase2(uint id)
    {
        Timeout(id, 0f)
            .SetHint(StateMachine.StateHint.DowntimeStart);
        Condition(id + 1u, 2.6f, () => _module.Enemies((uint)OID.Cochma).Any(c => c.IsTargetable), "Initial adds")
            .SetHint(StateMachine.StateHint.DowntimeEnd);
        SimpleState(id + 0xFF0000u, 10000f, "Adds enrage");
    }

    private void Phase3(uint id)
    {
        Phase3Start(id);
        Phase3Repeat(id + 0x100000u, 1.2f);
        Phase3Repeat(id + 0x200000u, 8.1f);
        SimpleState(id + 0x300000u, 16.2f, "Enrage");
    }

    private void Phase3Start(uint id)
    {
        Timeout(id, 0u)
            .SetHint(StateMachine.StateHint.DowntimeStart);
        ComponentCondition<P3EinSofOhr>(id + 0x10u, 29.2f, static comp => comp.NumCasts > 0, "Raidwide")
            .ActivateOnEnter<P3EinSofOhr>()
            .DeactivateOnExit<P3EinSofOhr>()
            .SetHint(StateMachine.StateHint.Raidwide);
        ActorTargetable(id + 0x20u, _module.BossP3, true, 9f, "Reappear")
            .SetHint(StateMachine.StateHint.DowntimeEnd);
    }

    private void Phase3Repeat(uint id, float delay)
    {
        P3Yesod(id, delay);
        P3ForceField(id + 0x10000u, 10.2f);
        P3EarthshakerYesod(id + 0x20000u, 2.5f);
        P3Daat(id + 0x30000u, 1.6f);
        P3FiendishWail(id + 0x40000u, 1.1f);
        P3GevurahChesed(id + 0x50000u, 2.1f);
        P3PillarsOfMercy(id + 0x60000u, 3.6f);
        P3Earthshaker(id + 0x70000u, 4.4f);
        P3DaatYesad(id + 0x80000u, 3.3f);
        P3FiendishWail(id + 0x90000u, 1.1f);
        P3GevurahChesed(id + 0xA0000u, 2.1f);
        P3Malkuth(id + 0xB0000u, 1.6f);
        P3StormOfWords(id + 0xC0000u, 4.2f);
    }

    private void P3Yesod(uint id, float delay)
    {
        ComponentCondition<P3Yesod>(id, delay, static comp => comp.Casters.Count > 0, "Twisters bait");
        ComponentCondition<P3Yesod>(id + 1u, 3f, static comp => comp.Casters.Count == 0, "Twisters resolve");
    }

    private void P3ForceField(uint id, float delay)
    {
        ActorCastMulti(id, _module.BossP3, [AID.GevurahChesed, AID.ChesedGevurah], delay, 5f, true)
            .ActivateOnEnter<P3GevurahChesed>();
        ComponentCondition<P3GevurahChesed>(id + 2u, 0.6f, static comp => comp.NumCasts > 0, "Match color")
            .DeactivateOnExit<P3GevurahChesed>();
        Timeout(id + 0x10u, 1.6f, "");
        Timeout(id + 0x11u, 4f, "Towers 1");

        Timeout(id + 0x40u, 14.6f, "");
        Timeout(id + 0x41u, 4f, "Towers 2");

        ActorCastMulti(id + 0x50u, _module.BossP3, [AID.GevurahChesed, AID.ChesedGevurah], 2.2f, 5f, true)
            .ActivateOnEnter<P3GevurahChesed>();
        ComponentCondition<P3GevurahChesed>(id + 0x52u, 0.6f, static comp => comp.NumCasts > 0, "Match color")
            .DeactivateOnExit<P3GevurahChesed>();
    }

    private void P3EarthshakerYesod(uint id, float delay)
    {
        ComponentCondition<P3Earthshaker>(id, delay, static comp => comp.Active)
            .ActivateOnEnter<P3Earthshaker>();
        ComponentCondition<P3Yesod>(id + 1u, 3.6f, static comp => comp.Casters.Count > 0, "Twisters bait");
        ComponentCondition<P3Earthshaker>(id + 2u, 1.3f, static comp => !comp.Active, "Earthshakers")
            .DeactivateOnExit<P3Earthshaker>();
        ComponentCondition<P3Yesod>(id + 3u, 1.7f, static comp => comp.Casters.Count == 0, "Twisters resolve");
    }

    private void P3Daat(uint id, float delay)
    {
        ActorCast(id, _module.BossP3, AID.DaatMT, delay, 5f, true, "Spread hit 1");
        Timeout(id + 0x10u, 3.2f, "Spread hit 4");
    }

    private void P3FiendishWail(uint id, float delay)
    {
        Timeout(id, delay, "");
        Timeout(id + 1u, 4f, "Towers (tanks)");
    }

    private void P3GevurahChesed(uint id, float delay)
    {
        ActorCastMulti(id, _module.BossP3, [AID.GevurahChesed, AID.ChesedGevurah], delay, 5, true)
            .ActivateOnEnter<P3GevurahChesed>();
        ComponentCondition<P3GevurahChesed>(id + 2u, 0.6f, static comp => comp.NumCasts > 0, "Raidwide")
            .DeactivateOnExit<P3GevurahChesed>()
            .SetHint(StateMachine.StateHint.Raidwide);
    }

    private void P3PillarsOfMercy(uint id, float delay)
    {
        ComponentCondition<P3PillarOfMercyKnockback>(id, delay, static comp => comp.Casters.Count > 0)
            .ActivateOnEnter<P3PillarOfMercyAOE>()
            .ActivateOnEnter<P3PillarOfMercyKnockback>();
        ComponentCondition<P3Yesod>(id + 1u, 1.7f, static comp => comp.Casters.Count > 0, "Twisters bait");
        ComponentCondition<P3PillarOfMercyKnockback>(id + 2u, 2.7f, static comp => comp.NumCasts >= 1, "Knockback 1");
        ComponentCondition<P3Yesod>(id + 3u, 0.3f, static comp => comp.Casters.Count == 0);
        ComponentCondition<P3PillarOfMercyKnockback>(id + 0x10u, 4.8f, static comp => comp.NumCasts >= 2, "Knockback 2");
        ComponentCondition<P3PillarOfMercyKnockback>(id + 0x20u, 4.0f, static comp => comp.NumCasts >= 3, "Knockback 3")
            .DeactivateOnExit<P3PillarOfMercyAOE>()
            .DeactivateOnExit<P3PillarOfMercyKnockback>();
    }

    private void P3Earthshaker(uint id, float delay)
    {
        ComponentCondition<P3Earthshaker>(id, delay, static comp => comp.Active)
            .ActivateOnEnter<P3Earthshaker>();
        ComponentCondition<P3Earthshaker>(id + 1u, 4.9f, static comp => !comp.Active, "Earthshakers")
            .DeactivateOnExit<P3Earthshaker>();
    }

    private void P3DaatYesad(uint id, float delay)
    {
        ActorCastStart(id, _module.BossP3, AID.DaatMT, delay, true);
        ComponentCondition<P3Yesod>(id + 1u, 4.1f, static comp => comp.Casters.Count > 0, "Twisters bait");
        ActorCastEnd(id + 2u, _module.BossP3, 0.9f, true, "Spread hit 1");
        ComponentCondition<P3Yesod>(id + 0x10u, 2.1f, static comp => comp.Casters.Count == 0, "Twisters resolve");
        Timeout(id + 0x20u, 1.1f, "Spread hit 4");
    }

    private void P3Malkuth(uint id, float delay)
    {
        ActorCast(id, _module.BossP3, AID.Malkuth, delay, 4f, true, "Knockback")
            .ActivateOnEnter<P3Malkuth>()
            .DeactivateOnExit<P3Malkuth>();
    }

    private void P3StormOfWords(uint id, float delay)
    {
        P3GevurahChesed(id, delay);

        Timeout(id + 0x1000u, 1.5f, "");
        ComponentCondition<P3Yesod>(id + 0x1001u, 2.7f, static comp => comp.Casters.Count > 0, "Twisters bait");
        Timeout(id + 0x1002u, 1.3f, "Towers (tanks)");
        ComponentCondition<P3Yesod>(id + 0x1003u, 1.7f, static comp => comp.Casters.Count == 0, "Twisters resolve");

        P3GevurahChesed(id + 0x2000u, 0.5f);

        ComponentCondition<P3Yesod>(id + 0x3000u, 9.5f, static comp => comp.Casters.Count > 0, "Twisters bait");
        ActorCastStartMulti(id + 0x3001u, _module.BossP3, [AID.GevurahChesed, AID.ChesedGevurah], 1.1f, true);
        ComponentCondition<P3Yesod>(id + 0x3002u, 1.9f, static comp => comp.Casters.Count == 0, "Twisters resolve")
            .ActivateOnEnter<P3GevurahChesed>();
        ActorCastEnd(id + 0x3003u, _module.BossP3, 3.1f, true);
        ComponentCondition<P3GevurahChesed>(id + 0x3004u, 0.6f, static comp => comp.NumCasts > 0, "Raidwide")
            .DeactivateOnExit<P3GevurahChesed>()
            .SetHint(StateMachine.StateHint.Raidwide);

        ComponentCondition<P3Ascension>(id + 0x4000u, 10.6f, static comp => comp.NumCasts > 0, "Ascension")
            .ActivateOnEnter<P3Ascension>()
            .DeactivateOnExit<P3Ascension>();
    }
}

class P1TripleTrial(BossModule module) : Components.Cleave(module, AID.TripleTrial, new AOEShapeCone(18.5f, 30f.Degrees()));
class P1Ein(BossModule module) : Components.StandardAOEs(module, AID.Ein, new AOEShapeRect(50f, 22.5f));
class P2GenesisCochma(BossModule module) : Components.CastCounter(module, AID.GenesisCochma);
class P2GenesisBinah(BossModule module) : Components.CastCounter(module, AID.GenesisBinah);
class P3EinSofOhr(BossModule module) : Components.CastCounter(module, AID.EinSofOhrAOE);
class P3Yesod(BossModule module) : Components.StandardAOEs(module, AID.Yesod, 4f);
class P3PillarOfMercyAOE(BossModule module) : Components.StandardAOEs(module, AID.PillarOfMercyAOE, 5f);
class P3PillarOfMercyKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.PillarOfMercyAOE, 17f);
class P3Malkuth(BossModule module) : Components.KnockbackFromCastTarget(module, AID.Malkuth, 25f);
class P3Ascension(BossModule module) : Components.CastCounter(module, AID.Ascension);
class P3PillarOfSeverity(BossModule module) : Components.CastCounter(module, AID.PillarOfSeverityAOE);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", PrimaryActorOID = (uint)OID.BossP1, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 135, NameID = 4776, Incomplete = true)]
public class Ex5Sephirot(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(20f))
{
    public Actor? BossP1() => PrimaryActor.IsDestroyed ? null : PrimaryActor;

    private Actor? _bossP3;
    public Actor? BossP3() => _bossP3;

    protected override void UpdateModule()
    {
        _bossP3 ??= Enemies(OID.BossP3).FirstOrDefault();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        if (StateMachine.ActivePhaseIndex <= 0)
            Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        else if (StateMachine.ActivePhaseIndex == 2)
            Arena.Actor(_bossP3, ArenaColor.Enemy);
    }
}
