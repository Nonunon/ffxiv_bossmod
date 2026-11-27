namespace BossMod.Stormblood.Dungeon.D12SwallowsCompass.D123QitianDasheng;

public enum OID : uint
{
    Boss = 0x21D9, // R2.400, x1
    Helper = 0x18D6, // R0.500, x37, Helper type
    ShadowOfTheSage = 0x21DA, // R2.400, x4
    ServantOfTheSage = 0x2232, // R1.050, x8
}

public enum AID : uint
{
    AutoAttack = 870, // ServantOfTheSage->player, no cast, single-target
    AutoAttack1 = 871, // Boss->player, no cast, single-target
    TheShortEnd = 11174, // Boss->player, 3.0s cast, single-target
    BothEnds = 11177, // Boss->self, 6.0s cast, range 30 circle
    MountHuaguo = 11178, // Boss->self, 3.0s cast, range 60+R circle
    Ability11180 = 11180, // Boss/ShadowOfTheSage->location, no cast, single-target
    BothEnds1 = 11182, // ShadowOfTheSage->self, 7.0s cast, range 8 circle
    BothEnds2 = 11183, // ShadowOfTheSage->self, 7.0s cast, range 30 circle
    SecondHeaven = 11185, // Boss->self, 4.0s cast, range 40+R circle
    SplittingHairs = 11186, // Boss->self, 4.0s cast, single-target
    EqualOfHeaven = 11188, // Helper->location, 3.0s cast, range 4 circle
    Ability11463 = 11463, // Boss->self, no cast, single-target
}

class TheShortEnd(BossModule module) : Components.SingleTargetCast(module, AID.TheShortEnd);
class BothEnds(BossModule module) : Components.RaidwideCast(module, AID.BothEnds);
class MountHuaguo(BossModule module) : Components.RaidwideCast(module, AID.MountHuaguo);
class BothEnds1(BossModule module) : Components.StandardAOEs(module, AID.BothEnds1, 8);
class BothEnds2(BossModule module) : Components.RaidwideCast(module, AID.BothEnds2);
class SecondHeaven(BossModule module) : Components.RaidwideCast(module, AID.SecondHeaven);
class EqualOfHeaven(BossModule module) : Components.StandardAOEs(module, AID.EqualOfHeaven, 4);

class ServantOfTheSageAdds(BossModule module) : Components.Adds(module, (uint)OID.ServantOfTheSage);

class D123QitianDashengStates : StateMachineBuilder
{
    public D123QitianDashengStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ServantOfTheSageAdds>()
            .ActivateOnEnter<TheShortEnd>()
            .ActivateOnEnter<BothEnds>()
            .ActivateOnEnter<MountHuaguo>()
            .ActivateOnEnter<BothEnds1>()
            .ActivateOnEnter<BothEnds2>()
            .ActivateOnEnter<SecondHeaven>()
            .ActivateOnEnter<EqualOfHeaven>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 536, NameID = 7203, Incomplete = true)]
public class D123QitianDasheng(ModuleInit init) : BossModule(init, new(16.8f, -242.1f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
