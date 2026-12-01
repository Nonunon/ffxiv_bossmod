namespace BossMod.RealmReborn.Dungeon.D27SastashaHard.D271Karlabos;

public enum OID : uint
{
    Boss = 0xCBA, // R4.000, x1
    Tail = 0xD08, // R0.500, x3
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    Impale = 3054, // Boss->player, no cast, single-target
    MarkOfDeath = 3055, // Boss->player, no cast, single-target
    Inspire = 3056, // Boss->player, no cast, single-target
    StunClaws = 3057, // Boss->player, no cast, single-target
    Expire = 3058, // Boss->self, no cast, single-target
    AquaBall = 3059, // Tail->player, no cast, range 5 circle
    TailScrew = 3060, // Boss->player, 3.0s cast, single-target
    WildInstinct = 3061, // Boss->self, no cast, single-target
}

public enum SID : uint
{
    Prey = 420, // Boss->player
    Slime = 569, // Tail->player
}

// stunnable, not interruptible
class TailScrew(BossModule module) : Components.CastInterruptHint(module, AID.TailScrew, false, true);

// the marked player gets stunned later; a tank should pass it to someone who can stun tail screw
class MarkOfDeath(BossModule module) : BossComponent(module)
{
    private BitMask _marked;

    public override void OnStatusGain(Actor actor, in ActorStatus status)
    {
        if ((SID)status.ID == SID.Prey)
            _marked.Set(Raid.FindSlot(actor.InstanceID));
    }

    public override void OnStatusLose(Actor actor, in ActorStatus status)
    {
        if ((SID)status.ID == SID.Prey)
            _marked.Clear(Raid.FindSlot(actor.InstanceID));
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_marked[slot] && actor.Role == Role.Tank)
            hints.Add("Run through a DPS to pass the mark!");
    }
}

class D271KarlabosStates : StateMachineBuilder
{
    public D271KarlabosStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<TailScrew>()
            .ActivateOnEnter<MarkOfDeath>();
    }
}

// mechanics ported from BossModReborn (Zaventh); 0 errors on the 2026-11-30 PLD run, where everyone fought within 18.2y of the centre
[ModuleInfo(Contributors = "Zaventh, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 28, NameID = 3014, Incomplete = true)]
public class D271Karlabos(ModuleInit init) : BossModule(init, new(166, -85), new ArenaBoundsCircle(21));
