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

// Attachment (no cast) is followed ~6.1s later by one of Single Buster (8y wide laser), Double Buster (16y wide) or Rocket Drill
// (one player, usually the off tank). The first is always Single, the rest are random (S D S D, S Drill D Drill, S D Drill,
// S Drill D S in four logs). The arms that tell them apart aren't in the log at all. Both lasers are shared: a Double did
// 19.8k to a lone tank (dead) but 2-4k each split eight ways, so the party always stacks in the line right behind the tank,
// which is safe whichever comes (wiki: "everyone else stacks right behind it").
class Attachment(BossModule module) : Components.CastCounterMulti(module, [AID.SingleBuster, AID.DoubleBuster, AID.RocketDrill])
{
    private static readonly AOEShapeRect _double = new(72.3f, 8f);
    private const float StackHalfWidth = 2.5f;
    private Actor? _tank;
    private DateTime _activation;

    private WDir Dir(Actor tank) => (tank.Position - Module.PrimaryActor.Position).Normalized();

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (caster != Module.PrimaryActor)
            return;
        if (spell.Action.ID == (uint)AID.Attachment)
        {
            _tank = WorldState.Actors.Find(caster.TargetID);
            _activation = WorldState.FutureTime(6.1f);
        }
        else if (spell.Action.ID is (uint)AID.SingleBuster or (uint)AID.DoubleBuster or (uint)AID.RocketDrill)
        {
            _tank = null;
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_tank is not { } tank)
            return;
        if (actor == tank)
            hints.Add("Laser on you: face him away from the party, they stack behind you", false);
        else
            hints.Add("Stack behind the tank in the laser line!", !actor.Position.InRect(tank.Position, Dir(tank), 8f, 1f, StackHalfWidth));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_tank is not { } tank)
            return;
        hints.AddPredictedDamage(Raid.WithSlot().Mask(), _activation, AIHints.PredictedDamageType.Shared);
        if (actor != tank)
            hints.AddForbiddenZone(ShapeDistance.InvertedRect(tank.Position, Dir(tank), 7f, 0.5f, StackHalfWidth), _activation);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_tank is { } tank && pc != tank)
            Arena.ZoneRect(tank.Position, Dir(tank), 7f, 0.5f, StackHalfWidth, ArenaColor.SafeFromAOE);
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        if (_tank is { } tank)
            _double.Outline(Arena, Module.PrimaryActor.Position, Angle.FromDirection(Dir(tank)));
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
