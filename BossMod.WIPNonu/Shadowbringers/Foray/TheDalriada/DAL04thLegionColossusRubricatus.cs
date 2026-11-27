namespace BossMod.Shadowbringers.Foray.TheDalriada.DAL04thLegionColossusRubricatus;

public enum OID : uint
{
    Boss = 0x326C // R3.5
}

public enum AID : uint
{
    AutoAttack = 6497, // Boss->player, no cast, single-target

    MagitekSlashCCWFirst = 24226, // Boss->self, 5.0s cast, range 20 60-degree cone
    MagitekSlashCWFirst = 24225, // Boss->self, 5.0s cast, range 20 60-degree cone
    MagitekSlash = 24227, // Boss->self, no cast, range 20 60-degree cone

    CeruleumVent = 24224, // Boss->self, 5.0s cast, range 40 circle
    MagitekField = 24221 // Boss->self, 5.0s cast, single-target
}

// TODO: MagitekSlash (BMR GenericRotatingAOE) not ported

class CeruleumVent(BossModule module) : Components.RaidwideCast(module, AID.CeruleumVent);

class DAL04thLegionColossusRubricatusStates : StateMachineBuilder
{
    public DAL04thLegionColossusRubricatusStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<CeruleumVent>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 778, NameID = 9432, Incomplete = true)]
public class DAL04thLegionColossusRubricatus(ModuleInit init) : BossModule(init, new(650f, -546.1f), new ArenaBoundsRect(18.81f, 18.51f)); // TODO: first shape of BMR's BuildArena; its cut-outs and unions not ported
