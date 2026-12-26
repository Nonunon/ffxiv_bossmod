namespace BossMod.Stormblood.Dungeon.D12SwallowsCompass.D121Otengu;

public enum OID : uint
{
    Boss = 0x21D6, // R2.700, x1
    TenguEmber = 0x21D7 // R1.000, x0 (spawn during fight)
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    MightOfTheTengu = 11156, // Boss->player, 3.5s cast, single-target
    CloutOfTheTengu = 11157, // Boss->self, 3.0s cast, range 40+R circle
    YamaKagura = 11158, // Boss->self, 3.0s cast, range 60+R width 6 rect
    WileOfTheTengu = 11159, // Boss->self, 3.0s cast, range 40+R circle, gaze
    FlamesOfHate = 11160, // TenguEmber->self, 6.0s cast, range 6 circle
    Conflagrate = 11161 // TenguEmber->player, no cast, single-target, touching an ember
}

class MightOfTheTengu(BossModule module) : Components.SingleTargetCast(module, AID.MightOfTheTengu);
class CloutOfTheTengu(BossModule module) : Components.RaidwideCast(module, AID.CloutOfTheTengu);
class YamaKagura(BossModule module) : Components.StandardAOEs(module, AID.YamaKagura, new AOEShapeRect(62.7f, 3));
class WileOfTheTengu(BossModule module) : Components.CastGaze(module, AID.WileOfTheTengu);
class FlamesOfHate(BossModule module) : Components.StandardAOEs(module, AID.FlamesOfHate, 6);
class TenguEmber(BossModule module) : Components.Voidzone(module, 1.5f, OID.TenguEmber, a => a.IsDead || a.CastInfo != null, moveHintLength: 2);

class D121OtenguStates : StateMachineBuilder
{
    public D121OtenguStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<MightOfTheTengu>()
            .ActivateOnEnter<CloutOfTheTengu>()
            .ActivateOnEnter<YamaKagura>()
            .ActivateOnEnter<WileOfTheTengu>()
            .ActivateOnEnter<FlamesOfHate>()
            .ActivateOnEnter<TenguEmber>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 536, NameID = 7200, Incomplete = true)]
public class D121Otengu(ModuleInit init) : BossModule(init, new(-240, 0), new ArenaBoundsCircle(19.5f));
