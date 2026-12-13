namespace BossMod.Heavensward.Dungeon.D07Neverreap.D072CanuVanu;

public enum OID : uint
{
    Boss = 0xF82, // R1.600, x1
    Helper = 0x19A, // R0.500, x38
    CanuVanusTotem = 0xEC8, // R1.000, x2
    CloudAltar = 0x1E988E, // R2.000, x3, EventObj type
    VanuTotem = 0x1E997D, // R0.500, x2, EventObj type
    VanuTotem1 = 0x1E997E, // R0.500, x3, EventObj type
    VanuTotem2 = 0x1E997F, // R0.500, x2, EventObj type
    VanuTotem3 = 0x1E9980, // R0.500, x1, EventObj type
    VanuTotem4 = 0x1E9981, // R0.500, x1, EventObj type
    VanuTotem5 = 0x1E9982, // R0.500, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    SacredTotem = 4108, // Boss->self, 5.0s cast, single-target
    SacredTotem1 = 4109, // Helper->location, no cast, range 1 circle
    TotemChant = 4110, // Boss->location, 12.0s cast, range 12 circle
    VanuStripe = 4111, // Boss->self, 2.0s cast, range 9+R 90-degree cone
    Morrowcloud = 4112, // Boss->player, 2.0s cast, single-target
}

public enum IconID : uint
{
    Icon23 = 23, // player
}

class TotemChant(BossModule module) : Components.StandardAOEs(module, AID.TotemChant, 12);
class VanuStripe(BossModule module) : Components.StandardAOEs(module, AID.VanuStripe, new AOEShapeCone(10.6f, 45.Degrees()));
class Morrowcloud(BossModule module) : Components.SingleTargetCast(module, AID.Morrowcloud);
class CanuVanusTotem(BossModule module) : Components.Adds(module, (uint)OID.CanuVanusTotem, 1);

// the totems drop on locations, so the stock clear-by-target never fires
class SacredTotem1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon23, AID.SacredTotem1, 1, 5.1f)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == SpreadAction)
            Spreads.Clear();
    }
}

class D072CanuVanuStates : StateMachineBuilder
{
    public D072CanuVanuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<SacredTotem1Spread>()
            .ActivateOnEnter<TotemChant>()
            .ActivateOnEnter<VanuStripe>()
            .ActivateOnEnter<Morrowcloud>()
            .ActivateOnEnter<CanuVanusTotem>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 33, NameID = 3734, Incomplete = true)]
public class D072CanuVanu(ModuleInit init) : BossModule(init, new(173.0f, -8.7f), new ArenaBoundsCircle(19)); // TODO: arena from where players stood, not traced
