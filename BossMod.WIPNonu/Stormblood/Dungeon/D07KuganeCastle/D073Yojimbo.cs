namespace BossMod.Stormblood.Dungeon.D07KuganeCastle.D073Yojimbo;

public enum OID : uint
{
    Boss = 0x1A78, // R1.800, x1
    Daigoro = 0x18D6, // R0.500, x29
    Daigoro1 = 0x1A79, // R2.500, x2
    Kageyama = 0x1A8F, // R0.600, x3
    DragonsHead = 0x1A90, // R1.500, x4
    Inoshikacho = 0x1A91, // R0.600, x12
}

public enum AID : uint
{
    AutoAttack = 870, // Boss->player, no cast, single-target
    Wakizashi = 7841, // Boss->player, no cast, single-target
    IaiGiri = 7842, // Boss->self, 3.0s cast, range 6+R circle
    MettaGiri = 7843, // Boss->self, 3.0s cast, range 80 circle
    Zanmato = 7844, // Daigoro->self, no cast, range 80 circle
    Inoshikacho = 7845, // Boss->self, 3.0s cast, single-target
    DragonsLair = 7846, // Boss->self, 3.0s cast, single-target
    ZeniMasshigura = 7847, // Daigoro1->location, 3.0s cast, width 4 rect charge
    ZeniMasshigura1 = 7848, // Daigoro1->location, no cast, width 4 rect charge
    ZeniMasshigura2 = 7849, // Daigoro->location, 3.5s cast, width 4 rect charge
    Fragility = 7850, // Inoshikacho->self, 3.0s cast, range 8 circle
    Dragonfire = 7851, // DragonsHead->self, 3.0s cast, range 40+R width 4 rect
    Gratuity = 7854, // Kageyama->self, no cast, single-target
    Zanmato1 = 8306, // Boss->location, no cast, single-target
    Ability9495 = 9495, // Kageyama->self, no cast, single-target
}

class IaiGiri(BossModule module) : Components.StandardAOEs(module, AID.IaiGiri, 7.8f);
class MettaGiri(BossModule module) : Components.RaidwideCast(module, AID.MettaGiri);
class ZeniMasshigura(BossModule module) : Components.ChargeAOEs(module, AID.ZeniMasshigura, 2);
class ZeniMasshigura2(BossModule module) : Components.ChargeAOEs(module, AID.ZeniMasshigura2, 2);
class Fragility(BossModule module) : Components.StandardAOEs(module, AID.Fragility, 8);
class Dragonfire(BossModule module) : Components.StandardAOEs(module, AID.Dragonfire, new AOEShapeRect(41.5f, 2));

class DragonsHeadAdds(BossModule module) : Components.Adds(module, (uint)OID.DragonsHead);

class D073YojimboStates : StateMachineBuilder
{
    public D073YojimboStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DragonsHeadAdds>()
            .ActivateOnEnter<IaiGiri>()
            .ActivateOnEnter<MettaGiri>()
            .ActivateOnEnter<ZeniMasshigura>()
            .ActivateOnEnter<ZeniMasshigura2>()
            .ActivateOnEnter<Fragility>()
            .ActivateOnEnter<Dragonfire>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 262, NameID = 6089, Incomplete = true)]
public class D073Yojimbo(ModuleInit init) : BossModule(init, new(280.0f, 363.5f), new ArenaBoundsCircle(19)); // TODO: arena from where players stood, not traced
