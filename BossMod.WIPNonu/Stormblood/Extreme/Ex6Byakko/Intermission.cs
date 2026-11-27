namespace BossMod.Stormblood.Extreme.Ex6Byakko;

// TODO: VoiceOfThunder (BMR BossComponent) not ported

// TODO: Intermission (BMR BossComponent) not ported

class IntermissionOrbAratama(BossModule module) : Components.GenericAOEs(module, AID.IntermissionOrbAratama)
{
    public readonly List<AOEInstance> AOEs = [];

    private static readonly AOEShapeCircle _shape = new(2);

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor) => AOEs;

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        switch (spell.Action.ID)
        {
            case (uint)AID.IntermissionOrbSpawn:
                AOEs.Add(new(_shape, spell.TargetXZ, default, WorldState.FutureTime(5.1f)));
                break;
            case (uint)AID.IntermissionOrbAratama:
                ++NumCasts;
                var count = AOEs.Count;
                var pos = spell.TargetXZ;
                for (var i = 0; i < count; ++i)
                {
                    if (AOEs[i].Origin.AlmostEqual(pos, 1f))
                    {
                        AOEs.RemoveAt(i);
                        return;
                    }
                }
                break;
        }
    }
}

class IntermissionSweepTheLeg(BossModule module) : Components.StandardAOEs(module, AID.IntermissionSweepTheLeg, new AOEShapeDonut(5f, 25f));
class ImperialGuard(BossModule module) : Components.StandardAOEs(module, AID.ImperialGuard, new AOEShapeRect(44.75f, 2.5f));
class FellSwoop(BossModule module) : Components.CastCounter(module, AID.FellSwoop);
