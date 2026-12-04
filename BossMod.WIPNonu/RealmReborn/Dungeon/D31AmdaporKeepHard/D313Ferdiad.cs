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
    WildCard = 3183, // Boss->self, 24.0s cast, range 2+R circle, grows while the tethered adds live
    BlackWind = 3184, // Boss->location, no cast, range 5 circle
    JestersReap = 3186, // Boss->self, 9.0s cast, range 12+R 120-degree cone
    DeathScythe = 3187, // AbyssalScythe->self, no cast, range 4+R circle
    AbyssalCharge = 3188, // AbyssalLance->self, 3.0s cast, range 45+R width 4 rect
}

public enum TetherID : uint
{
    Tether1 = 1, // WickedJester/Troubadour->Boss
}

class Blackout(BossModule module) : Components.RaidwideCast(module, AID.Blackout);
class JestersReap(BossModule module) : Components.StandardAOEs(module, AID.JestersReap, new AOEShapeCone(14.55f, 60.Degrees()));
class AbyssalCharge(BossModule module) : Components.StandardAOEs(module, AID.AbyssalCharge, new AOEShapeRect(46, 2));

// Wild Card (24s cast, at the middle) grows: he stacks 618 every ~1.4s while a tethered Wicked Jester or the Troubadour lives,
// and the wiki says it wipes if they aren't killed. Killing the tethered adds stops it (it did nothing at the end in the 2026-06-08
// BMR log), so they go above everything. Suppuration and the Cankerous Gobbet trap a player for Jester's Reap: free them next.
class WildCard(BossModule module) : Components.CastHint(module, AID.WildCard, "Kill the tethered adds!");
class TetheredAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.WickedJester, (uint)OID.Troubadour], 3);
class TrapAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.Suppuration, (uint)OID.CankerousGobbet], 2);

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
            .ActivateOnEnter<TetheredAdds>()
            .ActivateOnEnter<TrapAdds>()
            .ActivateOnEnter<AbyssalScythe>()
            .ActivateOnEnter<Blackout>()
            .ActivateOnEnter<WildCard>()
            .ActivateOnEnter<JestersReap>()
            .ActivateOnEnter<AbyssalCharge>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 29, NameID = 3280, Incomplete = true)]
public class D313Ferdiad(ModuleInit init) : BossModule(init, ArenaCenter, ArenaShape)
{
    private static readonly WPos ArenaCenter = new(200f, 229.2f);
    // vnavmesh floor (inflated 0.5y), cut where the north corridor widens
    private static readonly ArenaBoundsCustom ArenaShape = new(22, new([new RelPolygonWithHoles([new(4.87f, -20.8f), new(5.22f, -18.03f), new(7.14f, -17.18f), new(10.2f, -16.42f), new(12.3f, -15.1f), new(14.62f, -13.04f), new(17.44f, -9.2f), new(19.49f, -4.32f), new(20.01f, 3.37f), new(17.45f, 10.78f), new(14.62f, 14.64f), new(12.28f, 16.72f), new(5.13f, 20.29f), new(-2.57f, 20.81f), new(-9.99f, 18.25f), new(-14.62f, 14.64f), new(-18.46f, 8.76f), new(-20f, 3.35f), new(-19.49f, -4.32f), new(-17.44f, -9.2f), new(-14.62f, -13.04f), new(-12.28f, -15.12f), new(-8.51f, -16.88f), new(-7.21f, -17.66f), new(-6f, -18.05f), new(-6f, -20.3f), new(-5.8f, -20.8f)])]));
}
