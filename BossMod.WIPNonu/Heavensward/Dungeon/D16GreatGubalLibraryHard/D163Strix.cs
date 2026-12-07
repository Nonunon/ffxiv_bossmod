namespace BossMod.Heavensward.Dungeon.D16GreatGubalLibraryHard.D163Strix;

public enum OID : uint
{
    Boss = 0x176E,
    BehemothWard = 0x176F,
    Meteor = 0x1770,
    Helper = 0x1B2,
    LevitationCircle = 0x1E9582,
    WaterCircle = 0x1EA1D4,
    GravityCircle = 0x1EA1E2
}

public enum AID : uint
{
    AutoAttack = 872,
    CheckOut = 6478,
    Levitation = 6479,
    Gravity = 6480,
    Darkness = 6484,
    DarknessII = 6485,
    Quakes = 6486,
    TornadosVisual = 6487,
    Tornados = 6488,
    Imps = 6489,
    ThunderIIIVisual = 6490,
    ThunderIII = 6491,
    EclipticMeteor = 6492,
    EclipticMeteorVisual = 6493,
    MeteorImpact = 6494,
    Comet = 6505
}

public enum SID : uint
{
    Levitation = 12,
    Leaden = 67,
    LightningResistanceDownII = 1026,
    Imp = 1134
}

public enum IconID : uint
{
    ThunderIII = 24
}

class DarknessII(BossModule module) : Components.RaidwideCast(module, AID.DarknessII);
class Imps(BossModule module) : Components.CastHint(module, AID.Imps, "Turns players into imps");
class ThunderIII(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.ThunderIII, AID.ThunderIII, 3f, 7f);
class LevitationDrop(BossModule module) : Components.StandardAOEs(module, AID.Levitation, 6f);
class GravityDrop(BossModule module) : Components.StandardAOEs(module, AID.Gravity, 5f);
class MeteorImpact(BossModule module) : Components.ProximityAOEs(module, AID.MeteorImpact, 15f);
class Comet(BossModule module) : Components.StandardAOEs(module, AID.Comet, 4f);

// TODO: PropertyCircles (BMR BossComponent) not ported

// TODO: Quakes (BMR PropertyCircles) not ported
// TODO: Tornados (BMR PropertyCircles) not ported

// TODO: WaterCircles (BMR BossComponent) not ported

// TODO: TornadosSpread (BMR GenericStackSpread) not ported

// TODO: EclipticMeteor (BMR GenericLineOfSightAOE) not ported

class D163StrixStates : StateMachineBuilder
{
    public D163StrixStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DarknessII>()
            .ActivateOnEnter<Imps>()
            .ActivateOnEnter<ThunderIII>()
            .ActivateOnEnter<LevitationDrop>()
            .ActivateOnEnter<GravityDrop>()
            .ActivateOnEnter<MeteorImpact>()
            .ActivateOnEnter<Comet>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 196, NameID = 5219, Incomplete = true)]
public class D163Strix(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos ArenaCenter = new(364, -154);
    private static readonly ArenaBoundsCustom arena = new(25.2f, new PolygonClipper().Union(new(CurveApprox.Circle(24.5f, 1 / 90f)),
        new(new WPos[] { new(338.9f, -158.9f), new(342.1f, -158.9f), new(342.1f, -149.1f), new(338.9f, -149.1f) }.Select(p => p - ArenaCenter))));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.Meteor), ArenaColor.Object, true);
    }
}
