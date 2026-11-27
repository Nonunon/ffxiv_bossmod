namespace BossMod.Heavensward.Raid.A6NBrawler;

public enum OID : uint
{
    Boss = 0x15CE, // R2.250, x1
    Swindler = 0x15CF, // R2.250, x1
    Helper = 0x15D3, // R0.500, x49, Helper type
    Actor1E8F2F = 0x1E8F2F, // R0.500, x4, EventObj type
    Actor1E8FB8 = 0x1E8FB8, // R2.000, x9, EventObj type
}

public enum AID : uint
{
    Attachment = 5633, // Boss->self, no cast, single-target
    AutoAttack = 5908, // Boss->player, no cast, single-target
    MagickedMark = 5909, // Boss->player, no cast, single-target
    SingleBuster = 5911, // Boss->self, no cast, range 70+R width 8 rect
    DoubleBuster = 5912, // Boss->self, no cast, range 70+R width 16 rect
    RocketDrill = 5913, // Boss->player, no cast, single-target
}

class A6NBrawlerStates : StateMachineBuilder
{
    public A6NBrawlerStates(BossModule module) : base(module)
    {
        TrivialPhase();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4703, Incomplete = true)]
public class A6NBrawler(ModuleInit init) : BossModule(init, new(1.2f, -192.6f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
