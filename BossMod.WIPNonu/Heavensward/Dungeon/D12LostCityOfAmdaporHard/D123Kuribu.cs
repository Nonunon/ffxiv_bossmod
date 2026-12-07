namespace BossMod.Heavensward.Dungeon.D12LostCityOfAmdaporHard.D123Kuribu;

public enum OID : uint
{
    Boss = 0x14D3,
    Helper = 0xD25,
    HighPutto = 0x14D4,
    LowPutto = 0x14D5,
    RegenHeal = 0x1E9F53,
    RegenBleed = 0x1E9F54
}

public enum AID : uint
{
    AutoAttack = 870,

    Glory = 5604,
    RegenNormal = 5596,
    RegenReverse = 5597,
    Transference = 5598,
    CureIVLight = 5599,
    CureIVDark = 5600,
    CureIIISelf = 5593,
    CureIIIVisual = 5594,
    CureIII = 5595,
    Reverse = 5592,
    DecoyHigh = 5601,
    DecoyLow = 5602
}

public enum SID : uint
{
    SeedOfLife = 1015,
    Reverse = 1013,
    Rehabilitation = 279,
    Bleeding = 320,
    Prey = 904,
    BleedingLowPutto = 940,
    HealingPotencyDown = 1063
}

public enum IconID : uint
{
    CureIII = 74
}

class Glory(BossModule module) : Components.StandardAOEs(module, AID.Glory, new AOEShapeCone(42.7f, 45f.Degrees()));
class CureIII(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.CureIII, AID.CureIII, 10f, 3.5f);
class CureIVDark(BossModule module) : Components.ProximityAOEs(module, AID.CureIVDark, 15f);

// TODO: Puttos (BMR AddsMulti) not ported

// TODO: RegenBleed (BMR VoidzoneAtCastTarget) not ported

// TODO: RegenHeal (BMR BossComponent) not ported

class CureIVLight(BossModule module) : Components.CastCounter(module, AID.CureIVLight)
{
    private Actor? _caster;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            _caster = caster;
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
        {
            _caster = null;
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_caster != null)
        {
            hints.Add("Stand next to Kuribu to block Cure IV!");
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_caster != null)
        {
            hints.GoalZones.Add(AIHints.GoalSingleTarget(_caster.Position, 4f, 5f));
        }
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_caster != null)
        {
            Arena.ZoneCircle(_caster.Position, 6f, ArenaColor.SafeFromAOE);
        }
    }
}

class D123KuribuStates : StateMachineBuilder
{
    public D123KuribuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<Glory>()
            .ActivateOnEnter<CureIII>()
            .ActivateOnEnter<CureIVDark>()
            .ActivateOnEnter<CureIVLight>()
            .Raw.Update = () =>
            {
                var boss = module.PrimaryActor;
                return boss.IsDestroyed || boss.HPMP.CurHP <= 1u && !boss.IsTargetable && boss.FindStatus((uint)SID.SeedOfLife) == null;
            };
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 140, NameID = 4747, Incomplete = true)]
public class D123Kuribu(ModuleInit init) : SimpleBossModule(init); // TODO: BMR arena and enemy drawing not ported
