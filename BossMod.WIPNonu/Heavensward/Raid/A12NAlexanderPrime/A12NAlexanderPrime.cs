namespace BossMod.Heavensward.Raid.A12NAlexanderPrime;

public enum OID : uint
{
    Boss = 0x180E, // R8.000, x1
    Helper = 0x1813, // R0.500, x28, mixed types
    Actor1e8536 = 0x1E8536, // R2.000, x1, EventObj type
    Actor1ea1ac = 0x1EA1AC, // R0.500, x5, EventObj type
    Actor1ea1a1 = 0x1EA1A1, // R2.000, x8, EventObj type
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    ArrhidaeussLanner1 = 0x180F, // R1.275, x0 (spawn during fight)
    TheGeneralsMight = 0x1810, // R2.040, x0 (spawn during fight)
    TheGeneralsWing = 0x1811, // R1.700, x0 (spawn during fight)
    ArrhidaeussLanner2 = 0x1812, // R1.275, x0 (spawn during fight)
    Actor1ea1ee = 0x1EA1EE, // R0.500, x0 (spawn during fight), EventObj type
    Actor17c2 = 0x17C2, // R0.750, x0 (spawn during fight)
    Alexander = 0x17C1, // R8.000, x0 (spawn during fight)
    Actor17f6 = 0x17F6, // R0.750, x0 (spawn during fight)
    Actor17f8 = 0x17F8, // R1.000, x0 (spawn during fight)
    Actor17f7 = 0x17F7, // R0.750, x0 (spawn during fight)
    CommunionVoidzone = 0x1EA1CB, // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    AutoAttack = 6882, // Boss->player, no cast, single-target
    DivineSpear = 6883, // Boss->self, no cast, range 17+R ?-degree cone
    MegaHoly = 6887, // Boss->self, 4.0s cast, range 80+R circle
    PunishingHeat = 6884, // Boss->player, 4.0s cast, range 5 circle
    SacramentVisual = 6885, // Boss->self, 5.0s cast, single-target
    Sacrament = 6886, // Helper->self, no cast, range 60+R width 16 rect
    BlazingScourgeVisual = 6888, // Boss->self, 3.0s cast, single-target
    BlazingScourge = 6889, // Helper->player, no cast, range 4 circle
    AutoAttackAdd = 872, // ArrhidaeussLanner1/TheGeneralsMight->player, no cast, single-target
    Smash = 6892, // TheGeneralsMight->player, no cast, single-target
    AlmostHoly = 6893, // TheGeneralsWing->self, 3.0s cast, range 80+R circle
    DivineJudgmentVisual = 6680, // Helper->location, no cast, range 80 circle
    DivineJudgment = 6895, // Helper->self, no cast, range 80+R circle
    Chronofoil = 6650, // Boss->self, 3.0s cast, single-target
    TemporalStasis = 6896, // Boss->self, 5.0s cast, single-target
    PlaintOfSolidarity = 6898, // Helper->players, no cast, range 4 circle
    PlaintOfSeverity = 6897, // Helper->player, no cast, single-target, deadly with the vulnerability from the stack
    Timegate = 6659, // Boss->self, 4.0s cast, single-target
    AutoAttackLanner = 6499, // ArrhidaeussLanner2->player, no cast, single-target
    GravitationalAnomalyVisual = 6890, // Boss->self, 3.0s cast, single-target
    GravitationalAnomaly = 6891, // Helper->location, 5.0s cast, range 8 circle
    SummonAlexander = 6666, // Boss->self, 3.0s cast, single-target
    Communion = 6908, // Helper->player, no cast, range 4 circle
}
public enum SID : uint
{
    Prey = 562, // none->player, extra=0x0
    AggravatedAssault = 1121, // none->player, extra=0x0
    SharedSentence = 1122, // none->player, extra=0x0
    TemporalDisplacement = 1119, // none->player/17C2, extra=0x0
    MagicVulnerabilityUp = 1138, // Helper->player, extra=0x0
    DamageDown = 1016, // Helper->player, extra=0x1
    VulnerabilityUp = 202, // Helper->player, extra=0x1
    Invincibility = 776, // none->player, extra=0x0
    Bleeding = 1074, // none->player, extra=0x1
}

public enum IconID : uint
{
    BlazingScourge = 30, // player->self
    AggravatedAssault = 16, // player->self
    SharedSentence = 62, // player->self
}

public enum TetherID : uint
{
    Communion = 54, // Helper->player
}

class DivineSpear(BossModule module) : Components.Cleave(module, AID.DivineSpear, new AOEShapeCone(25f, 45f.Degrees()));
class PunishingHeat(BossModule module) : Components.BaitAwayCast(module, AID.PunishingHeat, new AOEShapeCircle(5f), true);
class Sacrament(BossModule module) : Components.GenericAOEs(module, AID.Sacrament)
{
    private static readonly AOEShapeCross _shape = new(60.5f, 8f);
    private AOEInstance[] _aoe = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.SacramentVisual)
            _aoe = [new(_shape, spell.LocXZ, spell.Rotation, Module.CastFinishAt(spell, 0.6f))];
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Sacrament)
        {
            ++NumCasts;
            _aoe = [];
        }
    }
}

class MegaHoly(BossModule module) : Components.RaidwideCast(module, AID.MegaHoly);
class BlazingScourge(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.BlazingScourge, AID.BlazingScourge, 4f, 5.1f);
class GravitationalAnomaly(BossModule module) : Components.StandardAOEs(module, AID.GravitationalAnomaly, 8f);
class AlmostHoly(BossModule module) : Components.CastHint(module, AID.AlmostHoly, "Raidwide unless the wings are killed");
class Communion(BossModule module) : Components.BaitAwayTethers(module, new AOEShapeCircle(4f), (uint)TetherID.Communion, centerAtTarget: true);

// One player gets the stack marker, four get the green one, and 6.1s later everyone freezes where they stand. The stack hits 3s into the
// freeze and leaves magic vulnerability, then each green marker hits its own player, so a marked player caught in the stack dies.
class TemporalStasis(BossModule module) : Components.UniformStackSpread(module, 4f, 4f, 3)
{
    private const float Freeze = 6.1f;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        switch ((IconID)iconID)
        {
            case IconID.SharedSentence:
                AddStack(actor, WorldState.FutureTime(Freeze));
                break;
            case IconID.AggravatedAssault:
                AddSpread(actor, WorldState.FutureTime(Freeze));
                break;
            default:
                return;
        }

        // markers come in any order
        var marked = Raid.WithSlot().WhereActor(IsSpreadTarget).Mask();
        foreach (ref var s in Stacks.AsSpan())
            s.ForbiddenPlayers = marked;
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.PlaintOfSolidarity:
                Stacks.Clear();
                break;
            case AID.PlaintOfSeverity:
                Spreads.RemoveAll(s => s.Target.InstanceID == spell.MainTargetID);
                break;
        }
    }
}

// TODO: CommunionVoidzone (BMR Voidzone) not ported

class A12NAlexanderPrimeStates : StateMachineBuilder
{
    public A12NAlexanderPrimeStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DivineSpear>()
            .ActivateOnEnter<PunishingHeat>()
            .ActivateOnEnter<Sacrament>()
            .ActivateOnEnter<MegaHoly>()
            .ActivateOnEnter<BlazingScourge>()
            .ActivateOnEnter<GravitationalAnomaly>()
            .ActivateOnEnter<AlmostHoly>()
            .ActivateOnEnter<TemporalStasis>()
            .ActivateOnEnter<Communion>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 189, NameID = 5193, Incomplete = true)]
public class A12NAlexanderPrime(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(26f))
{
    private static readonly uint[] _adds = [(uint)OID.ArrhidaeussLanner1, (uint)OID.ArrhidaeussLanner2, (uint)OID.TheGeneralsMight, (uint)OID.TheGeneralsWing];

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.TheGeneralsWing => 3,
                (uint)OID.ArrhidaeussLanner1 or (uint)OID.ArrhidaeussLanner2 => 2,
                (uint)OID.TheGeneralsMight => 1,
                _ => e.Priority
            };
        }
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(_adds.SelectMany(Enemies), ArenaColor.Enemy);
    }
}
