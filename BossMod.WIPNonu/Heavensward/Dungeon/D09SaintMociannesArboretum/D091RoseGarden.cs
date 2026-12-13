namespace BossMod.Heavensward.Dungeon.D09SaintMociannesArboretum.D091RoseGarden;

public enum OID : uint
{
    Boss = 0x142F, // R5.775
    RoseBud = 0x1430, // R0.9
    RoseHip = 0x1431, // R1.5
    ResinVoidzone = 0x1E9E38, // R0.5
    Helper2 = 0x14C6,
    Helper1 = 0x14C5
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target

    VineProbe = 5228, // Boss->self, no cast, range 6+R width 7 rect
    EarthyBreathVisual = 5231, // RoseBud->self, 5.0s cast, single-target
    EarthyBreathFirst = 5316, // Helper2->self, 5.0s cast, range 7+R 30-degree cone
    EarthyBreathRest = 5232, // Helper2->self, no cast, range 7+R width 3 rect
    ExtremelyBadBreathVisual = 5224, // Boss->self, 5.0s cast, single-target
    ExtremelyBadBreath = 5333, // Boss->self, 5.0s cast, range 19+R 90-degree cone
    ExtremelyBadBreathFirst = 5230, // Helper1->self, 5.0s cast, range 24+R 90-degree cone
    ExtremelyBadBreathRepeat = 5225, // Helper1->self, no cast, range 20+R 90-degree cone
    Schizocarps = 5226, // Boss->self, no cast, single-target, spwn Rose Hips
    BurrFester = 5229, // Boss->self, no cast, range 40 circle, raidwide
    ExplosiveDehiscence = 5234 // RoseHip->self, no cast, range 40 circle, rose hips if not killed fast enough
}

// TODO: VineProbe (BMR Cleave) not ported

class ExtremelyBadBreath(BossModule module) : Components.StandardAOEs(module, AID.ExtremelyBadBreath, new AOEShapeCone(24.775f, 45f.Degrees()));

// TODO: ExtremelyBadBreathRotation (BMR GenericRotatingAOE) not ported

// TODO: EarthyBreath (BMR GenericAOEs) not ported

class ResinVoidzone(BossModule module) : Components.Voidzone(module, 5, OID.ResinVoidzone, a => a.EventState == 7);
class RoseHip(BossModule module) : Components.Adds(module, (uint)OID.RoseHip, 1);

class BurrFester(BossModule module) : Components.RaidwideCast(module, AID.BurrFester);

class D091RoseGardenStates : StateMachineBuilder
{
    public D091RoseGardenStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BurrFester>()
            .ActivateOnEnter<ExtremelyBadBreath>()
            .ActivateOnEnter<ResinVoidzone>()
            .ActivateOnEnter<RoseHip>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 41, NameID = 4653, Incomplete = true)]
public class D091RoseGarden(ModuleInit init) : BossModule(init, new(18.221f, -90.993f), new ArenaBoundsRect(20f, 1.25f)) // TODO: first shape of BMR's BuildArena; its cut-outs and unions not ported
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.RoseHip), ArenaColor.Enemy);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.RoseHip => 1,
                _ => 0
            };
        }
    }
}
