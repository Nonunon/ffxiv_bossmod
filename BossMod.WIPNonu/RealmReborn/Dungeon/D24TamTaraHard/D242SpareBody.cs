namespace BossMod.RealmReborn.Dungeon.D24TamTaraHard.D242SpareBody;

public enum OID : uint
{
    Boss = 0xBED, // R1.000, x1
    Dantalion = 0x1B2, // R0.500, x5
    NamelessSpirit = 0xBEB, // R1.000, x10
    NamelessSoul = 0xBEC, // R2.000, x2
    PaiyoReiyo = 0xBEE, // R0.500, x1, the captive in the middle
    DefiledCoffin = 0x1E947C, // R2.000, x4, EventObj type
    TornFolio = 0x1E954E, // R0.500, x4, EventObj type
    Actor1E963D = 0x1E963D, // R0.500, x3, EventObj type
}

public enum AID : uint
{
    AutoAttack = 1461, // Boss->player, no cast, single-target
    IronJustice = 2320, // Boss->self, no cast, range 8+R 120-degree cone
    IronJustice1 = 2396, // Boss->self, no cast, range 8+R 120-degree cone
    Cloudcover = 2397, // Boss->location, 3.0s cast, range 6 circle
    SoulBurst = 2399, // NamelessSoul->self, no cast, range 12 circle
    SpiritBurst = 2400, // NamelessSpirit->self, no cast, range 6 circle
    SoulCharge = 2401, // NamelessSoul->Boss, no cast, single-target
}

class Cloudcover(BossModule module) : Components.StandardAOEs(module, AID.Cloudcover, 6);

// Nameless Spirits and Souls drift from portals toward Paiyo Reiyo in the middle; a player touching one (0.3-2y in both logs)
// sets it off early (Spirit Burst 6y, Soul Burst 12y), so non-tanks run through them before they reach him (wiki)
class CatchSpirits(BossModule module) : Components.GenericTowers(module)
{
    public override void Update()
    {
        Towers.Clear();
        var tanks = Raid.WithSlot().WhereActor(a => a.Role == Role.Tank).Mask();
        foreach (var s in Module.Enemies(OID.NamelessSpirit).Where(a => !a.IsDead))
            Towers.Add(new(s.Position, 2, forbiddenSoakers: tanks));
        foreach (var s in Module.Enemies(OID.NamelessSoul).Where(a => !a.IsDead))
            Towers.Add(new(s.Position, 3, forbiddenSoakers: tanks));
    }
}

// Paiyo Reiyo is a captive listed as an enemy: any damage on him makes the boss stronger, his death wipes the party
class PaiyoReiyo(BossModule module) : BossComponent(module)
{
    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var p in Module.Enemies(OID.PaiyoReiyo))
            hints.SetPriority(p, AIHints.Enemy.PriorityForbidden);
    }
}

class D242SpareBodyStates : StateMachineBuilder
{
    public D242SpareBodyStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Cloudcover>()
            .ActivateOnEnter<CatchSpirits>()
            .ActivateOnEnter<PaiyoReiyo>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 24, NameID = 2855, Incomplete = true)]
public class D242SpareBody(ModuleInit init) : BossModule(init, new(88f, -41.8f), new ArenaBoundsCircle(20)); // navmesh: a 20y round room, Paiyo Reiyo near the middle
