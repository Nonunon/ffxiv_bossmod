namespace BossMod.Heavensward.Dungeon.D07Neverreap.D071Nunyenunc;

public enum OID : uint
{
    Boss = 0xF6B, // R2.800, x1
    Helper = 0x19A, // R0.500, x38
    VunduBrightTotem = 0xF78, // R1.000, x4
    NunyenuncsShadow = 0xF80, // R2.800, x2
    NunyenuncsFeather = 0xF81, // R0.500, x10
    FierceWind = 0x1215, // R1.000, x17
}

public enum AID : uint
{
    AutoAttack = 871, // Boss/NunyenuncsShadow->player, no cast, single-target
    Countershade = 3882, // Boss->self, no cast, range 40 circle
    Filoplumes = 3883, // Boss->self, no cast, range 6+R width 3 rect
    FeatherSquall = 3884, // Boss->self, 2.0s cast, single-target
    FeatherSquall1 = 3885, // Helper->location, 3.0s cast, range 6 circle
    Sideslip = 3886, // Boss->self, no cast, range 40 circle
    Ability4652 = 4652, // Helper->self, no cast, range 40 circle
}

class FeatherSquall1(BossModule module) : Components.StandardAOEs(module, AID.FeatherSquall1, 6);

class NunyenuncsShadowAdds(BossModule module) : Components.Adds(module, (uint)OID.NunyenuncsShadow, 1);
class NunyenuncsFeatherAdds(BossModule module) : Components.Adds(module, (uint)OID.NunyenuncsFeather, 2);

class D071NunyenuncStates : StateMachineBuilder
{
    public D071NunyenuncStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<NunyenuncsShadowAdds>()
            .ActivateOnEnter<NunyenuncsFeatherAdds>()
            .ActivateOnEnter<FeatherSquall1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 33, NameID = 3726, Incomplete = true)]
public class D071Nunyenunc(ModuleInit init) : BossModule(init, new(52.9f, 223.7f), new ArenaBoundsCircle(19)); // TODO: arena from where players stood, not traced
