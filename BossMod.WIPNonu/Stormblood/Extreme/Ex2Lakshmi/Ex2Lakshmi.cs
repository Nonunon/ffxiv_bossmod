namespace BossMod.Stormblood.Extreme.Ex2Lakshmi;

class Kshatriya(BossModule module) : Components.Adds(module, (uint)OID.DreamingKshatriya, 1);
class InnerDemonsGaze(BossModule module) : Components.CastGaze(module, AID.InnerDemons, range: 7);
class InnerDemonsAOE(BossModule module) : Components.StandardAOEs(module, AID.InnerDemons, 7);

class Stotram(BossModule module) : Components.RaidwideCast(module, AID.Stotram);
class AlluringEmbrace(BossModule module) : Components.RaidwideInstant(module, AID.AlluringEmbrace, 15.7f, "Raidwide, kills anyone without Vril")
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if ((AID)spell.Action.ID == AID.AlluringEmbraceVisual)
            Activation = WorldState.FutureTime(Delay);
    }
}
class DivineDoubt(BossModule module) : Components.RaidwideCast(module, AID.DivineDoubt, "Confusion, pair up away from everyone else");

class ThePullOfLight(BossModule module) : Components.SingleTargetCast(module, AID.ThePullOfLight);
class ThePullOfLightChanchala(BossModule module) : Components.SingleTargetCast(module, AID.ThePullOfLightChanchala);
class ThePallOfLight(BossModule module) : Components.StackWithCastTargets(module, AID.ThePallOfLight, 7, 8, 8);
class ThePallOfLightChanchala(BossModule module) : Components.StackWithCastTargets(module, AID.ThePallOfLightChanchala, 7, 8, 8);
class ThePathOfLight(BossModule module) : Components.BaitAwayIcon(module, new AOEShapeCone(43.5f, 60.Degrees()), (uint)IconID.ThePathOfLight, AID.ThePathOfLight, 5.3f, damageType: AIHints.PredictedDamageType.Tankbuster)
{
    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        base.OnEventCast(caster, spell);
        if ((AID)spell.Action.ID == AID.ThePathOfLightChanchala)
            CurrentBaits.Clear();
    }
}
class WaterIII(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.WaterIII, AID.WaterIII, 8, 5.3f);

// with Vril on nobody moves at all
class DivineDenialRaidwide(BossModule module) : Components.RaidwideCast(module, AID.DivineDenial);
class DivineDenial(BossModule module) : Components.KnockbackFromCastTarget(module, AID.DivineDenial, 20)
{
    public override IEnumerable<Source> Sources(int slot, Actor actor) => actor.FindStatus(SID.Vril) == null ? base.Sources(slot, actor) : [];
}
class DivineDesire(BossModule module) : Components.RaidwideCast(module, AID.DivineDesire, "Raidwide, draws in anyone without Vril");
class DesirePuddle(BossModule module) : Components.Voidzone(module, 10, OID.DesirePuddle, activationDelay: 4);

class SmallPuddle(BossModule module) : Components.Voidzone(module, 7, OID.SmallPuddle);
class MediumPuddle(BossModule module) : Components.Voidzone(module, 10, OID.MediumPuddle);
class LargePuddle(BossModule module) : Components.Voidzone(module, 12, OID.LargePuddle);

class BlissfulSpearLong(BossModule module) : Components.GroupedAOEs(module, [AID.BlissfulSpearLong1, AID.BlissfulSpearLong2], new AOEShapeRect(42, 6.5f));
class BlissfulSpearShort(BossModule module) : Components.GroupedAOEs(module, [AID.BlissfulSpearShort1, AID.BlissfulSpearShort2], new AOEShapeRect(28, 6.5f));
class BlissfulSpearDonut(BossModule module) : Components.StandardAOEs(module, AID.BlissfulSpearDonut, new AOEShapeDonut(13, 20));

class BlissfulBaits(BossModule module) : Components.GenericBaitAway(module)
{
    private static readonly AOEShapeCross _cross = new(40, 4);
    private static readonly AOEShapeCircle _circle = new(7);

    public override void OnEventIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (iconID == (uint)IconID.BlissfulArrow)
            CurrentBaits.Add(new(actor, actor, _cross, WorldState.FutureTime(12.7f), IgnoreRotation: true));
        else if (iconID == (uint)IconID.BlissfulHammer)
            CurrentBaits.Add(new(actor, actor, _circle, WorldState.FutureTime(12.1f)));
    }

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        base.AddAIHints(slot, actor, assignment, hints);
        foreach (var bait in ActiveBaitsOn(actor))
            hints.AddForbiddenZone(ShapeDistance.Circle(Arena.Center, bait.Shape == _circle ? 16 : 14), bait.Activation);
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch ((AID)spell.Action.ID)
        {
            case AID.BlissfulSpear:
            case AID.BlissfulSpearChanchala:
                ++NumCasts;
                CurrentBaits.RemoveAll(b => b.Shape == _cross);
                break;
            case AID.BlissfulHammer:
            case AID.BlissfulHammerChanchala:
                ++NumCasts;
                CurrentBaits.RemoveAll(b => b.Shape == _circle);
                break;
        }
    }
}

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 264, NameID = 6385, Incomplete = true)]
public class Ex2Lakshmi(ModuleInit init) : BossModule(init, new(0, 0), new ArenaBoundsCircle(20));
