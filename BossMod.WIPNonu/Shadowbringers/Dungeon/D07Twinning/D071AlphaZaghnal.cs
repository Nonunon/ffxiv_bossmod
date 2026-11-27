namespace BossMod.Shadowbringers.Dungeon.D07Twinning.D071AlphaZaghnal;

public enum OID : uint
{
    Boss = 0x27D1, // R6.0
    IronCage = 0x27D3, // R0.5, hitbox helper for cages
    BetaZaghnal = 0x27D2, // R3.75
    Voidzone = 0x1E88F5, // R0.5
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack1 = 870, // Boss->player, no cast, single-target
    AutoAttack2 = 6497, // BetaZaghnal->player, no cast, single-target

    Augurium = 15717, // Boss->self, 4.0s cast, range 12 120-degree cone
    BeastlyRoar = 15716, // Boss->self, 4.0s cast, range 50 circle
    BeastRampant = 15712, // Boss->self, no cast, single-target

    ForlornImpact1 = 15713, // Boss->self, no cast, range 50 width 6 rect
    ForlornImpact2 = 15718, // Boss->self, no cast, range 50 width 6 rect
    ForlornImpact3 = 15719, // Boss->self, no cast, range 50 width 6 rect
    ForlornImpact4 = 15720, // Boss->self, no cast, range 50 width 6 rect

    BeastPassant = 15714, // Boss->self, no cast, single-target
    Pounce = 15724, // BetaZaghnal->player, no cast, single-target

    PounceErrant1 = 15711, // Boss->players, no cast, range 10 circle
    PounceErrant2 = 15721, // Boss->player, no cast, range 10 circle
    PounceErrant3 = 15722, // Boss->player, no cast, range 10 circle
    PounceErrant4 = 16842, // Boss->player, no cast, range 10 circle

    ChargeEradicated = 15715 // Boss->player, 5.0s cast, range 8 circle
}

public enum IconID : uint
{
    Target1 = 50, // player
    Target2 = 51, // player
    Target3 = 52, // player
    Target4 = 53, // player
    PounceErrant = 90 // player
}

class BeastlyRoar(BossModule module) : Components.RaidwideCast(module, AID.BeastlyRoar);
class Augurium(BossModule module) : Components.StandardAOEs(module, AID.Augurium, new AOEShapeCone(12f, 60f.Degrees()));

// TODO: PounceErrant (BMR GenericStackSpread) not ported

class ChargeEradicated(BossModule module) : Components.StackWithCastTargets(module, AID.ChargeEradicated, 8f, 4, 4);
class ChargeEradicatedVoidzone(BossModule module) : Components.Voidzone(module, 8f, (uint)OID.Voidzone, a => a.EventState == 7);

// TODO: ForlornImpact (BMR GenericBaitAway) not ported

class D071AlphaZaghnalStates : StateMachineBuilder
{
    public D071AlphaZaghnalStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BeastlyRoar>()
            .ActivateOnEnter<Augurium>()
            .ActivateOnEnter<ChargeEradicated>()
            .ActivateOnEnter<ChargeEradicatedVoidzone>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 655, NameID = 8162, Incomplete = true)]
public class D071AlphaZaghnal(ModuleInit init) : BossModule(init, new(200f, 285f), new ArenaBoundsSquare(19.5f))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.BetaZaghnal), ArenaColor.Enemy);
    }
}
