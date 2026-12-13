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

// the shadow spawns hidden in the mist and stays untargetable until someone gets close, but its position is known from the start
class HiddenShadow(BossModule module) : BossComponent(module)
{
    private readonly IReadOnlyList<Actor> _shadows = module.Enemies(OID.NunyenuncsShadow);

    private IEnumerable<Actor> Hidden => _shadows.Where(s => !s.IsDead && !s.IsTargetable);

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Hidden.Any())
            hints.Add("Find the shadow in the mist!");
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        foreach (var s in Hidden)
            hints.GoalZones.Add(AIHints.GoalSingleTarget(s.Position, 3, 5));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        foreach (var s in Hidden)
            Arena.Actor(s, ArenaColor.Enemy);
    }
}
class NunyenuncsFeatherAdds(BossModule module) : Components.Adds(module, (uint)OID.NunyenuncsFeather, 2);

class D071NunyenuncStates : StateMachineBuilder
{
    public D071NunyenuncStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<NunyenuncsShadowAdds>()
            .ActivateOnEnter<HiddenShadow>()
            .ActivateOnEnter<NunyenuncsFeatherAdds>()
            .ActivateOnEnter<FeatherSquall1>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 33, NameID = 3726, Incomplete = true)]
public class D071Nunyenunc(ModuleInit init) : BossModule(init, new(53.9f, 221.6f), new ArenaBoundsCircle(20));
