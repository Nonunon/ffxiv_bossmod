namespace BossMod.Shadowbringers.Alliance.A36FalseIdol;

// in the Red Girl segment the north 3y of the floor gives way; warned 10s ahead, gone until the arena is restored for phase 2
class NorthEdge(BossModule module) : Components.GenericAOEs(module)
{
    private DateTime _activation;
    private static readonly AOEShapeRect _strip = new(1.5f, 25, 1.5f);
    private static readonly ArenaBoundsCustom _shrunk = new(24.5f, new(CurveApprox.Rect(new WDir(0, 1.25f), new WDir(24.5f, 0), new WDir(0, 23.25f))));

    public override IEnumerable<AOEInstance> ActiveAOEs(int slot, Actor actor)
    {
        if (_activation != default)
            yield return new(_strip, Arena.Center + new WDir(0, -23.5f), default, _activation);
    }

    public override void OnMapEffect(byte index, uint state)
    {
        if (index != 1)
            return;
        switch (state)
        {
            case 0x80004000:
                _activation = WorldState.FutureTime(10);
                break;
            case 0x20001000:
                _activation = default;
                Arena.Bounds = _shrunk;
                break;
            case 0x08000001:
                _activation = default;
                Arena.Bounds = new ArenaBoundsSquare(24.5f);
                break;
        }
    }
}
