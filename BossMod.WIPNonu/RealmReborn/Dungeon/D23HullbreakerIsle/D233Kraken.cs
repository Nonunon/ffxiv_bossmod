namespace BossMod.RealmReborn.Dungeon.D23HullbreakerIsle.D233Kraken;

public enum OID : uint
{
    Boss = 0xB9A, // R18.000, x1
    Geyser = 0x1B2, // R0.500, x13
    Tentacle = 0xB9B, // R7.500, x2, one after the other; the fight ends when the second dies
    KrakensArm = 0xB9C, // R7.200, x8, four at the start, each respawns once
    Waterspout = 0xB9D, // R1.000, x3, kill before world's end
}

public enum AID : uint
{
    Wallop = 2209, // KrakensArm->self, no cast, range 26+R width 8 rect
    InkBlot = 2212, // Boss->location, 3.0s cast, range 5 circle
    InkBlot1 = 2213, // Geyser->location, no cast, range 3 circle
    Seize = 2215, // Tentacle->player, no cast, single-target
    Hurl = 2216, // Tentacle->player, no cast, single-target
    WaterCannon = 2217, // Tentacle->player, no cast, single-target
    Wallop1 = 2219, // Tentacle->player, no cast, single-target
    WorldsEnd = 2220, // Waterspout->self, no cast, range 23+R circle
    Ink = 2318, // Boss->player, no cast, single-target
}

public enum IconID : uint
{
    Icon7 = 7, // player
}

class InkBlot(BossModule module) : Components.StandardAOEs(module, AID.InkBlot, 5);
class KrakensArm(BossModule module) : Components.Adds(module, (uint)OID.KrakensArm, 1);
class Tentacle(BossModule module) : Components.Adds(module, (uint)OID.Tentacle, 1);
class Waterspout(BossModule module) : Components.Adds(module, (uint)OID.Waterspout, 2)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        if (ActiveActors.Any())
            hints.Add("Kill the Waterspout!");
    }
}

// the kraken himself never takes damage; counts tentacle kills so the fight can end
class TentacleKills(BossModule module) : BossComponent(module)
{
    public int Kills { get; private set; }

    public override void OnIsDeadChanged(Actor actor)
    {
        if ((OID)actor.OID == OID.Tentacle && actor.IsDead)
            ++Kills;
    }
}

// TODO: Icon7 -> Wallop (cast type 4, range 26): 1/4 marks, 7.1s later, 1 hit, 1 marked at once

class D233KrakenStates : StateMachineBuilder
{
    public D233KrakenStates(BossModule module) : base(module)
    {
        SimplePhase(0, id => SimpleState(id, 10000, "Tentacles"), "Arms, waterspouts, tentacles")
            .ActivateOnEnter<InkBlot>()
            .ActivateOnEnter<KrakensArm>()
            .ActivateOnEnter<Tentacle>()
            .ActivateOnEnter<Waterspout>()
            .ActivateOnEnter<TentacleKills>()
            .Raw.Update = () => Module.PrimaryActor.IsDestroyed || Module.FindComponent<TentacleKills>()?.Kills >= 2;
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 23, NameID = 2904, Incomplete = true)]
public class D233Kraken(ModuleInit init) : BossModule(init, new(-353f, 33f), new ArenaBoundsCircle(39)) // TODO: arena from where players stood (they covered about 70y), not traced
{
    // the kraken never enters combat; the pull starts on his arms
    protected override bool CheckPull() => Enemies(OID.KrakensArm).Any(a => a.InCombat);
}
