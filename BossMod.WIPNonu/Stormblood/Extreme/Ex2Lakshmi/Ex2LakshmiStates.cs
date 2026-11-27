namespace BossMod.Stormblood.Extreme.Ex2Lakshmi;

class DivineDenial(BossModule module) : Components.RaidwideCast(module, AID.DivineDenial);
class ThePallOfLight(BossModule module) : Components.StackWithCastTargets(module, AID.ThePallOfLight, 7, 8, 8);
class InnerDemonsGaze(BossModule module) : Components.CastGaze(module, AID.InnerDemons);
class InnerDemonsAOE(BossModule module) : Components.StandardAOEs(module, AID.InnerDemons, 7);

[ModuleInfo(Contributors = "The Combat Reborn Team, Nonu", GroupType = BossModuleInfo.GroupType.CFC, GroupID = 264, NameID = 6385, Incomplete = true)]
public class Ex2Lakshmi(ModuleInit init) : BossModule(init, new(0, 0), new ArenaBoundsCircle(20))
{
    protected override void DrawEnemies(int pcSlot, Actor pc)
    {
        Arena.Actor(PrimaryActor, ArenaColor.Enemy);
        Arena.Actors(Enemies(OID.DreamingKshatriya), ArenaColor.Enemy);
    }
}
