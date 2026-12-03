namespace BossMod.Heavensward.Alliance.A14Echidna;

public enum OID : uint
{
    Boss = 0x13F3,
    EchidnaHelper = 0x1B2,
    Dexter = 0x1464,
    Sinister = 0x13F5,
    Echidna = 0x13F4,
    Bloodguard = 0x13F6,
}

public enum AID : uint
{
    AutoAttack1 = 870,
    AutoAttack2 = 1207,
    AutoAttack3 = 5148,

    AbyssalReaper = 5144,
    BloodyHarvest = 5147,
    Deathstrike = 5195,
    DemonicDescent = 5146,
    FlameWreath = 5149,
    Gehenna = 5152,
    NemesisBurst = 5145,
    Petrifaction1 = 5154,
    Petrifaction2 = 5374,
    SerpentineStrike = 5150,
    SickleSlashVisual = 5142,
    SickleSlash1 = 5143,
    SickleSlash2 = 5341,
    SickleStrike = 5153,
    Unknown = 5151,
}

public enum SID : uint
{
    TheRoadTo80 = 1411,
    ReducedRates = 364,
    TheHeatOfBattle = 365,
    Invincibility = 1570,
    VulnerabilityUp = 202,
    VulnerabilityDown = 406,
    MagicVulnerabilityUp = 60,
    Petrification = 610,
}

public enum IconID : uint
{
    Icon63 = 63,
}

public enum TetherID : uint
{
    Tether2 = 2,
}

class A14EchidnaStates : StateMachineBuilder
{
    public A14EchidnaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SickleStrike>()
            .ActivateOnEnter<SickleSlash1>()
            .ActivateOnEnter<SickleSlash2>()
            .ActivateOnEnter<AbyssalReaper>()
            .ActivateOnEnter<AbyssalReaperKnockback>()
            .ActivateOnEnter<Petrifaction1>()
            .ActivateOnEnter<Petrifaction2>()
            .ActivateOnEnter<BloodyHarvest>()
            .ActivateOnEnter<Deathstrike>()
            .ActivateOnEnter<FlameWreath>()
            .ActivateOnEnter<SerpentineStrike>()
            .ActivateOnEnter<DemonicDescent>()
            .ActivateOnEnter<EchidnaCleave>()
            .ActivateOnEnter<Gehenna>()
            .ActivateOnEnter<SplitTether>()
            .ActivateOnEnter<Adds>();
    }
}

class SickleStrike(BossModule module) : Components.SingleTargetCast(module, AID.SickleStrike);

abstract class SickleSlash(BossModule module, Enum aid) : Components.StandardAOEs(module, aid, new AOEShapeRect(18.5f, 30));
class SickleSlash1(BossModule module) : SickleSlash(module, AID.SickleSlash1);
class SickleSlash2(BossModule module) : SickleSlash(module, AID.SickleSlash2);

class AbyssalReaper(BossModule module) : Components.StandardAOEs(module, AID.AbyssalReaper, 14);
class AbyssalReaperKnockback(BossModule module) : Components.KnockbackFromCastTarget(module, AID.AbyssalReaper, 5, shape: new AOEShapeCircle(14f), stopAtWall: true);
class Petrifaction1(BossModule module) : Components.CastGaze(module, AID.Petrifaction1);
class Petrifaction2(BossModule module) : Components.CastGaze(module, AID.Petrifaction2);
class BloodyHarvest(BossModule module) : Components.StandardAOEs(module, AID.BloodyHarvest, 12);
class Deathstrike(BossModule module) : Components.StandardAOEs(module, AID.Deathstrike, new AOEShapeRect(62, 3));
class FlameWreath(BossModule module) : Components.StandardAOEs(module, AID.FlameWreath, 18);
class SerpentineStrike(BossModule module) : Components.StandardAOEs(module, AID.SerpentineStrike, 20);
class DemonicDescent(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon63, AID.DemonicDescent, 10f, 5.1f, 8, 24)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == StackAction)
        {
            Stacks.Clear();
            ++NumFinishedStacks;
        }
    }
}
class EchidnaCleave(BossModule module) : Components.Cleave(module, AID.AutoAttack3, new AOEShapeCone(14f, 60f.Degrees()), (uint)OID.Echidna);

class Gehenna(BossModule module) : Components.RaidwideInstant(module, AID.Gehenna, 1.5f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID == (uint)AID.Unknown && Activation == default)
            Activation = WorldState.FutureTime(Delay);
    }
}

class SplitTether(BossModule module) : BossComponent(module)
{
    private readonly List<(Actor a, Actor b)> _tethers = [];

    public override void OnTethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID != (uint)TetherID.Tether2 || WorldState.Actors.Find(tether.Target) is not { } target)
            return;

        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            if ((a == source && b == target) || (a == target && b == source))
                return;
        }
        _tethers.Add((source, target));
    }

    public override void OnUntethered(Actor source, in ActorTetherInfo tether)
    {
        if (tether.ID != (uint)TetherID.Tether2)
            return;

        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (a, b) = _tethers[i];
            if (a == source || b == source)
                _tethers.RemoveAt(i);
        }
    }

    public override void Update()
    {
        for (var i = _tethers.Count - 1; i >= 0; --i)
        {
            var (a, b) = _tethers[i];
            if (a.IsDeadOrDestroyed || b.IsDeadOrDestroyed)
                _tethers.RemoveAt(i);
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            Arena.AddLine(a.Position, b.Position, ArenaColor.Danger);
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var count = _tethers.Count;
        for (var i = 0; i < count; ++i)
        {
            var (a, b) = _tethers[i];
            if (a.TargetID == actor.InstanceID || b.TargetID == actor.InstanceID)
            {
                hints.Add("Separate tethered adds!");
                return;
            }
        }
    }
}

class Adds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Bloodguard, (uint)OID.Echidna, (uint)OID.Dexter, (uint)OID.Sinister]);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 120, NameID = 4631, Incomplete = true)]
public class A14Echidna(ModuleInit init) : BossModule(init, new(288, -126), new ArenaBoundsCircle(29.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        if (!PrimaryActor.IsDeadOrDestroyed)
            Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Echidna), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Dexter), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Sinister), ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Bloodguard), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.Boss => 0,
                _ => 1
            };
        }
    }
}
