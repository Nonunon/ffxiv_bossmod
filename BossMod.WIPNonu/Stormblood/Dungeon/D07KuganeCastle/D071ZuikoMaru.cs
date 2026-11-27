namespace BossMod.Stormblood.Dungeon.D07KuganeCastle.D071ZuikoMaru;

public enum OID : uint
{
    Boss = 0x1A74, // R3.200, x1
    HarakiriKosho = 0x1A75, // R1.120, x3
    Actor1EA1A1 = 0x1EA1A1, // R0.500-2.000, x40, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Clearout = 7826, // Boss->self, 3.0s cast, range 8+R 120-degree cone
    KenkiRelease = 7827, // Boss->self, 3.0s cast, range 50+R circle
    HelmCrack = 7828, // Boss->players, 5.0s cast, range 6 circle
    Harakiri = 9465, // HarakiriKosho->self, 10.0s cast, range 20 circle
}

public enum IconID : uint
{
    Icon62 = 62, // player
    Icon94 = 94, // HarakiriKosho
}

public enum TetherID : uint
{
    Tether17 = 17, // HarakiriKosho->player
}

class Clearout(BossModule module) : Components.StandardAOEs(module, AID.Clearout, new AOEShapeCone(11.2f, 60.Degrees()));
class KenkiRelease(BossModule module) : Components.RaidwideCast(module, AID.KenkiRelease);
class Harakiri(BossModule module) : Components.StandardAOEs(module, AID.Harakiri, 20);

class HelmCrackStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon62, AID.HelmCrack, 6, 5.1f);
// TODO: Icon94 never seen on a player in our logs

class HarakiriKoshoAdds(BossModule module) : Components.Adds(module, (uint)OID.HarakiriKosho);

class D071ZuikoMaruStates : StateMachineBuilder
{
    public D071ZuikoMaruStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HarakiriKoshoAdds>()
            .ActivateOnEnter<HelmCrackStack>()
            .ActivateOnEnter<Clearout>()
            .ActivateOnEnter<KenkiRelease>()
            .ActivateOnEnter<Harakiri>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 262, NameID = 6085, Incomplete = true)]
public class D071ZuikoMaru(ModuleInit init) : BossModule(init, new(-122.2f, -7.4f), new ArenaBoundsCircle(23)); // TODO: arena from where players stood, not traced
