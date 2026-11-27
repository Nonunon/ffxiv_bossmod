namespace BossMod.Shadowbringers.Dungeon.D08AkadaemiaAnyder.D081Cladoselache;

public enum OID : uint
{
    Cladoselache = 0x27AB, // R2.47
    Doliodus = 0x27AC, // R2.47
    Voidzone = 0x1E909F,
    Helper = 0x233C
}

public enum AID : uint
{
    AutoAttack = 872, // Cladoselache/Doliodus->player, no cast, single-target

    ProtolithicPuncture = 15876, // Cladoselache/Doliodus->player, 4.0s cast, single-target
    PelagicCleaver1 = 15881, // Doliodus->self, 3.5s cast, range 40 60-degree cone
    PelagicCleaver2 = 15883, // Doliodus->location, 8.0s cast, range 50 60-degree cone
    TidalGuillotine1 = 15880, // Cladoselache->self, 4.0s cast, range 13 circle
    TidalGuillotine2 = 15882, // Cladoselache->location, 8.0s cast, range 13 circle
    AquaticLance = 15877, // Cladoselache/Doliodus->player, 4.0s cast, range 8 circle, spread + voidzone
    MarineMayhem = 15878, // Doliodus/Cladoselache->self, 3.5s cast, range 40 circle
    MarineMayhemRepeat = 16241, // Cladoselache/Doliodus->self, no cast, range 40 circle
    CarcharianVerve = 15879 // Cladoselache/Doliodus->self, 2.0s cast, single-target, damage up after partner dies
}

class MarineMayhem(BossModule module) : Components.RaidwideCast(module, AID.MarineMayhem);
class ProtolithicPuncture(BossModule module) : Components.SingleTargetDelayableCast(module, AID.ProtolithicPuncture);
class PelagicCleaver1(BossModule module) : Components.StandardAOEs(module, AID.PelagicCleaver1, new AOEShapeCone(40f, 30f.Degrees()));
class PelagicCleaver2(BossModule module) : Components.StandardAOEs(module, AID.PelagicCleaver2, new AOEShapeCone(50f, 30f.Degrees()));
class TidalGuillotine(BossModule module) : Components.GroupedAOEs(module, [AID.TidalGuillotine1, AID.TidalGuillotine2], new AOEShapeCircle(13f));
class AquaticLance(BossModule module) : Components.SpreadFromCastTargets(module, AID.AquaticLance, 8f);
class AquaticLanceVoidzone(BossModule module) : Components.Voidzone(module, 8f, (uint)OID.Voidzone, a => a.EventState == 7);

class D081CladoselacheStates : StateMachineBuilder
{
    public D081CladoselacheStates(D081Cladoselache module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<MarineMayhem>()
            .ActivateOnEnter<ProtolithicPuncture>()
            .ActivateOnEnter<PelagicCleaver1>()
            .ActivateOnEnter<PelagicCleaver2>()
            .ActivateOnEnter<TidalGuillotine>()
            .ActivateOnEnter<AquaticLance>()
            .ActivateOnEnter<AquaticLanceVoidzone>()
            .Raw.Update = () => module.PrimaryActor.IsDeadOrDestroyed && (module.Doliodus?.IsDeadOrDestroyed ?? true);
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", PrimaryActorOID = (uint)OID.Cladoselache, GroupType = BossModuleInfo.GroupType.CFC, GroupID = 661, NameID = 8235, Incomplete = true)]
public class D081Cladoselache(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos ArenaCenter = new(-305f, 211.49998f);
    private static readonly ArenaBounds arena = new ArenaBoundsCircle(19.5f * MathF.Cos(MathF.PI / 60));
    public Actor? Doliodus;

    protected override void UpdateModule()
    {
        Doliodus ??= Enemies(OID.Doliodus).FirstOrDefault();
    }

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actor(Doliodus, ArenaColor.Enemy);
    }
}
