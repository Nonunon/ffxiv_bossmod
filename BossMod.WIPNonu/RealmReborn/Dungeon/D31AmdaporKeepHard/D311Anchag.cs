namespace BossMod.RealmReborn.Dungeon.D31AmdaporKeepHard.D311Anchag;

public enum OID : uint
{
    Boss = 0xD60, // R2.520, x2
    Anchag = 0xD25, // R0.500, x7 (helper; one deals Yggr from near the middle)
    ForebodingStatue = 0xD61, // R2.070, x4, at the four corners of the middle (+-15, +-12 from the centre)
}

public enum AID : uint
{
    AutoAttack = 3164, // Boss->players, no cast, range 8+R ?-degree cone
    Geirrothr = 3165, // Boss->self, no cast, range 6+R ?-degree cone
    HallOfSorrow = 3166, // Boss->location, 3.0s cast, range 8 circle
    Valfodr = 3167, // Boss->player, 3.0s cast, width 6 rect charge
    Yggr = 3168, // Anchag->player/D61, no cast, single-target
}

public enum IconID : uint
{
    Icon15 = 15, // player
}

public enum TetherID : uint
{
    Tether30 = 30, // Boss->D61/player
}

class HallOfSorrow(BossModule module) : Components.StandardAOEs(module, AID.HallOfSorrow, 8);
class Valfodr(BossModule module) : Components.ChargeAOEs(module, AID.Valfodr, 3);

// Icon 15 marks a player; ~6.2s later Anchag tethers (30) whatever blocks his line of sight to them, a statue or the player, and
// Yggr ticks on it every ~0.95s for 3-6s (Vulnerability Up 202 and 629 stacks on a player, wiki: deadly at full length). The
// tether flips back and forth as the player crosses the edge of the statue's shadow seen from Anchag (8 degrees off, 2026-06-08
// BMR log), so the marked player hides behind a statue from him. Shadows use a 1.6y radius, a bit under the statue's 2.07.
class Yggr(BossModule module) : Components.GenericLineOfSightAOE(module, AID.Yggr, 60, false)
{
    private Actor? _target;
    private DateTime _start;
    private bool _tethered;

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.Icon15)
        {
            _target = actor;
            _start = WorldState.CurrentTime;
            _tethered = false;
        }
    }

    public override void Update()
    {
        if (_target != null)
        {
            var tethered = Module.PrimaryActor.Tether.ID == (uint)TetherID.Tether30;
            _tethered |= tethered;
            if (_target.IsDead || _tethered && !tethered || WorldState.CurrentTime > _start.AddSeconds(15))
                _target = null;
        }
        IgnoredPlayers = _target != null ? ~BitMask.Build(Raid.FindSlot(_target.InstanceID)) : default;
        if (_target != null)
            Modify(Module.PrimaryActor.Position, Module.Enemies(OID.ForebodingStatue).Where(s => !s.IsDeadOrDestroyed).Select(s => (s.Position, 1.6f)), _start.AddSeconds(6.2f));
        else if (Origin != null)
            Modify(null, []);
    }
}

class D311AnchagStates : StateMachineBuilder
{
    public D311AnchagStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<HallOfSorrow>()
            .ActivateOnEnter<Valfodr>()
            .ActivateOnEnter<Yggr>();
    }
}

[ModuleInfo(Contributors = "Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 29, NameID = 3272, Incomplete = true)]
public class D311Anchag(ModuleInit init) : BossModule(init, new(-125f, 0f), new ArenaBoundsSquare(20)); // TODO: trace from navmesh (cache is old format); centred on the 4 statues, players stood out to 18y on both axes (BMR log)
