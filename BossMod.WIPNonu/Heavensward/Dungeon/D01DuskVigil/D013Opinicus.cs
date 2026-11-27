namespace BossMod.Heavensward.Dungeon.D01DuskVigil.D013Opinicus;

public enum OID : uint
{
    Boss = 0xE8D, // R4.600, x1
    Rubble = 0xE8E, // R2.500, x2
    WhirlingGaol = 0x10A3, // R1.000, x2
    Rubble1 = 0x12EE, // R2.500, x2
    Rubble2 = 0x12EF, // R2.500, x2
    Actor1E9993 = 0x1E9993, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 871, // Boss->player, no cast, single-target
    GoldenTalons = 3692, // Boss->self/players, 5.0s cast, single-target
    Freefall = 3693, // Boss->players/3943/3944, 5.0s cast, range 8 circle
    AlpineDraft = 3694, // Boss->self, 2.5s cast, range 60+R width 5 rect
    WhirlingGaol = 3695, // Boss->self, 6.0s cast, single-target
    WindsOfWinter = 3696, // Boss->self, 6.0s cast, range 60 ???
    WhirlingGaol1 = 3697, // WhirlingGaol->self, 4.0s cast, range 8 circle
    Imprison = 3698, // WhirlingGaol->self, no cast, range 60 ???
    Whirligig = 3699, // WhirlingGaol->self, no cast, range 8 ???
    FallingRubble = 3700, // Rubble/Rubble1/Rubble2->self, 2.5s cast, range 2+R circle
}

public enum IconID : uint
{
    Icon218 = 218, // player
    Icon499 = 499, // 3943/3944
}

class GoldenTalons(BossModule module) : Components.SingleTargetCast(module, AID.GoldenTalons);
class AlpineDraft(BossModule module) : Components.StandardAOEs(module, AID.AlpineDraft, new AOEShapeRect(64.6f, 2.5f));
class WhirlingGaol1(BossModule module) : Components.StandardAOEs(module, AID.WhirlingGaol1, 8);
class FallingRubble(BossModule module) : Components.StandardAOEs(module, AID.FallingRubble, 4.5f);

// TODO: Icon218 -> GoldenTalons (cast type 1, range 0): 2/9 marks, 5.0s later, 1 hit, 1 marked at once
// TODO: Icon499 never seen on a player in our logs

class Freefall(BossModule module) : Components.SpreadFromCastTargets(module, AID.Freefall, 8);

class D013OpinicusStates : StateMachineBuilder
{
    public D013OpinicusStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Freefall>()
            .ActivateOnEnter<GoldenTalons>()
            .ActivateOnEnter<AlpineDraft>()
            .ActivateOnEnter<WhirlingGaol1>()
            .ActivateOnEnter<FallingRubble>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 36, NameID = 3409, Incomplete = true)]
public class D013Opinicus(ModuleInit init) : BossModule(init, new(-70.0f, -387.0f), new ArenaBoundsCircle(20)); // TODO: arena from where players stood, not traced
