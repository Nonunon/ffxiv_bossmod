namespace BossMod.RealmReborn.Dungeon.D31AmdaporKeepHard.D313Ferdiad;

public enum OID : uint
{
    Boss = 0xD68, // R2.550, x1
    AbyssalScythe = 0xD69, // R1.000, x4
    AbyssalLance = 0xD6A, // R1.000, x4
    WickedJester = 0xD6B, // R0.900, x3
    Suppuration = 0xD6C, // R1.200, x3
    CankerousGobbet = 0xD6D, // R1.750, x1
    Troubadour = 0xD6E, // R2.000, x1
}

public enum AID : uint
{
    Sleight = 3178, // Boss->location, no cast, single-target
    AutoAttack = 3180, // Boss->players, no cast, range 8+R ?-degree cone
    JongleursX = 3181, // Boss->player, no cast, single-target
    Blackout = 3182, // Boss->self, 3.0s cast, range 60+R circle
    WildCard = 3183, // Boss->self, 24.0s cast, range 2+R circle, grows a stack at a time while the tethered adds live
    BlackWind = 3184, // Boss->location, no cast, range 5 circle
    JestersReap = 3186, // Boss->self, 9.0s cast, range 12+R 120-degree cone
    DeathScythe = 3187, // AbyssalScythe->self, no cast, range 4+R circle
    AbyssalCharge = 3188, // AbyssalLance->self, 3.0s cast, range 45+R width 4 rect
}

public enum SID : uint
{
    StoneskinPhysical = 152, // none->Boss, from Wild Card's start to ~3s after it
    StoneskinMagical = 153, // none->Boss, same
    AreaOfInfluenceUp = 618, // none->Boss, extra=0x1..0x8 so far
}

public enum TetherID : uint
{
    Tether1 = 1, // WickedJester/Troubadour->Boss
}

class Blackout(BossModule module) : Components.RaidwideCast(module, AID.Blackout);
class JestersReap(BossModule module) : Components.StandardAOEs(module, AID.JestersReap, new AOEShapeCone(14.55f, 60.Degrees()));
class AbyssalCharge(BossModule module) : Components.StandardAOEs(module, AID.AbyssalCharge, new AOEShapeRect(46, 2));

// Wild Card (24s cast from the middle, 2+R base) grows: he stacks Area of Influence Up (618) every ~1.4s until the last tethered
// Wicked Jester or the Troubadour drops to 0 HP (both logs), and the wiki says it covers the arena and wipes if they live. Never seen
// hitting anyone: players 7.6y out at 3 stacks and 12.6y out at 7 went unhit, so it grows at most ~1y a stack, and at 1y the ~16
// stacks of a full cast reach the 20y wall, as the wiki describes. Drawn as 4.55 + 1 per stack. He has Stoneskin (152, 153) from
// the cast start to ~3s after it and every hit on him does 0, so the AI leaves him alone then.
class WildCard(BossModule module) : Components.GenericAOEs(module, AID.WildCard)
{
    private Actor? _caster;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_caster != null)
            yield return new(new AOEShapeCircle(2 + _caster.HitboxRadius + Stacks), _caster.Position, default, Module.CastFinishAt(_caster.CastInfo));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (Module.PrimaryActor.FindStatus(SID.StoneskinPhysical) != null)
            hints.SetPriority(Module.PrimaryActor, AIHints.Enemy.PriorityInvincible);
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_caster != null)
            hints.Add($"Kill the tethered adds! (Wild Card {Stacks} stack(s))");
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _caster = caster;
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _caster = null;
    }

    private int Stacks => _caster?.FindStatus(SID.AreaOfInfluenceUp)?.Extra ?? 0;
}

// Suppuration and the Cankerous Gobbet trap a player for Jester's Reap, so they go first (Nonu, 2026-12-03), then the tethered adds.
class TrapAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Suppuration, (uint)OID.CankerousGobbet], 3);
class TetheredAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.WickedJester, (uint)OID.Troubadour], 2);

// Black Wind hits a player (5y, no cast) and an Abyssal Scythe appears on that spot ~2.3s later, pulsing Death Scythe every
// ~0.9s for ~8s with no telegraph (wiki); hits out to 5.0y (BMR log), drawn 5.5.
class AbyssalScythe(BossModule module) : Components.GenericAOEs(module)
{
    private static readonly AOEShapeCircle Circle = new(5.5f);
    private readonly List<(WPos Pos, DateTime Activation)> _pending = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        foreach (var p in _pending)
            yield return new(Circle, p.Pos, default, p.Activation);
        foreach (var s in Module.Enemies(OID.AbyssalScythe).Where(s => !s.IsDeadOrDestroyed))
            yield return new(Circle, s.Position);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.BlackWind)
            _pending.Add((spell.TargetXZ, WorldState.FutureTime(2.3f)));
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.AbyssalScythe)
            _pending.RemoveAll(p => p.Pos.InCircle(actor.Position, 2));
    }

    public override void Update() => _pending.RemoveAll(p => WorldState.CurrentTime > p.Activation.AddSeconds(2));
}

class D313FerdiadStates : StateMachineBuilder
{
    public D313FerdiadStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TrapAdds>()
            .ActivateOnEnter<TetheredAdds>()
            .ActivateOnEnter<AbyssalScythe>()
            .ActivateOnEnter<Blackout>()
            .ActivateOnEnter<WildCard>()
            .ActivateOnEnter<JestersReap>()
            .ActivateOnEnter<AbyssalCharge>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 29, NameID = 3280, Incomplete = true)]
public class D313Ferdiad(ModuleInit init) : BossModule(init, new(200f, 230f), new ArenaBoundsCircle(20)); // Nonu's loop round the wall stayed 19.7y from his centre spot
