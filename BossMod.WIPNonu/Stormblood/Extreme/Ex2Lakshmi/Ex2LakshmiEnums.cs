namespace BossMod.Stormblood.Extreme.Ex2Lakshmi;

public enum OID : uint
{
    Boss = 0x1C8E, // R3.500, x1
    Helper = 0x18D6, // R0.500, x16, 523 type
    DreamingKshatriya = 0x1C90, // R1.000, x2
    DreamingBrahmin = 0x1C92, // R1.000, x0 (spawn during fight)
    DreamingShudra = 0x1C93, // R1.000, x0 (spawn during fight)
    Vril = 0x1C8F, // R1.000, x0 (spawn during fight)
    SmallPuddle = 0x1EA76C, // R0.500, x0 (spawn during fight), EventObj type
    MediumPuddle = 0x1EA76D, // R0.500, x0 (spawn during fight), EventObj type
    LargePuddle = 0x1EA76E, // R0.500, x0 (spawn during fight), EventObj type
    DesirePuddle = 0x1E9F54, // R0.500, x0 (spawn during fight), EventObj type
}

public enum AID : uint
{
    AutoAttack = 8535, // Boss->player, no cast, single-target
    Stotram = 8519, // Boss->self, 3.0s cast, range 40 circle
    Chanchala = 8520, // Boss->self, 3.0s cast, single-target
    DivineDenial = 8521, // Boss->self, 5.0s cast, range 40 circle
    DivineDoubt = 8522, // Boss->self, 6.0s cast, range 40 circle
    DivineDesire = 8523, // Boss->self, 5.0s cast, range 40 circle
    HandOfGrace = 8524, // Boss->self, 3.0s cast, single-target
    HandOfBeauty = 8525, // Boss->self, 3.0s cast, single-target
    AlluringArm = 8526, // Boss->self, 3.0s cast, single-target
    BlissfulArrow = 8527, // Helper->player, no cast, single-target
    BlissfulArrowChanchala = 8528, // Helper->player, no cast, single-target
    BlissfulSpear = 8529, // Helper->self, no cast, range 40 width 8 cross
    BlissfulSpearChanchala = 8530, // Helper->self, no cast, range 40 width 8 cross
    BlissfulSpearVisual = 8531, // 1CF5->self, 10.0s cast, single-target
    BlissfulSpearDonut = 8532, // Helper->self, 10.0s cast, range 13-20 donut
    BlissfulSpearLong1 = 8534, // Helper->self, 10.0s cast, range 42 width 13 rect
    BlissfulSpearLong2 = 9097, // Helper->self, 8.0s cast, range 42 width 13 rect
    BlissfulSpearShort1 = 8550, // Helper->self, 10.0s cast, range 28 width 13 rect
    BlissfulSpearShort2 = 9096, // Helper->self, 5.9s cast, range 28 width 13 rect
    AetherDrain = 8536, // Vril->player, no cast, single-target
    AlluringEmbraceVisual = 8537, // 1CF5->self, no cast, single-target
    AlluringEmbrace = 9027, // Helper->self, no cast, range 100 circle
    ThePathOfLight = 8538, // Boss->self, no cast, range 40+R 120-degree cone
    ThePathOfLightChanchala = 8539, // Boss->self, no cast, range 40+R 120-degree cone
    ThePallOfLight = 8540, // Boss->players, 5.0s cast, range 7 circle
    ThePallOfLightChanchala = 8541, // Boss->players, 5.0s cast, range 7 circle
    ThePullOfLight = 8542, // Boss->player, 5.0s cast, single-target
    ThePullOfLightChanchala = 8543, // Boss->player, 5.0s cast, single-target
    BlissfulHammer = 8668, // Helper->player, no cast, range 7 circle
    BlissfulHammerChanchala = 8669, // Helper->player, no cast, range 7 circle
    Jagadishwari = 9026, // Boss->self, no cast, single-target
    WaterIII = 9129, // DreamingBrahmin->player, no cast, range 8 circle
    InnerDemons = 9613, // DreamingKshatriya->self, 4.0s cast, range 6+R circle

    Vril = 9345, // player->self, no cast, single-target, duty action
}

public enum SID : uint
{
    Vril = 1290, // none->player/DreamingBrahmin/DreamingShudra, extra=0x0
    TargetRight = 1374, // none->player, extra=0x0
    TargetLeft = 1375, // none->player, extra=0x0
    Chanchala = 1410, // Boss->Helper/Boss, extra=0x0
}

public enum IconID : uint
{
    ThePathOfLight = 14, // player
    WaterIII = 23, // player
    ThePallOfLight = 62, // player
    BlissfulArrow = 107, // player
    BlissfulHammer = 109, // player
}
