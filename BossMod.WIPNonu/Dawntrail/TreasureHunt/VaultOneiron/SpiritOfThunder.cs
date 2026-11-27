namespace BossMod.Dawntrail.TreasureHunt.VaultOneiron.SpiritOfThunder;

public enum OID : uint
{
    SpiritOfThunder = 0x48B5, // R3.5
    PortalOfLevin = 0x48B6, // R1.0

    VaultOnion = 0x48B9, // R0.84, icon 1, needs to be killed in order from 1 to 5 for maximum rewards
    VaultEggplant = 0x48BA, // R0.84, icon 2, needs to be killed in order from 1 to 5 for maximum rewards
    VaultGarlic = 0x48BB, // R0.84, icon 3, needs to be killed in order from 1 to 5 for maximum rewards
    VaultTomato = 0x48BC, // R0.84, icon 4, needs to be killed in order from 1 to 5 for maximum rewards
    VaultQueen = 0x48BD, // R0.84, icon 5, needs to be killed in order from 1 to 5 for maximum rewards
    GoldyCat = 0x48B7, // R1.87
    Vaultkeeper = 0x48B8, // R2.0
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack1 = 872, // SpiritOfThunder->player, no cast, single-target

    ElectrayVisual = 43772, // SpiritOfThunder->self, 5.0s cast, single-target
    Electray1 = 43773, // Helper->self, 5.0s cast, range 20 width 10 rect
    Electray2 = 43774, // Helper->self, 8.0s cast, range 20 width 10 rect

    TidalThunderVisual = 43775, // SpiritOfThunder->self, 2.3+0,7s cast, single-target
    TidalThunder = 43776, // Helper->player, 3.0s cast, range 30 30-degree 

    HighVoltageElectrayStart = 43601, // SpiritOfThunder->self, no cast, single-target
    HighVoltageElectrayVisual = 43777, // SpiritOfThunder->self, 5.0s cast, single-target
    HighVoltageElectray1 = 43778, // Helper->self, 5.0s cast, range 20 width 20 rect
    HighVoltageElectray2 = 43779, // Helper->self, 6.0s cast, range 20 width 20 rect
    HighVoltageElectray3 = 43780, // Helper->self, 7.0s cast, range 20 width 20 rect
    HighVoltageElectray4 = 43781, // Helper->self, 8.0s cast, range 20 width 20 rect

    ArcaneRevelation = 43787, // SpiritOfThunder->self, 3.0s cast, single-target
    PowerLine = 43788, // PortalOfLevin->self, 1.0s cast, range 40 width 10 rect
    ElectrowaveVisual = 43785, // SpiritOfThunder->self, 5.0s cast, single-target
    Electrowave = 43786, // Helper->self, 5.0s cast, range 40 circle
    ElectricVortex = 43782, // Helper->player, 5.0s cast, range 5 circle
    HypercondensedThunderVisual = 43783, // SpiritOfThunder->self, 4.3+0,7s cast, single-target
    HypercondensedThunder = 43784, // Helper->player, 5.0s cast, range 6 circle, spread

    AutoAttack2 = 871, // Vaultkeeper->player, no cast, single-target
    Thunderlance = 43727, // Vaultkeeper->self, 3.5s cast, range 20 width 3 rect
    LanceSwing = 43726, // Vaultkeeper->self, 4.0s cast, range 8 circle
    TearyTwirl = 32301, // VaultOnion->self, 3.5s cast, range 7 circle
    PluckAndPrune = 32302, // VaultEggplant->self, 3.5s cast, range 7 circle
    PungentPirouette = 32303, // VaultGarlic->self, 3.5s cast, range 7 circle
    HeirloomScream = 32304, // VaultTomato->self, 3.5s cast, range 7 circle
    Pollen = 32305, // VaultQueen->self, 3.5s cast, range 7 circle
    Telega = 9630 // BonusAdds->self, no cast, single-target, bonus adds disappear
}

class Electray(BossModule module) : Components.GroupedAOEs(module, [AID.Electray1, AID.Electray2], new AOEShapeRect(20f, 5f), 4);
class TidalThunder(BossModule module) : Components.StandardAOEs(module, AID.TidalThunder, new AOEShapeCone(30f, 15f.Degrees()));
class Electrowave(BossModule module) : Components.RaidwideCast(module, AID.Electrowave);
class ElectricVortex(BossModule module) : Components.SpreadFromCastTargets(module, AID.ElectricVortex, 5f);
class HypercondensedThunder(BossModule module) : Components.BaitAwayCast(module, AID.HypercondensedThunder, new AOEShapeCircle(6f), true);

// TODO: HighVoltageElectray (BMR GroupedAOEs) not ported

class PowerLine(BossModule module) : Components.GenericAOEs(module)
{
    private readonly List<AOEInstance> _aoes = [];
    private readonly AOEShapeRect rect = new(40f, 5f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes;

    public override void OnActorCreated(Actor actor)
    {
        if (actor.OID == (uint)OID.PortalOfLevin)
        {
            _aoes.Add(new(rect, actor.Position, actor.Rotation, WorldState.FutureTime(7.7f)));
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.PowerLine)
        {
            _aoes.Clear();
        }
    }
}

class MandragoraAOEs(BossModule module) : Components.GroupedAOEs(module, [AID.PluckAndPrune, AID.TearyTwirl,
AID.HeirloomScream, AID.PungentPirouette, AID.Pollen], new AOEShapeCircle(7f));
class Thunderlance(BossModule module) : Components.StandardAOEs(module, AID.Thunderlance, new AOEShapeRect(20f, 1.5f));
class LanceSwing(BossModule module) : Components.StandardAOEs(module, AID.LanceSwing, 8f);

class SpiritOfThunderStates : StateMachineBuilder
{
    public SpiritOfThunderStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HypercondensedThunder>()
            .ActivateOnEnter<Electray>()
            .ActivateOnEnter<TidalThunder>()
            .ActivateOnEnter<PowerLine>()
            .ActivateOnEnter<Electrowave>()
            .ActivateOnEnter<ElectricVortex>()
            .ActivateOnEnter<MandragoraAOEs>()
            .ActivateOnEnter<Thunderlance>()
            .ActivateOnEnter<LanceSwing>();
        // TODO: BMR kept the module until every listed enemy died (AllDeadOrDestroyed)
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.SpiritOfThunder, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 1060, NameID = 14012, Incomplete = true)]
public class SpiritOfThunder(ModuleInit init) : SharedBoundsBoss(init)
{
    private static readonly uint[] bonusAdds = [(uint)OID.VaultOnion, (uint)OID.VaultTomato, (uint)OID.VaultGarlic, (uint)OID.VaultEggplant, (uint)OID.VaultQueen, (uint)OID.Vaultkeeper, (uint)OID.GoldyCat];
    public static readonly uint[] All = [(uint)OID.SpiritOfThunder, .. bonusAdds];

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        foreach (var oid in bonusAdds)
            Arena.Actors(Enemies(oid), ArenaColor.Vulnerable);
    }

    protected override void CalculateModuleAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var count = hints.PotentialTargets.Count;
        for (var i = 0; i < count; ++i)
        {
            var e = hints.PotentialTargets[i];
            e.Priority = e.Actor.OID switch
            {
                (uint)OID.VaultOnion => 6,
                (uint)OID.VaultEggplant => 5,
                (uint)OID.VaultGarlic => 4,
                (uint)OID.VaultTomato => 3,
                (uint)OID.VaultQueen or (uint)OID.GoldyCat => 2,
                (uint)OID.Vaultkeeper => 1,
                _ => 0
            };
        }
    }
}
