namespace BossMod.Heavensward.Raid.A8NOnslaughter;

// Brute Justice runs a fixed cycle (same timings in both kills, from the Double Rocket Punch cast): Double Rocket Punch, Missile Command
// -> Long Needle, Flarethrower, Apocalyptic Ray, Super Jump, Flarethrower, Missile Command -> Short Needle x3, Double Rocket Punch,
// Flarethrower, Missile Command -> Long Needle, Mega Beam, J Kick. Then the split: Blaster + Vortexer, Brawler, Swindler and Onslaughter
// each do one thing, untargetable, and Brute Justice comes back to start over.

class DoubleRocketPunch(BossModule module) : Components.CastSharedTankbuster(module, AID.DoubleRocketPunch, 3f);
class MegaBeamBJ(BossModule module) : Components.StandardAOEs(module, AID.MegaBeamBJ, new AOEShapeRect(75.4f, 3f));
class LongNeedlePuddle(BossModule module) : Components.StandardAOEs(module, AID.LongNeedlePuddle, 6f);
class LongNeedleStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.LongNeedle, AID.LongNeedleStack, 6f, 5.8f, 2, 8);

// lands on the target's spot at the cast end and hits everyone within 10y (8.1-9.2y hit, 14y+ safe)
class SuperJump(BossModule module) : Components.BaitAwayCast(module, AID.SuperJump, new AOEShapeCircle(10f), true);

// Flarethrower (no cast, 90-degree cone at the tank) comes 5.3s after the first Double Rocket Punch of the cycle, 6.2s after Super Jump
// and 7.1s after the second Double Rocket Punch; hits seen out to 44 degrees off the tank, misses from 48
class Flarethrower(BossModule module) : TimedTankBait(module, AID.Flarethrower, new AOEShapeCone(36.4f, 45f.Degrees()), false)
{
    private int _punches;

    protected override Actor? Source => Module.PrimaryActor;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        switch ((AID)spell.Action.ID)
        {
            case AID.DoubleRocketPunch:
                Expect(++_punches % 2 == 1 ? 5.3f : 7.1f);
                break;
            case AID.SuperJump:
                Expect(6.2f);
                break;
            case AID.JKick:
                _punches = 0;
                break;
        }
    }
}

// the cast is a visual, then 5 ticks ~1.07s apart along its rotation from 0.6s after it ends: stand behind the boss
class ApocalypticRay(BossModule module) : Components.GenericAOEs(module, AID.ApocalypticRay)
{
    private static readonly AOEShapeCone _shape = new(30.4f, 45f.Degrees());
    private AOEInstance? _aoe;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => Utils.ZeroOrOne(_aoe);

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.ApocalypticRayVisual)
        {
            NumCasts = 0;
            _aoe = new(_shape, caster.Position, spell.Rotation, Module.CastFinishAt(spell, 0.6f));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction && ++NumCasts >= 5)
            _aoe = null;
    }
}

// Missile Command opens each needle: 1st and 3rd of the cycle are Long Needle, the 2nd is Short Needle (3 raidwides, 2.1s then 3s apart)
class ShortNeedle(BossModule module) : Components.CastCounter(module, AID.ShortNeedle)
{
    private int _commands;
    private readonly List<DateTime> _hits = [];

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.MissileCommand:
                if (++_commands == 2)
                {
                    _hits.Clear();
                    _hits.AddRange([WorldState.FutureTime(2.05f), WorldState.FutureTime(5.05f), WorldState.FutureTime(8.05f)]);
                }
                break;
            case AID.ShortNeedle:
                ++NumCasts;
                if (_hits.Count > 0)
                    _hits.RemoveAt(0);
                break;
            case AID.JKick:
                _commands = 0;
                break;
        }
    }

    public override void Update() => _hits.RemoveAll(t => t < WorldState.FutureTime(-1.5f));

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_hits.Count > 0)
            hints.Add($"Raidwide x{_hits.Count} (Short Needle)");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_hits.Count > 0)
            hints.AddPredictedDamage(Raid.WithSlot().Mask(), _hits[0]);
    }
}

// J Kick (raidwide, no cast) lands 5.3s after Mega Beam; Brute Justice is untargetable from just before it until the split ends
class JKick(BossModule module) : Components.RaidwideInstant(module, AID.JKick, 5.3f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID == (uint)AID.MegaBeamBJ)
            Activation = WorldState.FutureTime(Delay);
    }
}

// split: Onslaughter drops in (Drop, raidwide) and follows with 100-megatonze Shock 1.2s later, then one Mega Beam
class Drop(BossModule module) : Components.RaidwideCast(module, AID.Drop, "Raidwide x2");
class HundredMegatonzeShock(BossModule module) : Components.RaidwideInstant(module, AID.HundredMegatonzeShock, 1.2f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID == (uint)AID.Drop)
            Activation = WorldState.FutureTime(Delay);
    }
}

class A8NBruteJusticeStates : StateMachineBuilder
{
    public A8NBruteJusticeStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DoubleRocketPunch>()
            .ActivateOnEnter<LongNeedlePuddle>()
            .ActivateOnEnter<LongNeedleStack>()
            .ActivateOnEnter<Flarethrower>()
            .ActivateOnEnter<ApocalypticRay>()
            .ActivateOnEnter<SuperJump>()
            .ActivateOnEnter<ShortNeedle>()
            .ActivateOnEnter<MegaBeamBJ>()
            .ActivateOnEnter<JKick>()
            .ActivateOnEnter<Minefield>()
            .ActivateOnEnter<SteamBomb>()
            .ActivateOnEnter<EarthMissile>()
            .ActivateOnEnter<Sludge>()
            .ActivateOnEnter<IcePatch>()
            .ActivateOnEnter<IceMissile>()
            .ActivateOnEnter<SuperCyclone>()
            .ActivateOnEnter<SuperCycloneKnockback>()
            .ActivateOnEnter<Attachment>()
            .ActivateOnEnter<Mirage>()
            .ActivateOnEnter<Supercharge>()
            .ActivateOnEnter<Height>()
            .ActivateOnEnter<Enumeration>()
            .ActivateOnEnter<Drop>()
            .ActivateOnEnter<HundredMegatonzeShock>()
            .ActivateOnEnter<MegaBeam>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 139, NameID = 4708, PrimaryActorOID = (uint)OID.BruteJustice, Incomplete = true)]
public class A8NBruteJustice(ModuleInit init) : BossModule(init, default, Robots.Bounds)
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Robots.All.SelectMany(Enemies), ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Boss), ArenaColor.Enemy);
    }
}
