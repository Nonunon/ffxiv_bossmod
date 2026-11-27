namespace BossMod.RealmReborn.Raid.T06Rafflesia;

public enum OID : uint
{
    Boss = 0xAA6, // R3.680, x1
    Helper = 0xAAB, // R0.500, x15
    DarkMatterSlug = 0xAAA, // R0.800, x3, spawn during fight
}

public enum AID : uint
{
    AutoAttack = 872, // Boss/DarkMatterSlug->player, no cast, single-target
    Leafstorm = 1950, // Boss->self, 2.7s cast, range 50 circle, raidwide

    // TODO: the rest is from cactbot's timeline and the Action sheet, unseen in our logs
    BloodyCaress = 1943, // Boss->self, no cast, range 8 cone
    ThornWhip = 2169, // Boss->player, no cast, tether
    BriaryGrowth = 2180, // Boss->self, no cast
    FloralTrap = 1945, // Boss->self, no cast, range 45
    Devour = 1946, // Boss->self, no cast, range 8
    Spit = 1947, // Boss->self, 3.0s cast, range 60
    BlightedBouquet = 1949, // Boss->self, 4.0s cast, range 100
    ViscidEmission = 1948, // Boss->player, no cast, single-target
    AcidRain = 2156, // Boss->self, 2.0s cast
    Swarm = 1952, // Boss->player, 3.0s cast, single-target
    RottenStench = 1954, // Boss->self, no cast, range 45 width 12 rect, shared
}

class Leafstorm(BossModule module) : Components.RaidwideCast(module, AID.Leafstorm);

class T06RafflesiaStates : StateMachineBuilder
{
    public T06RafflesiaStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Leafstorm>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 98, NameID = 2609, Incomplete = true)]
public class T06Rafflesia(ModuleInit init) : BossModule(init, new(-275, 32), new ArenaBoundsCircle(25)); // TODO: arena from where players stood, not traced
