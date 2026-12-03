namespace BossMod.RealmReborn.Dungeon.D17PharosSirius.D171SymondTheUnsinkable;

public enum OID : uint
{
    Boss = 0x8FB, // R0.750, x1
    ZombieWarHound = 0x8FC, // R1.650, x3
    CorruptedCrystal = 0x1B2, // R0.500, x18
    VoidZone1 = 0x1E9058, // R0.500, EventObj type, puddle a crystalline shower leaves, grows to 9
    VoidZone2 = 0x1E9059, // R0.500, EventObj type, grows to 12
    VoidZone3 = 0x1E905A, // R0.500, EventObj type, grows to 15
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/ZombieWarHound->player, no cast, single-target
    PiercingThrust = 1527, // Boss->player, no cast, single-target
    CorruptingShot = 1498, // Boss->self, 2.2s cast, range 30+R width 3 rect
    CorruptingSpit = 1499, // ZombieWarHound->location, 1.0s cast, range 6 circle
    CorruptingBurst = 1500, // CorruptedCrystal->player, no cast, range 6 circle, at 3 crystal stacks
    CrystallineShot = 1501, // Boss->self, 2.5s cast, single-target
    GigaSlash = 1502, // Boss->self, 4.0s cast, range 20+R circle
    CrystallineShower = 1542, // CorruptedCrystal->location, 3.5s cast, range 9 circle
}

public enum SID : uint
{
    CorruptedCrystal = 374, // ZombieWarHound->player, extra=stacks
    VulnerabilityUp = 202, // CorruptedCrystal->player, extra=stacks
}

class CorruptingShot(BossModule module) : Components.StandardAOEs(module, AID.CorruptingShot, new AOEShapeRect(30.75f, 1.5f));
class CorruptingSpit(BossModule module) : Components.StandardAOEs(module, AID.CorruptingSpit, 6);

// the shower leaves a puddle that grows 9 -> 12 -> 15 over ~11s, every growth adds a crystal stack to anyone inside,
// so the whole 15y is kept clear from the cast start until the last stage is gone (~25s)
class CrystallineShower(BossModule module) : Components.GenericAOEs(module, AID.CrystallineShower)
{
    private readonly List<AOEInstance> _aoes = [];
    private static readonly AOEShapeCircle _shape = new(15);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.CrystallineShower)
            _aoes.Add(new(_shape, spell.LocXZ, default, Module.CastFinishAt(spell)));
    }

    public override void OnActorDestroyed(Actor actor)
    {
        if ((OID)actor.OID == OID.VoidZone3)
            _aoes.RemoveAll(a => a.Origin.InCircle(actor.Position, 3));
    }

    public override void Update()
    {
        _aoes.RemoveAll(a => WorldState.CurrentTime > a.Activation.AddSeconds(30)); // safety net if the puddle goes unseen
    }
}

// knockback, about 15y in the logs (less against a wall)
class GigaSlash(BossModule module) : Components.KnockbackFromCastTarget(module, AID.GigaSlash, 15, stopAtWall: true);
class ZombieWarHound(BossModule module) : Components.Adds(module, (uint)OID.ZombieWarHound, 1);

// at 3 crystal stacks the player explodes for 6y, so they take it away from the party
class CorruptingBurst(BossModule module) : Components.GenericBaitAway(module, centerAtTarget: true)
{
    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if ((SID)status.ID == SID.CorruptedCrystal && status.Extra >= 3)
            CurrentBaits.Add(new(actor, actor, new AOEShapeCircle(6), WorldState.FutureTime(2.5f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.CorruptingBurst)
            CurrentBaits.Clear();
    }
}

class D171SymondTheUnsinkableStates : StateMachineBuilder
{
    public D171SymondTheUnsinkableStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CorruptingShot>()
            .ActivateOnEnter<CorruptingSpit>()
            .ActivateOnEnter<CrystallineShower>()
            .ActivateOnEnter<GigaSlash>()
            .ActivateOnEnter<ZombieWarHound>()
            .ActivateOnEnter<CorruptingBurst>();
    }
}

// mechanics ported from BossModReborn (wen); only seen in short unsynced logs here
[ModuleInfo(Contributors = "wen, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 17, NameID = 2259, Incomplete = true)]
public class D171SymondTheUnsinkable(ModuleInit init) : BossModule(init, new(42, -56), new ArenaBoundsCircle(20));
