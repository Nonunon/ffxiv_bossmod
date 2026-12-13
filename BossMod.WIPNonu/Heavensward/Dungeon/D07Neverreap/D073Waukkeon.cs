namespace BossMod.Heavensward.Dungeon.D07Neverreap.D073Waukkeon;

public enum OID : uint
{
    Boss = 0xF83, // R4.375, x1
    Helper = 0x19A, // R0.500, x38
    DivineWind = 0xF84, // R1.000, x8
    DivineMist = 0xF85, // R0.800, x3
    DivineGale = 0x10DB, // R0.800, x6
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    Water = 971, // DivineMist->player, 1.0s cast, single-target
    StrongWind = 4113, // Helper->self, no cast, range 4 ???
    DeepDepression = 4114, // Boss->self, no cast, single-target
    VacuumWave = 4115, // Helper->self, no cast, range 5 circle
    Turbine = 4116, // Boss->self, 5.0s cast, range 40 circle
    FinRays = 4117, // Boss->self, no cast, range 9+R ?-degree cone
    Ability74Degrees = 4118, // Boss->player, no cast, single-target
    Overflow = 4119, // Boss->self, no cast, range 40 circle
    Aero = 5094, // DivineGale->player, 1.0s cast, single-target
}

public enum IconID : uint
{
    Icon1 = 1, // player
}

class Water(BossModule module) : Components.SingleTargetCast(module, AID.Water);
class Turbine(BossModule module) : Components.RaidwideCast(module, AID.Turbine);
class Aero(BossModule module) : Components.SingleTargetCast(module, AID.Aero);

class Ability74Degrees(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeRect(25, 3), (uint)IconID.Icon1, AID.Ability74Degrees, 4.4f);
// after Deep Depression he rushes around until Turbine, Vacuum Wave going off 1-2y from him the whole time
class VacuumWave(BossModule module) : Components.GenericAOEs(module, AID.VacuumWave)
{
    private bool _active;
    private static readonly AOEShapeCircle _shape = new(7);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_active)
            yield return new(_shape, Module.PrimaryActor.Position, default, WorldState.FutureTime(1));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID == AID.DeepDepression)
            _active = true;
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.Turbine)
            _active = false;
    }
}

class DivineWind(BossModule module) : Components.Voidzone(module, 6, OID.DivineWind, moveHintLength: 2);

class DivineMistAdds(BossModule module) : Components.Adds(module, (uint)OID.DivineMist, 2);
class DivineGaleAdds(BossModule module) : Components.Adds(module, (uint)OID.DivineGale, 1);

class D073WaukkeonStates : StateMachineBuilder
{
    public D073WaukkeonStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<DivineMistAdds>()
            .ActivateOnEnter<DivineGaleAdds>()
            .ActivateOnEnter<Water>()
            .ActivateOnEnter<Turbine>()
            .ActivateOnEnter<Aero>()
            .ActivateOnEnter<Ability74Degrees>()
            .ActivateOnEnter<DivineWind>()
            .ActivateOnEnter<VacuumWave>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 33, NameID = 3740, Incomplete = true)]
public class D073Waukkeon(ModuleInit init) : BossModule(init, new(171.7f, -342.9f), new ArenaBoundsCircle(18)); // TODO: arena from where players stood, not traced
