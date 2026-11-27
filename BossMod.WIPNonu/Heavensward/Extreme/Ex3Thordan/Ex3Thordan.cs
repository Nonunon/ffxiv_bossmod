namespace BossMod.Heavensward.Extreme.Ex3Thordan;

class AscalonsMight(BossModule module) : Components.Cleave(module, AID.AscalonsMight, new AOEShapeCone(11.8f, 45f.Degrees()));

abstract class HeavenlySlash(BossModule module, OID oid) : Components.Cleave(module, AID.HeavenlySlash, new AOEShapeCone(10.2f, 45f.Degrees()), (uint)oid);
class HeavenlySlashAdelphel(BossModule module) : HeavenlySlash(module, OID.SerAdelphel);
class HeavenlySlashJanlenoux(BossModule module) : HeavenlySlash(module, OID.SerJanlenoux);

class Meteorain(BossModule module) : Components.StandardAOEs(module, AID.MeteorainAOE, 6f);
class AscalonsMercy(BossModule module) : Components.StandardAOEs(module, AID.AscalonsMercy, new AOEShapeCone(34.8f, 10f.Degrees()));
class AscalonsMercyHelper(BossModule module) : Components.StandardAOEs(module, AID.AscalonsMercyAOE, new AOEShapeCone(34.5f, 10f.Degrees()));
class DragonsRage(BossModule module) : Components.StackWithCastTargets(module, AID.DragonsRage, 6f, 8, 8);
class LightningStorm(BossModule module) : Components.SpreadFromCastTargets(module, AID.LightningStormAOE, 5f);
class Heavensflame(BossModule module) : Components.StandardAOEs(module, AID.HeavensflameAOE, 6f);
class Conviction(BossModule module) : Components.CastTowers(module, AID.ConvictionAOE, 3f);
class BurningChains(BossModule module) : Components.Chains(module, (uint)TetherID.BurningChains, AID.HolyChain);
class SerZephirin(BossModule module) : Components.Adds(module, (uint)OID.SerZephirin);

class BossReappear(BossModule module) : Components.CastCounter(module, AID.BossReappear);

class LightOfAscalon(BossModule module) : Components.Knockback(module, AID.LightOfAscalon, true)
{
    private readonly List<Source> _sources = [];

    public override IEnumerable<Source> Sources(int slot, Actor actor) => _sources;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if (_sources.Count > 0 && (AID)spell.Action.ID == AID.LightOfAscalon)
        {
            _sources.RemoveAt(0);
        }
        else if ((AID)spell.Action.ID == AID.BossReappear)
        {
            var origin = new WPos(-0.822f, -16.314f); // knockback originates from a helper
            for (var i = 0; i < 7; ++i)
                _sources.Add(new(origin, 3, WorldState.FutureTime(10.7f + i * 1.3f)));
        }
    }
}

class UltimateEnd(BossModule module) : Components.CastCounter(module, AID.UltimateEndAOE);
class HeavenswardLeap(BossModule module) : Components.CastCounter(module, AID.HeavenswardLeap);
class PureOfSoul(BossModule module) : Components.CastCounter(module, AID.PureOfSoul);
class AbsoluteConviction(BossModule module) : Components.CastCounter(module, AID.AbsoluteConviction);

class ArenaChange(BossModule module) : Components.GenericAOEs(module)
{
    private readonly AOEShapeDonut donut = new(21f, 24f);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        return [new(donut, default)];
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (Malediktus), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 91, NameID = 3632, Incomplete = true)]
public class Ex3Thordan(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(23.5f))
{
    private Actor? _bossAdelphel;
    public Actor? BossAdelphel() => _bossAdelphel;
    private Actor? _bossJanlenoux;
    public Actor? BossJanlenoux() => _bossJanlenoux;

    protected override void UpdateModule()
    {
        if (StateMachine.ActivePhaseIndex >= 1)
        {
            _bossJanlenoux ??= Enemies(OID.SerJanlenoux).FirstOrDefault();
            _bossAdelphel ??= Enemies(OID.SerAdelphel).FirstOrDefault();
        }
    }
}
