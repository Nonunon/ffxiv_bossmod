namespace BossMod.Heavensward.Dungeon.D10PharosSiriusHard.D101GhrahLuminary;

public enum OID : uint
{
    Boss = 0x143C,
    CorruptionTargeting = 0x143A,
    CorruptionTransformed = 0x143B,
    CorruptionSpider = 0x143D,
    CorruptionRaptor = 0x143E,
    SiriusScreamer = 0x1440,
    Spider = 0x143F,
    Helper = 0xD25,
    PoisonPuddle = 0x1E9E17
}

public enum AID : uint
{
    AutoAttack = 870,

    VorpalBlade = 5307,
    VorpalBladeAdd = 5312,
    LuminousLancetVisual = 5308,
    LuminousLancet = 5309,
    DamnationDive = 5310,
    Targeting = 5305,
    AethericMimicry = 5306,
    LuminousLaceration = 5311
}

public enum SID : uint
{
    Prey = 958,
    VulnerabilityUp = 714
}

public enum TetherID : uint
{
    Corruption = 16,
    Targeting = 45
}

class VorpalBlade(BossModule module) : Components.Cleave(module, AID.VorpalBlade, new AOEShapeCone(8.3f, 60f.Degrees()));
class VorpalBladeAdd(BossModule module) : Components.StandardAOEs(module, AID.VorpalBladeAdd, new AOEShapeCone(7f, 60f.Degrees()));
class LuminousLancet(BossModule module) : Components.StandardAOEs(module, AID.LuminousLancet, 6f);
class DamnationDive(BossModule module) : Components.StandardAOEs(module, AID.DamnationDive, new AOEShapeRect(7f, 2f));
class CorruptionTransformed(BossModule module) : Components.Adds(module, (uint)OID.CorruptionTransformed, 3);
class CorruptionAdds(BossModule module) : Components.AddsMulti(module, [(uint)OID.CorruptionSpider, (uint)OID.CorruptionRaptor], 2);

// TODO: PoisonPuddle (BMR Voidzone) not ported

// TODO: Prey (BMR BossComponent) not ported

class D101GhrahLuminaryStates : StateMachineBuilder
{
    public D101GhrahLuminaryStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<VorpalBlade>()
            .ActivateOnEnter<VorpalBladeAdd>()
            .ActivateOnEnter<LuminousLancet>()
            .ActivateOnEnter<DamnationDive>()
            .ActivateOnEnter<CorruptionTransformed>()
            .ActivateOnEnter<CorruptionAdds>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 40, NameID = 4567, Incomplete = true)]
public class D101GhrahLuminary(ModuleInit init) : BossModule(init, default, arena)
{
    private static readonly ArenaBoundsCustom arena = new(21.32f, new PolygonClipper().Difference(new(CurveApprox.Circle(21.32f, 1 / 90f)),
        new((WDir[])[new(19.74f, -7.25f), new(21.74f, -7.25f), new(21.74f, 7.25f), new(19.74f, 7.25f)])));
}
