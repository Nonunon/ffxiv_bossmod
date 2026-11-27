namespace BossMod.Stormblood.Extreme.Ex7Suzaku;

abstract class Rekindle(BossModule module) : Components.SpreadFromIcon(module, (uint)IconID.Spreadmarker, AID.Rekindle, 6f, 5.1f);

// TODO: RekindleP1 (BMR Rekindle) not ported

class RekindleP2(BossModule module) : Rekindle(module);
