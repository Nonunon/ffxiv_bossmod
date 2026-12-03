namespace BossMod.RealmReborn.Dungeon.D24TamTaraHard.D242SpareBody;

public enum OID : uint
{
    Boss = 0xBED, // R1.000, x1
    Dantalion = 0x1B2, // R0.500, x5
    NamelessSpirit = 0xBEB, // R1.000, x10
    NamelessSoul = 0xBEC, // R2.000, x2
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

// untargetable mines that drift a few yards and burst when a player comes within ~2y; nothing else sets them off
class NamelessSpirit(BossModule module) : Components.Voidzone(module, 6, OID.NamelessSpirit, moveHintLength: 2);
class NamelessSoul(BossModule module) : Components.Voidzone(module, 12, OID.NamelessSoul, moveHintLength: 2);

class D242SpareBodyStates : StateMachineBuilder
{
    public D242SpareBodyStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Cloudcover>()
            .ActivateOnEnter<NamelessSpirit>()
            .ActivateOnEnter<NamelessSoul>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 24, NameID = 2855, Incomplete = true)]
public class D242SpareBody(ModuleInit init) : BossModule(init, new(85.5f, -41.5f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
