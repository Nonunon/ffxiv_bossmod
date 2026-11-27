namespace BossMod.Shadowbringers.TreasureHunt.ShiftingOubliettesOfLyheGhiah.DaenOseTheAvariciousTyphon;

public enum OID : uint
{
    DaenOseTheAvariciousTyphon = 0x301A, // R0.75-4.5
    WrigglingMenace = 0x3024, // R1.8
    LingeringSnort = 0x301B, // R0.8
    DaenOseTheAvaricious1 = 0x3082, // R1.0, TODO: rotation ccw?
    DaenOseTheAvaricious2 = 0x3051, // R1.0, TODO: rotation helper?
    DaenOseTheAvaricious3 = 0x3050, // R1.0, TODO: rotation cw?
    SecretQueen = 0x3021, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    SecretGarlic = 0x301F, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    SecretTomato = 0x3020, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    SecretOnion = 0x301D, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    SecretEgg = 0x301E, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack1 = 870, // DaenOseTheAvariciousTyphon/WrigglingMenace->player, no cast, single-target
    AutoAttack2 = 872, // BonusAdds->player, no cast, single-target
    ChangeVisual1 = 21742, // Helper->self, no cast, single-target
    ChangeVisual2 = 21783, // DaenOseTheAvariciousTyphon->self, 6.0s cast, single-target, boss morphs into Typhon

    AChoo = 21689, // DaenOseTheAvariciousTyphon->self, 3.0s cast, range 12 90-degree cone

    UnpleasantBreezeVisual = 21696, // DaenOseTheAvariciousTyphon->self, 3.0s cast, single-target
    UnpleasantBreeze = 21697, // Helper->location, 3.0s cast, range 6 circle
    StoutSnort = 21687, // DaenOseTheAvariciousTyphon->self, 4.0s cast, range 40 circle, raidwide

    VisualLingeringSnort = 21694, // DaenOseTheAvariciousTyphon->self, 3.0s cast, single-target
    LingeringSnort = 21695, // Helper->self, 6.5s cast, range 50 circle, damage fall off aoe
    SnortsaultKB = 21690, // DaenOseTheAvariciousTyphon->self, 6.5s cast, range 40 circle, knockback 20, away from source
    SnortsaultCircle = 21782, // DaenOseTheAvariciousTyphon->self, no cast, range 5 circle
    SnortsaultCone = 21781, // Helper->self, no cast, range 20 45-degree cone
    SnortAssaultEnd = 21691, // DaenOseTheAvariciousTyphon->self, no cast, range 40 circle

    FellSwipe = 21771, // WrigglingMenace->self, 3.0s cast, range 8 120-degree cone
    WindShot = 21772, // LingeringSnort->self, 3.0s cast, range 40 width 6 rect
    Fireball = 21688, // Boss->players, 5.0s cast, range 6 circle, stack

    Pollen = 6452, // SecretQueen->self, 3.5s cast, range 6+R circle
    TearyTwirl = 6448, // SecretOnion->self, 3.5s cast, range 6+R circle
    HeirloomScream = 6451, // SecretTomato->self, 3.5s cast, range 6+R circle
    PluckAndPrune = 6449, // SecretEgg->self, 3.5s cast, range 6+R circle
    PungentPirouette = 6450, // SecretGarlic->self, 3.5s cast, range 6+R circle
    Telega = 9630 // Mandragoras->self, no cast, single-target, bonus adds disappear
}

class AChoo(BossModule module) : Components.StandardAOEs(module, AID.AChoo, new AOEShapeCone(12f, 45f.Degrees()));
class FellSwipe(BossModule module) : Components.StandardAOEs(module, AID.FellSwipe, new AOEShapeCone(8f, 60f.Degrees()));
class WindShot(BossModule module) : Components.StandardAOEs(module, AID.WindShot, new AOEShapeRect(40f, 3f));
class LingeringSnort(BossModule module) : Components.StandardAOEs(module, AID.LingeringSnort, 20f);
class UnpleasantBreeze(BossModule module) : Components.StandardAOEs(module, AID.UnpleasantBreeze, 6f);
class Fireball(BossModule module) : Components.StackWithCastTargets(module, AID.Fireball, 6f, 8, 8);

class SnortsaultKB(BossModule module) : Components.KnockbackFromCastTarget(module, AID.SnortsaultKB, 20f, stopAtWall: true);
// TODO: SnortsaultCircle (BMR GenericAOEs) not ported

// TODO: Snortsault (BMR GenericRotatingAOE) not ported

// TODO: MandragoraAOEs (BMR GroupedAOEs) not ported

class DaenOseTheAvariciousTyphonStates : StateMachineBuilder
{
    public DaenOseTheAvariciousTyphonStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<AChoo>()
            .ActivateOnEnter<FellSwipe>()
            .ActivateOnEnter<WindShot>()
            .ActivateOnEnter<UnpleasantBreeze>()
            .ActivateOnEnter<Fireball>()
            .ActivateOnEnter<LingeringSnort>()
            .ActivateOnEnter<SnortsaultKB>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.DaenOseTheAvariciousTyphon, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 745, NameID = 9808, Incomplete = true)]
public class DaenOseTheAvariciousTyphon(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
