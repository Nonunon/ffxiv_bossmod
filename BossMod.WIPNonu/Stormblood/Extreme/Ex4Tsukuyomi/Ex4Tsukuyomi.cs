namespace BossMod.Stormblood.Extreme.Ex4Tsukuyomi;

class Reprimand(BossModule module) : Components.RaidwideCast(module, AID.Reprimand);
class Nightbloom(BossModule module) : Components.RaidwideCast(module, AID.Nightbloom);
class NightbloomHelper(BossModule module) : Components.RaidwideCast(module, AID.NightbloomHelper);
class Perilune(BossModule module) : Components.RaidwideCast(module, AID.Perilune, "Raidwide, kills anyone Moonshadowed");
class Antitwilight(BossModule module) : Components.RaidwideCast(module, AID.Antitwilight, "Raidwide, kills anyone Moonlit");

class DanceOfTheDead(BossModule module) : Components.RaidwideInstant(module, AID.DanceOfTheDead, 5)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if ((AID)spell.Action.ID == AID.DanceOfTheDeadVisual2)
            Activation = WorldState.FutureTime(Delay);
    }
}

class Specters(BossModule module) : Components.AddsMulti(module, [(uint)OID.SpecterOfTheHomeland1, (uint)OID.SpecterOfTheHomeland2, (uint)OID.SpecterOfTheEmpire1, (uint)OID.SpecterOfTheEmpire2, (uint)OID.SpecterOfGosetsu], 1);
// these beat up Yotsuyu and fill the gauge
class TetheredSpecters(BossModule module) : Components.AddsMulti(module, [(uint)OID.SpecterOfThePatriarch, (uint)OID.SpecterOfTheMatriarch, (uint)OID.SpecterOfAsahi, (uint)OID.SpecterOfZenos], 2);

class Dispersivity(BossModule module) : Components.RaidwideInstant(module, AID.Dispersivity, 6)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if ((AID)spell.Action.ID == AID.SpecterOfZenosVisual)
            Activation = WorldState.FutureTime(10.1f);
        else if (spell.Action == WatchedAction)
            Activation = WorldState.FutureTime(Delay);
        else if ((AID)spell.Action.ID == AID.NightbloomYotsuyu) // Zenos is dead
            Activation = default;
    }
}

// gun: a line at someone random with no marker, so everybody just bunches up
class LeadOfTheUnderworld(BossModule module) : BossComponent(module)
{
    private DateTime _activation;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.NightfallGun)
            _activation = WorldState.FutureTime(6.3f);
        else if ((AID)spell.Action.ID == AID.LeadOfTheUnderworld)
            _activation = default;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_activation != default)
            hints.Add("Gun: line stack");
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (StackSpot(actor) is { } spot)
            hints.Add("Stack for the line!", !actor.Position.InCircle(spot, 3));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (StackSpot(actor) is { } spot)
            hints.AddForbiddenZone(ShapeDistance.InvertedCircle(spot, 3), _activation);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (StackSpot(pc) is { } spot)
            Arena.AddCircle(spot, 3, ArenaColor.Safe);
    }

    private WPos? StackSpot(Actor actor)
    {
        var others = _activation != default ? Raid.WithoutSlot().Exclude(actor).ToList() : [];
        return others.Count > 0 ? Module.Center + others.Aggregate(default(WDir), (sum, p) => sum + (p.Position - Module.Center)) / others.Count : null;
    }
}

// spear: one cleave each at the tanks, the healers and the damage dealers, two seconds apart
class SteelOfTheUnderworld(BossModule module) : BossComponent(module)
{
    private DateTime _activation;
    private int _numCasts;

    private static readonly Angle _halfAngle = 45.Degrees();

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.NightfallSpear)
        {
            _activation = WorldState.FutureTime(6.7f);
            _numCasts = 0;
        }
        else if ((AID)spell.Action.ID == AID.SteelOfTheUnderworld)
        {
            _activation = ++_numCasts < 3 ? WorldState.FutureTime(2) : default;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_activation != default)
            hints.Add("Spear: split by role around the boss");
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (OtherRoles(actor).Any(p => actor.Position.InCone(Module.PrimaryActor.Position, Module.PrimaryActor.AngleTo(p), _halfAngle)))
            hints.Add("Too close to another role!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var p in OtherRoles(actor))
            hints.AddForbiddenZone(ShapeDistance.Cone(Module.PrimaryActor.Position, 45, Module.PrimaryActor.AngleTo(p), _halfAngle), _activation);
    }

    public override PlayerPriority CalcPriority(int pcSlot, Actor pc, int playerSlot, Actor player, ref uint customColor)
        => _activation == default ? PlayerPriority.Irrelevant : Group(pc) == Group(player) ? PlayerPriority.Normal : PlayerPriority.Danger;

    private IEnumerable<Actor> OtherRoles(Actor actor) => _activation == default ? [] : Raid.WithoutSlot().Where(p => Group(p) != Group(actor));

    private static int Group(Actor player) => player.Role switch
    {
        Role.Tank => 0,
        Role.Healer => 1,
        _ => 2
    };
}

// the cast targets herself, the cone goes to whoever has aggro when it ends
class TormentUntoDeath(BossModule module) : Components.GenericBaitAway(module, damageType: AIHints.PredictedDamageType.Tankbuster)
{
    private Actor? _caster;

    public override void Update()
    {
        CurrentBaits.Clear();
        if (_caster?.CastInfo is { } spell && WorldState.Actors.Find(_caster.TargetID) is { } target)
            CurrentBaits.Add(new(_caster, target, new AOEShapeCone(18.3f, 45.Degrees()), Module.CastFinishAt(spell)));
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.TormentUntoDeath1 or AID.TormentUntoDeath2)
            _caster = caster;
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.TormentUntoDeath1 or AID.TormentUntoDeath2)
        {
            ++NumCasts;
            _caster = null;
        }
    }
}

// six fans then three, or all nine one after another
class TsukiNoMaiogi(BossModule module) : Components.StandardAOEs(module, AID.TsukiNoMaiogi, 10, maxCasts: 6);

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 538, NameID = 7225, Incomplete = true)]
public class Ex4Tsukuyomi(ModuleInit init) : BossModule(init, new(100, 100), new ArenaBoundsCircle(20));
