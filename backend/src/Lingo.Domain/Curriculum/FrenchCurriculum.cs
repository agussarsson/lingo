namespace Lingo.Domain.Curriculum;

public static class FrenchCurriculum
{
    public static readonly IReadOnlyList<BlockDefinition> Blocks =
    [
        FrenchBlocks1To4.Block1,
        FrenchBlocks1To4.Block2,
        FrenchBlocks1To4.Block3,
        FrenchBlocks1To4.Block4,
        FrenchBlocks5To8.Block5,
        FrenchBlocks5To8.Block6,
        FrenchBlocks5To8.Block7,
        FrenchBlocks5To8.Block8,
    ];
}
