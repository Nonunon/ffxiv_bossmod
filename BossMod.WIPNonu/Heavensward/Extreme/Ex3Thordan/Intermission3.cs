namespace BossMod.Heavensward.Extreme.Ex3Thordan;

class HiemalStormSpread(BossModule module) : Components.UniformStackSpread(module, default, 6f)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.HiemalStorm)
        {
            AddSpread(actor, WorldState.FutureTime(3f));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.HiemalStormAOE)
        {
            Spreads.Clear();
        }
    }
}

class HiemalStormVoidzone(BossModule module) : Components.Voidzone(module, 6, (uint)OID.HiemalStorm, a => a.EventState == 7);
class SpiralPierce(BossModule module) : Components.BaitAwayTethers(module, new AOEShapeRect(50f, 6f), (uint)TetherID.SpiralPierce, AID.SpiralPierce);
class DimensionalCollapse(BossModule module) : Components.StandardAOEs(module, AID.DimensionalCollapseAOE, 9f);

class FaithUnmoving(BossModule module) : Components.Knockback(module, AID.FaithUnmoving, true)
{
    private readonly DateTime _activation = module.WorldState.FutureTime(4.5f);
    private readonly Actor? _grinnaux = module.Enemies(OID.SerGrinnaux).FirstOrDefault();

    public override IEnumerable<Source> Sources(int slot, Actor actor)
    {
        if (_grinnaux != null)
            yield return new(_grinnaux.Position, 16, _activation);
    }
}

class CometCircle(BossModule module) : Components.Adds(module, (uint)OID.CometCircle);
class MeteorCircle(BossModule module) : Components.Adds(module, (uint)OID.MeteorCircle);

class HeavyImpact(BossModule module) : Components.ConcentricAOEs(module,
    [new AOEShapeCone(6.5f, 135f.Degrees()), new AOEShapeDonutSector(6.5f, 12.5f, 135f.Degrees()), new AOEShapeDonutSector(12.5f, 18.5f, 135f.Degrees()), new AOEShapeDonutSector(18.5f, 27.5f, 135f.Degrees())])
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.HeavyImpactAOE1)
        {
            AddSequence(spell.LocXZ, Module.CastFinishAt(spell), spell.Rotation);
        }
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        var order = spell.Action.ID switch
        {
            (uint)AID.HeavyImpactAOE1 => 0,
            (uint)AID.HeavyImpactAOE2 => 1,
            (uint)AID.HeavyImpactAOE3 => 2,
            (uint)AID.HeavyImpactAOE4 => 3,
            _ => -1
        };
        AdvanceSequence(order, spell.LocXZ, WorldState.FutureTime(2f), spell.Rotation);
    }
}
