namespace BossMod.Heavensward.Extreme.Ex3Thordan;

class DragonsGaze(BossModule module) : Components.GenericGaze(module)
{
    private readonly List<Eye> _eyes = [];

    // TODO: BMR also marked the safe spot from the dragon eye's event animation; vbm has no hook for that
    public override IEnumerable<Eye> ActiveEyes(int slot, Actor actor) => _eyes;

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.DragonsGaze or AID.DragonsGlory)
            _eyes.Add(new(spell.LocXZ, Module.CastFinishAt(spell)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.DragonsGaze or AID.DragonsGlory && _eyes.Count > 0)
            _eyes.RemoveAt(0);
    }
}
