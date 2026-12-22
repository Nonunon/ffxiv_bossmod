namespace BossMod.Heavensward.Dungeon.D10PharosSiriusHard.D103Progenitrix;

public enum OID : uint
{
    Boss = 0x1447,
    Progenitor = 0x1448,
    LargeBombIncubator = 0x1449,
    GreyBomb1 = 0x144A,
    GreyBomb2 = 0x14C9,
    LavaBomb = 0x144C,
    RemedyBomb = 0x144B
}

public enum AID : uint
{
    AutoAttack = 872,

    ScaldingScolding = 5322,
    Sap = 5323,
    BombshellDrop = 5324,
    BigBurstGrey = 5326,
    BigBurstLava = 5327,
    BigBurstLongVisual = 5328,
    BigBurstLong = 5371,
    BigBurst = 5331,
    BigBurstRemedy = 5474,
    BlueFlame = 5329,
    ScorchedEarth = 5399,
    Incubation = 5321,
    SelfDestruct = 5330
}

public enum SID : uint
{
    FireResistanceDown = 621
}

public enum TetherID : uint
{
    RemedyBomb = 46
}

class ScaldingScolding(BossModule module) : Components.GenericAOEs(module, AID.ScaldingScolding, "GTFO from cleave!")
{
    private DateTime _next;
    private bool _again;
    private static readonly AOEShapeCone _shape = new(11.75f, 60.Degrees());

    private Actor? Source => Module.Enemies(OID.Progenitor).Concat([Module.PrimaryActor]).FirstOrDefault(a => a.IsTargetable && !a.IsDead);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_next != default && WorldState.CurrentTime > _next.AddSeconds(-2.5f) && WorldState.CurrentTime < _next.AddSeconds(0.7f) && Source is { } source && source.TargetID != actor.InstanceID)
            yield return new(_shape, source.Position, WorldState.Actors.Find(source.TargetID) is { } target ? source.AngleTo(target) : source.Rotation, _next);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.BombshellDrop:
                _next = WorldState.FutureTime(6.2f);
                _again = true;
                break;
            case AID.BlueFlame:
                _next = WorldState.FutureTime(6.2f);
                _again = false;
                break;
            case AID.ScaldingScolding:
                ++NumCasts;
                _next = _again ? WorldState.FutureTime(13.4f) : default;
                _again = false;
                break;
        }
    }
}
class Sap(BossModule module) : Components.StandardAOEs(module, AID.Sap, 8f);
class BigBurst(BossModule module) : Components.RaidwideCast(module, AID.BigBurst);
class BigBurstLava(BossModule module) : Components.StandardAOEs(module, AID.BigBurstLava, 6.9f);
class BigBurstGrey(BossModule module) : Components.RaidwideCast(module, AID.BigBurstGrey);
class BlueFlame(BossModule module) : Components.RaidwideCast(module, AID.BlueFlame);
class BigBurstLongVisual(BossModule module) : Components.RaidwideCast(module, AID.BigBurstLongVisual, "Kill the grey bombs!");
class LavaBomb(BossModule module) : Components.Adds(module, (uint)OID.LavaBomb, 1);
class RemedyBomb(BossModule module) : Components.Adds(module, (uint)OID.RemedyBomb, 2);
class GreyBombs(BossModule module) : Components.AddsMulti(module, [OID.GreyBomb1, OID.GreyBomb2], 3);

class D103ProgenitrixStates : StateMachineBuilder
{
    public D103ProgenitrixStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<ScaldingScolding>()
            .ActivateOnEnter<Sap>()
            .ActivateOnEnter<BigBurst>()
            .ActivateOnEnter<BigBurstLava>()
            .ActivateOnEnter<BigBurstGrey>()
            .ActivateOnEnter<BlueFlame>()
            .ActivateOnEnter<BigBurstLongVisual>()
            .ActivateOnEnter<LavaBomb>()
            .ActivateOnEnter<RemedyBomb>()
            .ActivateOnEnter<GreyBombs>()
            .Raw.Update = () =>
            {
                var progenitor = module.Enemies((uint)OID.Progenitor);
                var count = progenitor.Count;
                for (var i = 0; i < count; ++i)
                {
                    if (progenitor[i].IsDead)
                    {
                        return true;
                    }
                }
                return false;
            };
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 40, NameID = 4575, Incomplete = true)]
public class D103Progenitrix(ModuleInit init) : BossModule(init, ArenaCenter, arena)
{
    private static readonly WPos[] vertices = [new(-95.4f, -272.3f), new(-89.8f, -272.2f), new(-88f, -272.7f), new(-84.7f, -274.4f), new(-81.7f, -276.7f), new(-79.3f, -279.5f),
        new(-77.4f, -282.6f), new(-76.1f, -286f), new(-75.4f, -291.3f), new(-76.7f, -298f), new(-78f, -301.1f), new(-81f, -305.1f), new(-83.4f, -307.2f), new(-87.6f, -309.7f),
        new(-90.7f, -310.7f), new(-95.4f, -311.3f), new(-100.1f, -310.7f), new(-103.2f, -309.7f), new(-107.4f, -307.3f), new(-109.8f, -305.1f), new(-112.8f, -301.1f), new(-114.2f, -298f),
        new(-115.4f, -291.2f), new(-114.7f, -286f), new(-113.4f, -282.6f), new(-111.5f, -279.5f), new(-109.1f, -276.7f), new(-106.1f, -274.4f), new(-102.8f, -272.7f)];
    private static readonly WPos ArenaCenter = new(-95.4f, -291.75f);
    private static readonly ArenaBoundsCustom arena = new(20.4f, new PolygonClipper().Simplify(new(vertices.Select(v => v - ArenaCenter))));

    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies((uint)OID.Progenitor), ArenaColor.Enemy);
    }
}
