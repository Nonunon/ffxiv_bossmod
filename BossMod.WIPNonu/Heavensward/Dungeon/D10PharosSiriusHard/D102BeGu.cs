namespace BossMod.Heavensward.Dungeon.D10PharosSiriusHard.D102BeGu;

public enum OID : uint
{
    Boss = 0x1441,
    CorruptedGel = 0x1445,
    Furnaceman = 0x1444,
    AlchemyEngine = 0x1443,
    Helper = 0xD25,
    Plume = 0x1E9E23
}

public enum AID : uint
{
    AutoAttack = 872,

    StripMine = 5317,
    Corrupture = 5318,
    Frack = 5319,
    Batter = 5320,
    LooseScrewVisual = 5315,
    LooseScrew = 5400,
    TitansAnger = 5314,
    ShockingCounter = 5338
}

public enum SID : uint
{
    ShockingCounter = 948,
    DamageUp = 443
}

public enum TetherID : uint
{
    CorruptedGel = 17,
    AlchemyEngine = 6
}

class StripMine(BossModule module) : Components.ProximityAOEs(module, AID.StripMine, 15f);
class Corrupture(BossModule module) : Components.RaidwideCast(module, AID.Corrupture);
class Frack(BossModule module) : Components.Cleave(module, AID.Frack, new AOEShapeRect(6.5f, 2f));
class Batter(BossModule module) : Components.StandardAOEs(module, AID.Batter, 7.5f);
class LooseScrew(BossModule module) : Components.GenericAOEs(module, AID.LooseScrew)
{
    private AOEInstance[] _aoe = [];
    private static readonly AOEShapeRect rect = new(50.5f, 3f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoe;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.LooseScrewVisual)
        {
            _aoe = [new(rect, caster.Position, spell.Rotation, Module.CastFinishAt(spell, 0.1f))];
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action == WatchedAction)
        {
            _aoe = [];
        }
    }
}
class TitansAnger(BossModule module) : Components.StandardAOEs(module, AID.TitansAnger, 3f);
class CorruptedGel(BossModule module) : Components.Adds(module, (uint)OID.CorruptedGel, 1);
class Furnaceman(BossModule module) : Components.Adds(module, (uint)OID.Furnaceman, 2);

// TODO: AlchemyEngine (BMR Adds) not ported

class ShockingCounter(BossModule module) : BossComponent(module)
{
    private bool Active => Module.PrimaryActor.FindStatus((uint)SID.ShockingCounter) != null;

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (Active)
        {
            hints.Add("Don't attack Be Gu during Shocking Counter!");
        }
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (Active)
        {
            hints.SetPriority(Module.PrimaryActor, AIHints.Enemy.PriorityForbidden);
        }
    }
}

// TODO: Plumes (BMR BossComponent) not ported

class D102BeGuStates : StateMachineBuilder
{
    public D102BeGuStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<StripMine>()
            .ActivateOnEnter<Corrupture>()
            .ActivateOnEnter<Frack>()
            .ActivateOnEnter<Batter>()
            .ActivateOnEnter<LooseScrew>()
            .ActivateOnEnter<TitansAnger>()
            .ActivateOnEnter<CorruptedGel>()
            .ActivateOnEnter<Furnaceman>()
            .ActivateOnEnter<ShockingCounter>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 40, NameID = 4571, Incomplete = true)]
public class D102BeGu(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos[] vertices = [new(42f, -35.9f), new(48.9f, -37.1f), new(52.1f, -38.6f), new(55f, -40.6f), new(57.4f, -43f), new(59.5f, -45.9f), new(61f, -49.1f),
        new(61.8f, -52.5f), new(61.5f, -61.2f), new(59.5f, -66.1f), new(57.5f, -69f), new(55f, -71.5f), new(50.5f, -74.3f), new(47.2f, -75.5f), new(42f, -76.2f), new(38.5f, -75.9f),
        new(33.5f, -74.3f), new(29f, -71.4f), new(26.6f, -69f), new(24.6f, -66.1f), new(22.4f, -61.3f), new(22.3f, -52.5f), new(22.4f, -50.7f), new(24.6f, -46f), new(26.6f, -43.1f),
        new(29.1f, -40.6f), new(35.1f, -37.1f)];
    private static readonly WPos ArenaCenter = new(42.05f, -56.05f);
    private static readonly ArenaBoundsCustom arena = new(20.4f, new PolygonClipper().Simplify(new(vertices.Select(v => v - ArenaCenter))));
}
