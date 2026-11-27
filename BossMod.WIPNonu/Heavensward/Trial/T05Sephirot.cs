namespace BossMod.Heavensward.Trial.T05Sephirot;

public enum OID : uint
{
    Boss = 0x15B3, // R4.500, x1
    SephirotP3 = 0x15B4, // R15.000, x1
    Cochma = 0x15B5, // R2.550, x2
    Binah = 0x15B6, // R1.275, x9
    StormOfWords = 0x15B7, // R1.000, x1
    CoronalWind = 0x15B8, // R1.000, x1
    Helper = 0x15B9, // R0.500, x25, Helper type
}

public enum AID : uint
{
    AutoAttack = 872, // Boss/Cochma/Binah->player, no cast, single-target
    Ratzon = 5482, // Boss->self, no cast, single-target
    EinSofOhr = 5488, // SephirotP3->self, no cast, single-target
    FiendishWail = 5493, // SephirotP3->self, no cast, single-target
    ChesedGevurah = 5497, // SephirotP3->self, 5.0s cast, single-target
    EarthShaker = 5500, // SephirotP3->self, no cast, single-target
    PillarOfMercy = 5503, // SephirotP3->self, no cast, single-target
    PillarOfSeverity = 5509, // SephirotP3->self, no cast, single-target
    Ability5579 = 5579, // Helper->self, 5.0s cast, range 5 circle
    TripleTrial = 5850, // Boss->self, no cast, range 14+R ?-degree cone
    Chesed = 5851, // Boss->player, 4.0s cast, single-target
    Tiferet = 5852, // Boss->self, no cast, range 80+R circle
    Ein = 5853, // Boss->self, 5.0s cast, range 45+R width 45 rect
    Ratzon1 = 5854, // Helper->player, no cast, range 5 circle
    FiendishRage = 5855, // Boss->players, no cast, range 6 circle
    EinSofOhr1 = 5856, // Helper->self, no cast, range 80+R circle
    Daat = 5857, // SephirotP3->player, 6.0s cast, range 5 circle
    Daat1 = 5858, // SephirotP3->players, no cast, range 5 circle
    FiendishWail1 = 5859, // Helper->self, 4.0s cast, range 5 circle
    LifeForce = 5861, // Helper->self, no cast, range 80 ???
    Spirit = 5862, // Helper->self, no cast, range 80 ???
    EarthShaker1 = 5863, // Helper->self, no cast, range 60+R ?-degree cone
    Yesod = 5864, // Helper->self, 3.0s cast, range 4 circle
    PillarOfMercy1 = 5865, // Helper->self, no cast, range 80 ???
    PillarOfMercy2 = 5866, // Helper->self, 4.5s cast, range 5 ???
    Malkuth = 5867, // SephirotP3->self, 6.0s cast, range 80+R circle
    Revelation = 5868, // StormOfWords->self, 15.0s cast, range 80+R circle
    Ascension = 5869, // CoronalWind->self, 6.0s cast, range 6 circle
    PillarOfSeverity1 = 5870, // Helper->self, no cast, range 90 ???
    EmptyHand = 5871, // Cochma->player, no cast, single-target
    ImpactOfHod = 5932, // Helper->self, no cast, range 90 circle
}

public enum IconID : uint
{
    Icon40 = 40, // player
    Icon62 = 62, // CoronalWind
    Icon70 = 70, // player
    Icon72 = 72, // player
}

class Ability5579(BossModule module) : Components.StandardAOEs(module, AID.Ability5579, 5);
class Chesed(BossModule module) : Components.SingleTargetCast(module, AID.Chesed);
class Ein(BossModule module) : Components.StandardAOEs(module, AID.Ein, new AOEShapeRect(49.5f, 22.5f));
class FiendishWail1(BossModule module) : Components.StandardAOEs(module, AID.FiendishWail1, 5);
class Yesod(BossModule module) : Components.StandardAOEs(module, AID.Yesod, 4);
class Malkuth(BossModule module) : Components.RaidwideCast(module, AID.Malkuth);
class Revelation(BossModule module) : Components.RaidwideCast(module, AID.Revelation);
class Ascension(BossModule module) : Components.StandardAOEs(module, AID.Ascension, 6);

class Ratzon1Spread(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Icon70, AID.Ratzon1, 5, 5.3f);
class FiendishRageStack(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Icon72, AID.FiendishRage, 6, 5.1f);
// TODO: Icon62 never seen on a player in our logs

class EarthShaker(BossModule module) : Components.GenericBaitAway(module, AID.EarthShaker1)
{
    private static readonly AOEShapeCone _shape = new(60.5f, 15.Degrees());

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Icon40 && Module.Enemies(OID.SephirotP3).FirstOrDefault() is var source && source != null)
            CurrentBaits.Add(new(source, actor, _shape, WorldState.FutureTime(4.9f)));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            ++NumCasts;
            CurrentBaits.Clear();
        }
    }
}

class T05SephirotStates : StateMachineBuilder
{
    public T05SephirotStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<EarthShaker>()
            .ActivateOnEnter<Ratzon1Spread>()
            .ActivateOnEnter<FiendishRageStack>()
            .ActivateOnEnter<Ability5579>()
            .ActivateOnEnter<Chesed>()
            .ActivateOnEnter<Ein>()
            .ActivateOnEnter<FiendishWail1>()
            .ActivateOnEnter<Yesod>()
            .ActivateOnEnter<Malkuth>()
            .ActivateOnEnter<Revelation>()
            .ActivateOnEnter<Ascension>()
            .Raw.Update = () => module.Enemies(OID.SephirotP3).Any(e => e.IsDeadOrDestroyed);
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 134, NameID = 4776, Incomplete = true)]
public class T05Sephirot(ModuleInit init) : BossModule(init, new(-0.0f, 3.0f), new ArenaBoundsCircle(15)) // TODO: arena from where players stood, not traced
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.SephirotP3), ArenaColor.Enemy);
    }
}
