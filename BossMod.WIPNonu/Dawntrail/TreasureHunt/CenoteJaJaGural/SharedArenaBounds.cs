namespace BossMod.Dawntrail.TreasureHunt.CenoteJaJaGural;

public abstract class SharedBoundsBoss(ModuleInit init) : BossModule(init, ArenaBoundsCenter, ArenaBounds)
{
    public static readonly WPos ArenaBoundsCenter = new(0, -372);
    public static readonly ArenaBounds ArenaBounds = new ArenaBoundsCircle(19.5f * MathF.Cos(MathF.PI / 32));
}
