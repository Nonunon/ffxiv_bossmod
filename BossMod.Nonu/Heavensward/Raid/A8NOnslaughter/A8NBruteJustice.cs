namespace BossMod.Heavensward.Raid.A8NOnslaughter;

// Brute Justice runs a fixed cycle (same timings in both kills, from the Double Rocket Punch cast): Double Rocket Punch, Missile Command
// -> Long Needle, Flarethrower, Apocalyptic Ray, Super Jump, Flarethrower, Missile Command -> Short Needle x3, Double Rocket Punch,
// Flarethrower, Missile Command -> Long Needle, Mega Beam, J Kick. Then the split: Blaster + Vortexer, Brawler, Swindler and Onslaughter
// each do one thing, untargetable, and Brute Justice comes back to start over.

class DoubleRocketPunch(BossModule module) : Components.CastSharedTankbuster(module, AID.DoubleRocketPunch, 3f);
class MegaBeamBJ(BossModule module) : Components.StandardAOEs(module, AID.MegaBeamBJ, new AOEShapeRect(75.4f, 3f));
class LongNeedlePuddle(BossModule module) : Components.StandardAOEs(module, AID.LongNeedlePuddle, 6f);
class LongNeedleStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.LongNeedle, AID.LongNeedleStack, 6f, 5.8f, 2, 8);

// lands on the target's spot at the cast end and hits everyone within 10y (8.1-10.2y hit, 14y+ safe) with a knockback;
// the target is usually still moving, so the AI keeps 2y more than the circle (12-09 MCH was clipped on its edge)
class SuperJump(BossModule module) : Components.BaitAwayCast(module, AID.SuperJump, new AOEShapeCircle(10f), true)
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        foreach (var b in ActiveBaits)
            if (b.Target != actor)
                hints.AddForbiddenZone(ShapeDistance.Circle(b.Target.Position, 12f), b.Activation);
    }
}

// Flarethrower (no cast, 90-degree cone at the tank) comes 5.3s after the first Double Rocket Punch of the cycle, 6.2s after Super Jump
// and 7.1s after the second Double Rocket Punch; hits seen out to 44 degrees off the tank, misses from 48
class Flarethrower(BossModule module) : TimedTankBait(module, AID.Flarethrower, new AOEShapeCone(36.4f, 45f.Degrees()), false)
{
    private int _punches;

    protected override Actor? Source => Module.Enemies(OID.BruteJustice).FirstOrDefault();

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

// split: Onslaughter lands in the middle (Drop does no damage itself) and 100-megatonze Shock follows 1.1s later, then one Mega Beam.
// The Shock is proximity damage: 5658 at 9.3y and 1672 at 17.0y counting shields, flat (~900-1300, tanks ~500-650) from 19.3y out.
class HundredMegatonzeShock(BossModule module) : Components.GenericAOEs(module, AID.HundredMegatonzeShock)
{
    private AOEInstance? _aoe;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => Utils.ZeroOrOne(_aoe);

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Drop)
            _aoe = new(new AOEShapeCircle(18f), caster.Position, default, Module.CastFinishAt(spell, 1.1f));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (spell.Action.ID == (uint)AID.HundredMegatonzeShock)
            _aoe = null;
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_aoe != null)
            hints.Add("Onslaughter lands in the middle: run to a wall");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (_aoe is { } aoe) // everyone takes at least the flat part
            hints.AddPredictedDamage(Raid.WithSlot().Mask(), aoe.Activation);
    }
}

// the robots merge into Brute Justice: Transform hits everyone and knocks back 9.9-10.1s after it spawns (when this phase starts)
class Transform : Components.RaidwideInstant
{
    public Transform(BossModule module) : base(module, AID.Transform, 10f, "Raidwide + knockback (Transform)")
    {
        Activation = WorldState.FutureTime(Delay);
    }
}
