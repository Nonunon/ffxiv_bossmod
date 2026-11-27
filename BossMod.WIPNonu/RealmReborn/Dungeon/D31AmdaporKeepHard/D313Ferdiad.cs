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
    WildCard = 3183, // Boss->self, 24.0s cast, range 2+R circle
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
class WildCard(BossModule module) : Components.StandardAOEs(module, AID.WildCard, 4.55f);
class JestersReap(BossModule module) : Components.StandardAOEs(module, AID.JestersReap, new AOEShapeCone(14.55f, 60.Degrees()));
class AbyssalCharge(BossModule module) : Components.StandardAOEs(module, AID.AbyssalCharge, new AOEShapeRect(46, 2));

class WickedJesterAdds(BossModule module) : Components.Adds(module, (uint)OID.WickedJester);
class SuppurationAdds(BossModule module) : Components.Adds(module, (uint)OID.Suppuration);
class TroubadourAdds(BossModule module) : Components.Adds(module, (uint)OID.Troubadour);

class D313FerdiadStates : StateMachineBuilder
{
    public D313FerdiadStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<WickedJesterAdds>()
            .ActivateOnEnter<SuppurationAdds>()
            .ActivateOnEnter<TroubadourAdds>()
            .ActivateOnEnter<Blackout>()
            .ActivateOnEnter<WildCard>()
            .ActivateOnEnter<JestersReap>()
            .ActivateOnEnter<AbyssalCharge>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 29, NameID = 3280, Incomplete = true)]
public class D313Ferdiad(ModuleInit init) : BossModule(init, new(198.8f, 231.9f), new ArenaBoundsCircle(19)); // TODO: arena from where players stood, not traced
