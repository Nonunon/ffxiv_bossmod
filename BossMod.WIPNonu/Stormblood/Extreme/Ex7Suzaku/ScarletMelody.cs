namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

// one player per pad, facing along its arrow when the orb arrives. Around 90 degrees either way still counts
class ScarletMelody(BossModule module) : Components.GenericTowers(module, AID.ScarletHymnPlayer)
{
    private readonly Dictionary<ulong, (WPos Pad, Angle Facing)> _arrows = [];
    private bool _done;

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (_done || (OID)actor.OID != OID.RapturousEchoPlatform)
            return;

        Angle? facing = state switch
        {
            0x00080004 => 180.Degrees(),
            0x02000100 => 90.Degrees(),
            0x00400020 => default(Angle),
            0x10000800 => -90.Degrees(),
            _ => null
        };
        if (facing is { } f)
        {
            _arrows[actor.InstanceID] = (actor.Position, f);
            if (!Towers.Any(t => t.Position.AlmostEqual(actor.Position, 1)))
                Towers.Add(new(actor.Position, 1, activation: WorldState.FutureTime(11.5f)));
        }
        else if (state == 0x00010002)
        {
            _arrows.Remove(actor.InstanceID);
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.ScarletFever)
        {
            Towers.Clear();
            _arrows.Clear();
            _done = true;
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (OwnArrow(actor) is { } facing)
            hints.Add("Face along the arrow!", !actor.Rotation.AlmostEqual(facing, 1.5f));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        if (OwnArrow(actor) is { } facing)
            hints.ForbiddenDirections.Add((facing + 180.Degrees(), 135.Degrees(), WorldState.FutureTime(1)));
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        base.DrawArenaForeground(pcSlot, pc);
        foreach (var (pad, facing) in _arrows.Values)
            Arena.AddLine(pad, pad + 2 * facing.ToDirection(), ArenaColor.Object, 2);
    }

    private Angle? OwnArrow(Actor actor)
    {
        foreach (var (pad, facing) in _arrows.Values)
            if (actor.Position.InCircle(pad, 1))
                return facing;
        return null;
    }
}
