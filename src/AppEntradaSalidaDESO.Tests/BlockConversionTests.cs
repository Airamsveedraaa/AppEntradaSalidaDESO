using AppEntradaSalidaDESO.Services;

namespace AppEntradaSalidaDESO.Tests;

/// <summary>Conversión bloque → pista de los enunciados resueltos.</summary>
public class BlockConversionTests
{
    private static readonly DiskCalculationService Calc = new();

    [Theory]
    // Miudiño: 1 cara, 8 sectores/pista, bloque = sector, primera pista 0
    [InlineData(1, 8, 512, 512, 0, 63, 7)]
    [InlineData(1, 8, 512, 512, 0, 112, 14)]
    // Cuarta dosis: 4 caras, 16 sectores de 1 KB, bloque 2 KB, primera pista 1
    [InlineData(4, 16, 1024, 2048, 1, 3520, 111)]
    [InlineData(4, 16, 1024, 2048, 1, 215, 7)]
    [InlineData(4, 16, 1024, 2048, 1, 259, 9)]
    // Ola de sensaciones: 4 caras, 64 sectores de 2 KB, bloque 8 KB, primera pista 1
    [InlineData(4, 64, 2048, 8192, 1, 1875, 30)]
    [InlineData(4, 64, 2048, 8192, 1, 8109, 127)]
    // Diagnóstico mental: 2 caras, 8 sectores de 256 B, bloque 1 KB, primera pista 1
    [InlineData(2, 8, 256, 1024, 1, 4, 2)]
    [InlineData(2, 8, 256, 1024, 1, 1418, 355)]
    [InlineData(2, 8, 256, 1024, 1, 117, 30)]
    public void BloqueAPista(int faces, int spt, int sector, int block, int first, int blockNum, int track)
    {
        var bpc = Calc.BlocksPerCylinder(spt, faces, sector, block);
        Assert.Equal(track, Calc.BlockToTrack(blockNum, bpc, first));
    }

    [Theory]
    // Mira quién baila: 20 bloques por pista, primera pista 0
    [InlineData(3520, 176)]
    [InlineData(1045, 52)]
    [InlineData(243, 12)]
    public void BloqueAPista_BloquesPorPistaDirectos(int blockNum, int track)
        => Assert.Equal(track, Calc.BlockToTrack(blockNum, 20, 0));
}
