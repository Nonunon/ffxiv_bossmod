namespace BossMod.Stormblood.Dungeon.D07KuganeCastle.D072DojunMaru;

public enum OID : uint
{
    Boss = 0x1A76, // R2.800, x1
    Daigoro = 0x18D6, // R0.500, x29
    EliteOnmitsu = 0x1A77, // R2.000, x2
    EliteOnmitsu1 = 0x1BC8, // R2.000, x6
    Actor1EA1A1 = 0x1EA1A1, // R0.500-2.000, x40, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/EliteOnmitsu->player, no cast, single-target
    Issen = 7831, // Boss->player, no cast, single-target
    JujiShuriken = 7832, // Boss->self, 3.0s cast, range 60+R width 3 rect
    ClockworkMedium = 7833, // Boss->self, 3.0s cast, single-target
    Ability7834 = 7834, // EliteOnmitsu1->self, no cast, single-target
    ClockworkRaiton = 7835, // Boss->self, 5.0s cast, single-target
    ClockworkRaiton1 = 7836, // Daigoro->players, no cast, range 8 circle
    TatamiGaeshi = 7837, // EliteOnmitsu1->self, 3.0s cast, single-target
    TatamiGaeshi1 = 7838, // Daigoro->self, 3.0s cast, range 42+R width 10 rect
    JujiShuriken1 = 7840, // EliteOnmitsu->self, 3.0s cast, range 60+R width 3 rect
    TatamiGaeshi2 = 9446, // Daigoro->player, no cast, single-target
}

public enum IconID : uint
{
    Icon95 = 95, // player
}

class JujiShuriken(BossModule module) : Components.StandardAOEs(module, AID.JujiShuriken, new AOEShapeRect(62.8f, 1.5f));
class TatamiGaeshi1(BossModule module) : Components.StandardAOEs(module, AID.TatamiGaeshi1, new AOEShapeRect(42.5f, 5));
class JujiShuriken1(BossModule module) : Components.StandardAOEs(module, AID.JujiShuriken1, new AOEShapeRect(62, 1.5f));

// TODO: Icon95 -> ClockworkRaiton1 (cast type 2, range 8): 2/2 marks, 5.8s later, 1.5 hit, 2 marked at once

class EliteOnmitsuAdds(BossModule module) : Components.Adds(module, (uint)OID.EliteOnmitsu);

class D072DojunMaruStates : StateMachineBuilder
{
    public D072DojunMaruStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<EliteOnmitsuAdds>()
            .ActivateOnEnter<JujiShuriken>()
            .ActivateOnEnter<TatamiGaeshi1>()
            .ActivateOnEnter<JujiShuriken1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 262, NameID = 6087, Incomplete = true)]
public class D072DojunMaru(ModuleInit init) : BossModule(init, new(280.1f, 60.1f), new ArenaBoundsCircle(15)); // TODO: arena from where players stood, not traced
