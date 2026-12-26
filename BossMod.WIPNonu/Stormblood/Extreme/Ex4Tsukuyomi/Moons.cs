namespace BossMod.Stormblood.Extreme.Ex4Tsukuyomi;

class LunarHalo(BossModule module) : Components.StandardAOEs(module, AID.LunarHalo, new AOEShapeDonut(4, 15));

// every meteor goes off again 18s after it lands, the cast for that is too short to walk out of
class Moonfall(BossModule module) : Components.GenericAOEs(module, AID.Moonfall)
{
    private readonly List<AOEInstance> _aoes = [];

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => _aoes.Where(a => a.Activation < WorldState.FutureTime(8));

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action == WatchedAction)
            _aoes.Add(new(new AOEShapeCircle(20), caster.Position, default, Module.CastFinishAt(spell)));
    }

    public override void OnCastFinished(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID is AID.Moonfall or AID.Moonbeam or AID.Crater)
        {
            ++NumCasts;
            _aoes.RemoveAll(a => a.Origin.AlmostEqual(caster.Position, 1));
            if (spell.Action == WatchedAction)
                _aoes.Add(new(new AOEShapeCircle(20), caster.Position, default, WorldState.FutureTime(17.7f)));
        }
    }
}

class MoonfallBait(BossModule module) : BossComponent(module)
{
    private BitMask _targets;
    private DateTime _activation;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Moonfall && Raid.TryFindSlot(actor, out var slot))
        {
            _targets.Set(slot);
            _activation = WorldState.FutureTime(5.2f);
        }
    }

    public override void OnActorCreated(Actor actor)
    {
        if ((OID)actor.OID == OID.Moondust)
            _targets.Reset();
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_targets[slot])
            hints.Add("Drop the meteor at the edge!", actor.Position.InCircle(Module.Center, 17));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        if (_targets[slot])
            hints.AddForbiddenZone(ShapeDistance.Circle(Module.Center, 17), _activation);
    }

    public override PlayerPriority CalcPriority(int pcSlot, Actor pc, int playerSlot, Actor player, ref uint customColor)
        => _targets[playerSlot] ? PlayerPriority.Danger : PlayerPriority.Irrelevant;
}

// standing on a colour adds a stack of it every 5s, crossing over starts again at one of the other, five is Doom
// light starts out in the west and dark in the east, then one of them grows by 10y and Midnight Rain gives it the whole floor
class MoonFloor(BossModule module) : BossComponent(module)
{
    private enum Floor { None, Split, DarkGrowing, Dark, LightGrowing, Light }
    private Floor _floor;

    private float Border => _floor switch
    {
        Floor.DarkGrowing => 90,
        Floor.LightGrowing => 110,
        _ => 100
    };

    public override void OnLegacyMapEffect(byte seq, byte param, byte[] data)
    {
        _floor = data[0] switch
        {
            0x02 => Floor.Split,
            0x04 => Floor.DarkGrowing,
            0x08 => Floor.Dark,
            0x10 => Floor.LightGrowing,
            0x20 => Floor.Light,
            _ => Floor.None
        };
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_floor == Floor.None)
            return;

        if (Puddles().Any())
        {
            hints.Add($"Stand in a {(_floor == Floor.Dark ? "light" : "dark")} puddle!", !Puddles().Any(p => actor.Position.InCircle(p.Position, 3)));
            return;
        }

        var (light, stacks) = Stacks(actor);
        if (stacks >= 3 && (light ? _floor != Floor.Light : _floor != Floor.Dark))
            hints.Add($"Cross over to the {(light ? "dark" : "light")} side!", stacks >= 4 && OnLight(actor.Position) == light);
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var puddles = Puddles().Select(p => ShapeDistance.InvertedCircle(p.Position, 2.5f)).ToList();
        if (puddles.Count > 0)
        {
            hints.AddForbiddenZone(ShapeDistance.Intersection(puddles), WorldState.FutureTime(5));
            return;
        }

        var (light, stacks) = Stacks(actor);
        if (stacks >= 4 && _floor is Floor.Split or Floor.DarkGrowing or Floor.LightGrowing)
            hints.AddForbiddenZone(ShapeDistance.HalfPlane(new(Border + (light ? 1 : -1), Module.Center.Z), new(light ? 1 : -1, 0)), WorldState.FutureTime(2));
    }

    public override void DrawArenaBackground(int pcSlot, Actor pc)
    {
        if (_floor is Floor.Split or Floor.DarkGrowing or Floor.LightGrowing)
        {
            var half = MathF.Sqrt(400 - (Border - 100) * (Border - 100));
            Arena.AddLine(new(Border, 100 - half), new(Border, 100 + half), ArenaColor.Border);
        }
        foreach (var p in Puddles())
            Arena.ZoneCircle(p.Position, 3, ArenaColor.SafeFromAOE);
    }

    private bool OnLight(WPos pos) => _floor == Floor.Light || _floor != Floor.Dark && pos.X < Border;

    // meteors leave a puddle in the colour of the floor they fell on, only the ones that don't match the floor anymore help
    private IEnumerable<Actor> Puddles() => _floor switch
    {
        Floor.Dark => Module.Enemies(OID.LightPuddle).Where(p => p.EventState != 7),
        Floor.Light => Module.Enemies(OID.DarkPuddle).Where(p => p.EventState != 7),
        _ => []
    };

    private static (bool Light, int Count) Stacks(Actor actor)
        => actor.FindStatus(SID.Moonlit) is { } light ? (true, light.Extra & 0xFF) : actor.FindStatus(SID.Moonshadowed) is { } dark ? (false, dark.Extra & 0xFF) : default;
}
