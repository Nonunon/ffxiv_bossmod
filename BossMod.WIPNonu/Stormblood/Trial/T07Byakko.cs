namespace BossMod.Stormblood.Trial.T07Byakko;

public enum OID : uint
{
    Boss = 0x20F7, // R4.300, x1
    Actor1e8ea9 = 0x1E8EA9, // R0.500, x0 (spawn during fight), EventObj type
    Actor1ea87e = 0x1EA87E, // R0.500, x0 (spawn during fight), EventObj type
    AratamaForce = 0x20F9, // R0.700, x0 (spawn during fight)
    Hakutei1 = 0x20F8, // R4.750, x1
    Hakutei2 = 0x2162, // R4.750, x0 (spawn during fight)
    Helper = 0x18D6, // R0.500, x29, mixed types
}

public enum AID : uint
{
    AutoAttack = 872, // Boss->player, no cast, single-target
    MobAutoAttack = 870, // Hakutei1->player, no cast, single-target

    DanceOfTheIncomplete = 9681, // Boss->self, no cast, single-target

    AnswerOnHigh = 10212, // Boss->self, no cast, single-target

    Aratama1 = 10793, // Helper->location, 2.5s cast, range 4 circle
    Aratama2 = 10818, // Helper->location, no cast, range 2 circle
    Aratama3 = 10824, // AratamaForce->self, no cast, range 2 circle

    Bombogenesis1 = 10215, // Boss->self, no cast, single-target
    Bombogenesis2 = 10811, // Helper->self, no cast, range 6 circle

    Clutch = 10209, // Boss->player, no cast, single-target

    DistantClap = 10800, // Boss->self, 5.0s cast, range ?-25 donut
    FellSwoop = 10829, // Helper->self, no cast, range 100 circle

    FireAndLightning1 = 10796, // Boss->self, 4.0s cast, range 50+R width 20 rect
    FireAndLightning2 = 10801, // Hakutei1->self, 4.0s cast, range 50+R width 20 rect

    HeavenlyStrike = 10797, // Boss->player, 4.0s cast, range 3 circle // Tankbuster

    HighestStakes1 = 10210, // Boss->location, 5.0s cast, single-target
    HighestStakes2 = 10806, // Helper->location, no cast, range 6 circle

    HundredfoldHavocFirst = 10808, // Helper->self, 5.0s cast, range 5 circle
    HundredfoldHavocRest = 10809, // Helper->self, no cast, range 5 circle

    ImperialGuard = 10819, // Hakutei2->self, 3.0s cast, range 40+R width 5 rect

    StateOfShock1 = 10070, // Boss->player, no cast, single-target
    StateOfShock2 = 10208, // Boss->player, 4.0s cast, single-target

    SteelClaw = 10802, // Hakutei1->self, no cast, range 13+R ?-degree cone
    StormPulse = 10799, // Boss->self, 4.0s cast, range 100 circle // Raidwide

    SweepTheLeg1 = 10798, // Boss->self, 4.0s cast, range 24+R 270-degree cone
    SweepTheLeg2 = 10821, // Boss->self, no cast, single-target
    SweepTheLeg3 = 10822, // Helper->self, 5.1s cast, range ?-25 donut

    TheRoarOfThunder = 10827, // Hakutei1->self, 20.0s cast, range 100 circle
    TheVoiceOfThunder = 10825, // Hakutei1->self, no cast, single-target

    UnknownAbility1 = 10071, // Boss->location, no cast, single-target
    UnknownAbility2 = 9679, // Hakutei1->self, no cast, single-target
    UnknownAbility3 = 9822, // Hakutei1->location, no cast, single-target

    UnknownCast = 10794, // Boss->self, no cast, single-target

    UnknownSpell1 = 10222, // Boss->self, no cast, single-target
    UnknownSpell2 = 10817, // Helper->location, no cast, single-target

    UnrelentingAnguish = 10221, // Boss->self, 3.0s cast, single-target
    WhiteHerald = 10828, // Hakutei1->self, no cast, range 50 circle
}

public enum SID : uint
{
    Stun1 = 201, // Boss->player, extra=0x0
    Fetters = 1477, // Boss->player, extra=0xC
    UnrelentingAnguish = 1480, // Boss->Helper/Boss, extra=0x0
    VulnerabilityUp = 202, // AratamaForce->player, extra=0x1/0x2
    DownForTheCount = 783, // Hakutei1->player, extra=0xEC7
    Falling = 1479, // none->player, extra=0x0
    Stun2 = 1513, // none->player, extra=0x1802
    Paralysis = 482, // Helper->player, extra=0x0
}

public enum IconID : uint
{
    Stackmarker = 62, // Helper
    Burn = 87, // player
    Spreadmarker = 101, // player
}

class T07ByakkoStates : StateMachineBuilder
{
    public T07ByakkoStates(BossModule module) : base(module)
    {
        TrivialPhase()
            .ActivateOnEnter<StormPulse>()
            .ActivateOnEnter<HeavenlyStrike>()
            .ActivateOnEnter<HeavenlyStrikeSpread>()
            .ActivateOnEnter<SweepTheLeg1>()
            .ActivateOnEnter<SweepTheLeg3>()
            .ActivateOnEnter<TheRoarOfThunder>()
            .ActivateOnEnter<ImperialGuard>()
            .ActivateOnEnter<FireAndLightning>()
            .ActivateOnEnter<DistantClap>()
            .ActivateOnEnter<AratamaForce>()
            .ActivateOnEnter<HundredfoldHavoc>()
            .ActivateOnEnter<Bombogenesis>()
            .ActivateOnEnter<WhiteHerald>();
    }
}

class StormPulse(BossModule module) : Components.RaidwideCast(module, AID.StormPulse);
class HeavenlyStrike(BossModule module) : Components.SingleTargetCast(module, AID.HeavenlyStrike);
class HeavenlyStrikeSpread(BossModule module) : Components.SpreadFromCastTargets(module, AID.HeavenlyStrike, 3f);
class SweepTheLeg1(BossModule module) : Components.StandardAOEs(module, AID.SweepTheLeg1, new AOEShapeCone(28.5f, 135f.Degrees()));
class SweepTheLeg3(BossModule module) : Components.StandardAOEs(module, AID.SweepTheLeg3, new AOEShapeDonut(5f, 30f));
class TheRoarOfThunder(BossModule module) : Components.RaidwideCast(module, AID.TheRoarOfThunder);
class ImperialGuard(BossModule module) : Components.StandardAOEs(module, AID.ImperialGuard, new AOEShapeRect(44.75f, 2.5f));
class FireAndLightning(BossModule module) : Components.GroupedAOEs(module, [AID.FireAndLightning1, AID.FireAndLightning2], new AOEShapeRect(50f, 10f));

class DistantClap(BossModule module) : Components.StandardAOEs(module, AID.DistantClap, new AOEShapeDonut(5f, 3f));

class HighestStakes(BossModule module) : Components.StackWithIcon(module, (uint)IconID.Stackmarker, AID.HighestStakes2, 6f, 5f, 7, 7);

// both as in stock Un1Byakko: a 6y puddle under each marked player, and a 15y flare on the Burn icon
class Bombogenesis(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeCircle(6f), (uint)IconID.Spreadmarker, AID.Bombogenesis2, 8.1f, true);
class WhiteHerald(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Burn, AID.WhiteHerald, 15f, 5.1f);

class AratamaForce(BossModule module) : Components.Voidzone(module, 2f, (uint)OID.AratamaForce);

// same exaflare as the Unreal (stock Un1Byakko): 4 explosions, 5y steps 1.1s apart
class HundredfoldHavoc(BossModule module) : Components.Exaflare(module, 5f)
{
    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.HundredfoldHavocFirst)
            Lines.Add(new() { Next = caster.Position, Advance = 5f * spell.Rotation.ToDirection(), NextExplosion = Module.CastFinishAt(spell), TimeToMove = 1.1f, ExplosionsLeft = 4, MaxShownExplosions = 2 });
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.HundredfoldHavocFirst or (uint)AID.HundredfoldHavocRest)
        {
            ++NumCasts;
            var index = Lines.FindIndex(item => item.Next.AlmostEqual(caster.Position, 1f));
            if (index == -1)
            {
                ReportError($"Failed to find entry for {caster.InstanceID:X}");
                return;
            }
            AdvanceLine(Lines[index], caster.Position);
            if (Lines[index].ExplosionsLeft == 0)
                Lines.RemoveAt(index);
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 290, NameID = 6221, Incomplete = true)]
public class T07Byakko(ModuleInit init) : BossModule(init, default, new ArenaBoundsCircle(20f));
