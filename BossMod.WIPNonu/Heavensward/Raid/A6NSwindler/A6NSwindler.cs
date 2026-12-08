namespace BossMod.Heavensward.Raid.A6NSwindler;

public enum OID : uint
{
    Boss = 0x15CF, // R2.250, x1
    Helper = 0x15D3, // R0.500, x10, Helper type
    Actor1e8fb8 = 0x1E8FB8, // R2.000, x6, EventObj type
    Actor1e8f2f = 0x1E8F2F, // R0.500, x3, EventObj type
    Actor1e9fcd = 0x1E9FCD, // R2.000, x1, EventObj type
    Brawler = 0x15CE, // R2.250, x1
    Floor = 0x1E9FC8, // R2.000, x1, EventObj type, the panel controller at the centre
    Exit = 0x1E850B, // R0.500, x1, EventObj type
    Exit1 = 0x1E9941, // R2.000, x1, EventObj type
}

public enum AID : uint
{
    AutoAttack = 5914, // Boss->player, no cast, single-target
    MagickedMark = 5915, // Boss->player, no cast, single-target
    Height = 5916, // Boss->self, 5.0s cast, single-target
    HeightError = 5917, // Helper->player, no cast, single-target
    BioArithmeticks = 5919, // Boss->self, 3.0s cast, range 80+R circle
    Enumeration = 5918, // Helper->self, no cast, range 5 ???
}

public enum SID : uint
{
    MagneticLevitation = 1044, // none->player, extra=0x1E
    LowArithmeticks = 1021, // none->player, extra=0x0
    HighArithmeticks = 1022, // none->player, extra=0x0
    VulnerabilityUp = 202, // Helper->player, extra=0x1/0x2
}

public enum IconID : uint
{
    Height = 37, // player->self
    Enumeration2 = 64, // player->self
    Enumeration3 = 65, // player->self
    Enumeration4 = 66, // player->self
}

class BioArithmeticks(BossModule module) : Components.RaidwideCast(module, AID.BioArithmeticks);
// Enumeration: the icon's orbs are how many players must stand in the 5y circle (64 = 2, 65 = 3, 66 = 4, per cactbot; 64 and 66
// both seen in four logs), resolving 5.1s later. The nearest players fill it at icon time, the boss's target stays out,
// everyone else keeps away so the count stays exact.
class Enumeration(BossModule module) : Components.GenericStackSpread(module)
{
    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID is < (uint)IconID.Enumeration2 or > (uint)IconID.Enumeration4)
            return;
        var count = (int)(iconID - (uint)IconID.Enumeration2) + 2;
        var forbidden = Raid.WithSlot().Mask();
        forbidden.Clear(Raid.FindSlot(actor.InstanceID));
        var tank = WorldState.Actors.Find(Module.PrimaryActor.TargetID);
        foreach (var (slot, _) in Raid.WithSlot().Where(p => p.Item2 != actor && p.Item2 != tank && !p.Item2.IsDead).OrderBy(p => (p.Item2.Position - actor.Position).LengthSq()).Take(count - 1))
            forbidden.Clear(slot);
        Stacks.Add(new(actor, 5f, count, count, WorldState.FutureTime(5.1f), forbidden));
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID == (uint)AID.Enumeration)
            Stacks.Clear();
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (Stacks.Count > 0 && Stacks[0].Target == actor)
            hints.Add($"Exactly {Stacks[0].MinSize} players in your circle", false);
    }
}

// The floor is a 4x4 grid of 9.5y panels; the controller's timeline state raises one checkerboard colour
// (0x0010: row+column even, 0x0004: odd, 0x0001: flat; row from the north, column from the west), settling ~2s after the change.
// Height (5s cast) gives Low Arithmeticks (stand high) or High Arithmeticks (stand low); wrong height at the cast end gets hit.
// Standing on a raised panel shows as Magnetic Levitation, but that lags, so the tile is worked out from position.
class Height(BossModule module) : Components.CastCounter(module, AID.Height)
{
    private const float Tile = 9.5f;
    private int _raised = -1; // parity of raised tiles, -1 = flat
    private DateTime _resolve;

    private bool? NeedHigh(Actor actor) => actor.FindStatus((uint)SID.LowArithmeticks) != null ? true : actor.FindStatus((uint)SID.HighArithmeticks) != null ? false : null;

    private WPos TileCenter(int r, int c) => Module.Center + new WDir(-2 * Tile + (c + 0.5f) * Tile, -2 * Tile + (r + 0.5f) * Tile);

    private bool IsHigh(WPos p)
    {
        var off = p - Module.Center;
        var c = Math.Clamp((int)MathF.Floor((off.X + 2 * Tile) / Tile), 0, 3);
        var r = Math.Clamp((int)MathF.Floor((off.Z + 2 * Tile) / Tile), 0, 3);
        return _raised >= 0 && (r + c) % 2 == _raised;
    }

    public override void OnActorTimelineStateChange(Actor actor, uint state)
    {
        if (actor.OID == (uint)OID.Floor)
            _raised = (state >> 16) switch { 0x10 => 0, 0x04 => 1, _ => -1 };
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.Height)
            _resolve = Module.CastFinishAt(spell);
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (NeedHigh(actor) is not bool high)
            return;
        var ok = _raised >= 0 && IsHigh(actor.Position) == high;
        hints.Add(high ? ok ? "Stay on high ground" : "Go to high ground!" : ok ? "Stay on low ground" : "Go to low ground!", !ok);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_raised < 0 || NeedHigh(actor) is not bool high)
            return;
        var activation = _resolve > WorldState.CurrentTime ? _resolve : WorldState.FutureTime(1);
        for (var r = 0; r < 4; ++r)
            for (var c = 0; c < 4; ++c)
                if (((r + c) % 2 == _raised) != high)
                    hints.AddForbiddenZone(ShapeDistance.Rect(TileCenter(r, c), new WDir(0, 1), Tile / 2, Tile / 2, Tile / 2), activation);
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_raised < 0 || NeedHigh(pc) is not bool high)
            return;
        for (var r = 0; r < 4; ++r)
            for (var c = 0; c < 4; ++c)
                Arena.ZoneRect(TileCenter(r, c), new WDir(0, 1), Tile / 2, Tile / 2, Tile / 2, ((r + c) % 2 == _raised) == high ? ArenaColor.SafeFromAOE : ArenaColor.AOE);
    }
}

class A6NSwindlerStates : StateMachineBuilder
{
    public A6NSwindlerStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<BioArithmeticks>()
            .ActivateOnEnter<Enumeration>()
            .ActivateOnEnter<Height>();
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team (LTS), Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 137, NameID = 4705, Incomplete = true)]
public class A6NSwindler(ModuleInit init) : BossModule(init, new(0f, -248f), new ArenaBoundsSquare(19f));
