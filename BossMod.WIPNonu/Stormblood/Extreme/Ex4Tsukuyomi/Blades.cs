namespace BossMod.Stormblood.Extreme.Ex4Tsukuyomi;

class BrightDarkBlade(BossModule module) : Components.GroupedAOEs(module, [AID.BrightBlade, AID.DarkBlade], new AOEShapeCone(43.3f, 105.Degrees()));

// full moon hits close to her, new moon everywhere else, a second after either blade
class WaxingWaningGrudge(BossModule module) : Components.GenericAOEs(module)
{
    private AOEInstance? _aoe;

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => Utils.ZeroOrOne(_aoe);

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.BrightBlade or AID.DarkBlade)
        {
            AOEShape? shape = caster.FindStatus(SID.FullMoon) != null ? new AOEShapeCircle(10) : caster.FindStatus(SID.NewMoon) != null ? new AOEShapeDonut(5, 40) : null;
            if (shape != null)
                _aoe = new(shape, caster.Position, default, Module.CastFinishAt(spell, 1));
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.WaxingGrudge or AID.WaningGrudge)
        {
            ++NumCasts;
            _aoe = null;
        }
    }
}

// four hits, then one more every time
class Lunacy(BossModule module) : Components.StackWithCastTargets(module, AID.LunacyFirst, 6, 4)
{
    public override void Update()
    {
        Stacks.RemoveAll(s => s.Activation.AddSeconds(1) < WorldState.CurrentTime);
        base.Update();
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell) { }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.LunacyFirst or AID.LunacyRest)
        {
            var next = WorldState.FutureTime(spell.Action == StackAction ? 2.1f : 1.2f);
            foreach (ref var stack in Stacks.AsSpan())
            {
                stack.Activation = next;
                stack.Target = WorldState.Actors.Find(spell.MainTargetID) ?? stack.Target;
            }
        }
    }
}

class Hagetsu(BossModule module) : Components.UniformStackSpread(module, 0, 6)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Hagetsu)
            AddSpread(actor, WorldState.FutureTime(5.5f));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if ((AID)spell.Action.ID is AID.HagetsuFirst or AID.HagetsuRest)
            Spreads.RemoveAll(s => s.Target.InstanceID == spell.MainTargetID);
    }
}
