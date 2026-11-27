namespace BossMod.Stormblood.Dungeon.D08TempleOfTheFist.D081CoeurlSruti;

public enum OID : uint
{
    Boss = 0x1B53, // R4.200, x1
    Arbuda = 0x18D6, // R0.500, x45
    CoeurlSmriti = 0x1B54, // R4.200, x1
    Actor1EA34B = 0x1EA34B, // R2.000, x2, EventObj type
    Actor1EA34C = 0x1EA34C, // R2.000, x2, EventObj type
}

public enum AID : uint
{
    AutoAttack = 870, // Boss/CoeurlSmriti->player, no cast, single-target
    Pounce = 8145, // Boss/CoeurlSmriti->player, no cast, single-target
    Ability8146 = 8146, // Boss/CoeurlSmriti->location, no cast, single-target
    RadialBlaster = 8147, // Boss->self, 4.0s cast, range 11+R circle
    WideBlaster = 8148, // CoeurlSmriti->self, 4.0s cast, range 26+R 120-degree cone
    BasicInstinct = 8149, // CoeurlSmriti->self, 3.0s cast, single-target
}

class RadialBlaster(BossModule module) : Components.StandardAOEs(module, AID.RadialBlaster, 15.2f);
class WideBlaster(BossModule module) : Components.StandardAOEs(module, AID.WideBlaster, new AOEShapeCone(30.2f, 60.Degrees()));

class CoeurlSmritiAdds(BossModule module) : Components.Adds(module, (uint)OID.CoeurlSmriti);

class D081CoeurlSrutiStates : StateMachineBuilder
{
    public D081CoeurlSrutiStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CoeurlSmritiAdds>()
            .ActivateOnEnter<RadialBlaster>()
            .ActivateOnEnter<WideBlaster>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 236, NameID = 6119, Incomplete = true)]
public class D081CoeurlSruti(ModuleInit init) : BossModule(init, new(420.7f, 461.6f), new ArenaBoundsCircle(17)); // TODO: arena from where players stood, not traced
