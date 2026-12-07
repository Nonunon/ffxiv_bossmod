namespace BossMod.Heavensward.Raid.A6NBrawler;

public enum OID : uint
{
    Boss = 0x15CE, // R2.250, x1
    Helper = 0x15D3, // R0.500, x3, mixed types
    Actor1e8536 = 0x1E8536, // R2.000, x1, EventObj type
    Actor1e8f2f = 0x1E8F2F, // R0.500, x3 (spawn during fight), EventObj type
    Actor1e8fb8 = 0x1E8FB8, // R2.000, x6 (spawn during fight), EventObj type
    Blaster = 0x15CB, // R2.250, x1
    Actor1e9fcd = 0x1E9FCD, // R2.000, x1, EventObj type
    Actor1e9fc8 = 0x1E9FC8, // R2.000, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 5908, // Boss->player, no cast, single-target
    MagickedMark = 5909, // Boss->player, no cast, single-target
    Attachment = 5633, // Boss->self, no cast, single-target
    SingleBuster = 5911, // Boss->self, no cast, range 70+R width 8 rect
    DoubleBuster = 5912, // Boss->self, no cast, range 70+R width 16 rect
    RocketDrill = 5913, // Boss->player, no cast, single-target
}

public enum SID : uint
{
    MagicVulnerabilityUp = 658, // Boss->player, extra=0x1/0x2/0x3
}

// Attachment (no cast) is followed 6.1s later by one of Single Buster (8y wide laser), Double Buster (16y wide) or Rocket Drill
// (single target, usually the off tank); the first is always Single, the rest come in no fixed order (three logs). The arm
// glow that tells them apart isn't in the log, so the tank's bait is drawn at the Single width and everyone else keeps out
// of the Double width
class Attachment(BossModule module) : Components.GenericBaitAway(module, damageType: AIHints.PredictedDamageType.Tankbuster)
{
    private static readonly AOEShapeRect _single = new(72.3f, 4f);
    private static readonly AOEShapeRect _double = new(72.3f, 8f);

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (ActiveBaitsOn(actor).Any())
            hints.Add(NumCasts == 0 ? "Single laser on you: face him away" : "Laser or drill on you: one arm lit = narrow laser, both = wide laser", false);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        foreach (var b in ActiveBaitsNotOn(actor))
            hints.AddForbiddenZone(_double, b.Source.Position, b.Rotation, b.Activation);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.Attachment:
                if (WorldState.Actors.Find(caster.TargetID) is { } target)
                    CurrentBaits.Add(new(caster, target, _single, WorldState.FutureTime(6.1f)));
                break;
            case (uint)AID.SingleBuster:
            case (uint)AID.DoubleBuster:
            case (uint)AID.RocketDrill:
                ++NumCasts;
                CurrentBaits.Clear();
                break;
        }
    }
}

class A6NBrawlerStates : StateMachineBuilder
{
    public A6NBrawlerStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Attachment>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4703, Incomplete = true)]
public class A6NBrawler(ModuleInit init) : BossModule(init, new(0f, -184f), new ArenaBoundsCircle(19.5f));
