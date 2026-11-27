namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.Paeonia;

public enum OID : uint
{
    Paeonia = 0x48AE, // R1.8
    PaeoniaSeedling = 0x48AF, // R0.84

    VaultOnion = 0x48B9, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    VaultEggplant = 0x48BA, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    VaultGarlic = 0x48BB, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    VaultTomato = 0x48BC, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    VaultQueen = 0x48BD, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // Paeonia/PaeoniaSeedling->player, no cast, single-target
    Teleport = 43790, // Paeonia->location, no cast, single-target
    Visual = 43601, // Paeonia->self, no cast, single-target

    HypnotizeVisual = 43700, // Paeonia->self, 3.0s cast, single-target
    Hypnotize1 = 43701, // Helper->self, 5.0s cast, range 50 circle, gaze
    Hypnotize2 = 43702, // Helper->self, 8.0s cast, range 50 circle

    LightningBoltVisual = 43703, // Paeonia->self, 2.8+0,2s cast, single-target
    LightningBolt = 43704, // Helper->location, 3.0s cast, range 6 circle

    LightningStorm = 43714, // Helper->player, 5.0s cast, range 6 circle, spread

    LightningCrossingVisual = 43705, // Paeonia->self, 4.8+0,2s cast, single-target
    LightningCrossing1 = 43706, // Helper->self, 5.0s cast, range 40 45-degree cone
    LightningCrossing2 = 43707, // Helper->self, 7.0s cast, range 40 45-degree cone

    Mandrastorm = 43715, // Paeonia->self, 5.0s cast, range 60 circle, raidwide
    Ram = 43716, // Paeonia->player, 5.0s cast, single-target, tankbuster
    SaibaiMandragora = 43717, // Paeonia->self, 3.0s cast, single-target

    EpicenterShockVisual = 43708, // Paeonia->self, 4.8+0,2s cast, single-target
    EpicenterShock1 = 43710, // Helper->self, 5.0s cast, range 10 circle
    LevinrootRing2 = 43712, // Helper->self, 7.0s cast, range 10-30 donut
    LevinrootRingVisual = 43711, // Paeonia->self, 4.8+0,2s cast, single-target
    LevinrootRing1 = 43713, // Helper->self, 5.0s cast, range 10-30 donut
    EpicenterShock2 = 43709, // Helper->self, 7.0s cast, range 10 circle

    TearyTwirl = 32301, // VaultOnion->self, 3.5s cast, range 7 circle
    PluckAndPrune = 32302, // VaultEggplant->self, 3.5s cast, range 7 circle
    PungentPirouette = 32303, // VaultGarlic->self, 3.5s cast, range 7 circle
    HeirloomScream = 32304, // VaultTomato->self, 3.5s cast, range 7 circle
    Pollen = 32305, // VaultQueen->self, 3.5s cast, range 7 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class Hypnotize1(BossModule module) : Components.CastGaze(module, AID.Hypnotize1);
class Hypnotize2(BossModule module) : Components.CastGaze(module, AID.Hypnotize2);
class LightningStorm(BossModule module) : Components.SpreadFromCastTargets(module, AID.LightningStorm, 6f);
class LightningCrossing(BossModule module) : Components.GroupedAOEs(module, [AID.LightningCrossing1, AID.LightningCrossing2], new AOEShapeCone(40f, 22.5f.Degrees()), 4);
class Mandrastorm(BossModule module) : Components.RaidwideCast(module, AID.Mandrastorm);
class LightningBolt(BossModule module) : Components.StandardAOEs(module, AID.LightningBolt, 6f);
class Ram(BossModule module) : Components.SingleTargetCast(module, AID.Ram);

class EpicenterShock(BossModule module) : Components.ConcentricAOEs(module, _shapes)
{
    private static readonly AOEShape[] _shapes = [new AOEShapeCircle(10f), new AOEShapeDonut(10f, 30f)];

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.EpicenterShock1)
        {
            AddSequence(spell.LocXZ, Module.CastFinishAt(spell));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (Sequences.Count != 0)
        {
            var order = spell.Action.ID switch
            {
                (uint)AID.EpicenterShock1 => 0,
                (uint)AID.LevinrootRing2 => 1,
                _ => -1
            };
            AdvanceSequence(order, spell.LocXZ, WorldState.FutureTime(2f));
        }
    }
}

class LevinrootRing(BossModule module) : Components.ConcentricAOEs(module, _shapes)
{
    private static readonly AOEShape[] _shapes = [new AOEShapeDonut(10f, 30f), new AOEShapeCircle(10f)];

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.LevinrootRing1)
        {
            AddSequence(spell.LocXZ, Module.CastFinishAt(spell));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (Sequences.Count != 0)
        {
            var order = spell.Action.ID switch
            {
                (uint)AID.LevinrootRing1 => 0,
                (uint)AID.EpicenterShock2 => 1,
                _ => -1
            };
            AdvanceSequence(order, spell.LocXZ, WorldState.FutureTime(2f));
        }
    }
}

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));

class PaeoniaStates : StateMachineBuilder
{
    public PaeoniaStates(Paeonia module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<LightningCrossing>()
            .ActivateOnEnter<Hypnotize1>()
            .ActivateOnEnter<Hypnotize2>()
            .ActivateOnEnter<LightningStorm>()
            .ActivateOnEnter<Mandrastorm>()
            .ActivateOnEnter<Ram>()
            .ActivateOnEnter<EpicenterShock>()
            .ActivateOnEnter<LevinrootRing>()
            .ActivateOnEnter<LightningBolt>()
            .ActivateOnEnter<MandragoraAOEs>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.Paeonia, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14005, Incomplete = true)]
public class Paeonia(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
