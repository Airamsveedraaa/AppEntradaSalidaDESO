using AppEntradaSalidaDESO.Models;
using AppEntradaSalidaDESO.Services;

namespace AppEntradaSalidaDESO.Tests;

/// <summary>
/// Comprueba los algoritmos contra las soluciones oficiales del libro de problemas del Tema 4.
/// </summary>
public class SolvedExercisesTests
{
    private static readonly AlgorithmService Service = new();

    private static List<DiskRequest> Req(params (int track, double t)[] items)
        => items.Select((x, i) => new DiskRequest(x.track, i + 1, x.t)).ToList();

    private static ExerciseResult Run(string alg, int start, List<DiskRequest> reqs, int min, int max,
        string dir, double perTrack, double perRequest, int n = 2)
        => Service.GetAlgorithm(alg)!.Execute(start, reqs, min, max, dir, perTrack, perRequest, n);

    // ---------- 1. Miudiño (1 cara, 15 pistas, 8 sectores/pista) ----------
    // Bloques 6,25,63,10 en t=0 y 112,18,50,37 en t=2 → pistas 0,3,7,1 y 14,2,6,4.
    // Cada petición tarda 1 instante; moverse no cuesta tiempo.
    private static List<DiskRequest> Miudino() => Req((0, 0), (3, 0), (7, 0), (1, 0), (14, 2), (2, 2), (6, 2), (4, 2));

    [Fact]
    public void Miudino_SSTF()
    {
        var r = Run("SSTF", 0, Miudino(), 0, 14, "up", 0, 1);
        Assert.Equal(new[] { 0, 1, 2, 3, 4, 6, 7, 14 }, r.ProcessingOrder);
        Assert.Equal(14, r.TotalHeadMovement);
    }

    [Fact]
    public void Miudino_FLOOK()
    {
        var r = Run("F-LOOK", 0, Miudino(), 0, 14, "up", 0, 1);
        Assert.Equal(new[] { 0, 1, 3, 7, 14, 6, 4, 2 }, r.ProcessingOrder);
        Assert.Equal(26, r.TotalHeadMovement);
    }

    // ---------- 2. Mira quien baila (200 pistas, 20 bloques/pista) ----------
    // Cabezal en la pista 176 (bloque 3520) bajando, 1 instante por petición.
    private static List<DiskRequest> MiraQuienBaila() => Req(
        (10, 0), (52, 0), (181, 0), (142, 0),
        (15, 1), (130, 1), (90, 1), (148, 1),
        (60, 7), (5, 7), (172, 7), (12, 7));

    [Fact]
    public void MiraQuienBaila_FLOOK()
    {
        var r = Run("F-LOOK", 176, MiraQuienBaila(), 0, 199, "down", 0, 1);
        Assert.Equal(new[] { 142, 52, 10, 181, 148, 130, 90, 15, 12, 5, 60, 172 }, r.ProcessingOrder);
        Assert.Equal(680, r.TotalHeadMovement);
    }

    [Fact]
    public void MiraQuienBaila_LOOK3()
    {
        var r = Run("LOOK-N", 176, MiraQuienBaila(), 0, 199, "down", 0, 1, 3);
        Assert.Equal(new[] { 52, 10, 181, 142, 130, 15, 90, 148, 172, 60, 5, 12 }, r.ProcessingOrder);
        Assert.Equal(834, r.TotalHeadMovement);
    }

    // ---------- 3. Cuarta dosis (pistas 1..128, 0,1 por pista) ----------
    [Fact]
    public void CuartaDosis_CSCAN()
    {
        var reqs = Req((7, 0), (33, 0), (114, 0), (89, 0), (10, 14), (82, 17),
                       (57, 23), (93, 23), (38, 23), (4, 38), (108, 38), (9, 42));
        var r = Run("C-SCAN", 111, reqs, 1, 128, "up", 0.1, 0);
        Assert.Equal(new[] { 114, 7, 10, 33, 82, 89, 93, 4, 38, 57, 108, 9 }, r.ProcessingOrder);
        Assert.Equal(660, r.TotalHeadMovement);
        Assert.Equal(66, r.TotalTime, 6);
    }

    // ---------- 4. Ola de sensaciones (pistas 1..128, 0,1 por pista) ----------
    [Fact]
    public void OlaDeSensaciones_CSCAN()
    {
        var reqs = Req((70, 0), (2, 0), (21, 0), (15, 24), (69, 24), (126, 24), (20, 24),
                       (127, 35), (9, 35), (72, 35));
        var r = Run("C-SCAN", 30, reqs, 1, 128, "up", 0.1, 0);
        Assert.Equal(new[] { 70, 2, 21, 69, 126, 127, 9, 15, 20, 72 }, r.ProcessingOrder);
        Assert.Equal(550, r.TotalHeadMovement);
        Assert.Equal(55, r.TotalTime, 6);
    }

    // ---------- Libro 1. Pkioto 2010 (pistas 1..512, desde la 300 subiendo) ----------
    private static List<DiskRequest> Pkioto() => Req((45, 0), (90, 0), (130, 0), (200, 0), (223, 0),
        (415, 0), (133, 0), (22, 0), (50, 0), (160, 0));

    [Fact]
    public void Pkioto_SSTF()
    {
        var r = Run("SSTF", 300, Pkioto(), 1, 512, "up", 1, 0);
        Assert.Equal(new[] { 223, 200, 160, 133, 130, 90, 50, 45, 22, 415 }, r.ProcessingOrder);
        Assert.Equal(671, r.TotalHeadMovement);
    }

    [Fact]
    public void Pkioto_LOOK()
    {
        var r = Run("LOOK", 300, Pkioto(), 1, 512, "up", 1, 0);
        Assert.Equal(new[] { 415, 223, 200, 160, 133, 130, 90, 50, 45, 22 }, r.ProcessingOrder);
        Assert.Equal(508, r.TotalHeadMovement);
    }

    [Fact]
    public void Pkioto_CSCAN()
    {
        var r = Run("C-SCAN", 300, Pkioto(), 1, 512, "up", 1, 0);
        Assert.Equal(new[] { 415, 22, 45, 50, 90, 130, 133, 160, 200, 223 }, r.ProcessingOrder);
        Assert.Equal(945, r.TotalHeadMovement);
    }

    // ---------- Libro 2. Uhutube (5 instantes por petición, desde la 10 subiendo) ----------
    private static List<DiskRequest> Uhutube() => Req((10, 0), (19, 1), (3, 2), (14, 3), (12, 6), (9, 7));

    [Fact]
    public void Uhutube_LOOK()
    {
        var r = Run("LOOK", 10, Uhutube(), 0, 199, "up", 0, 5);
        Assert.Equal(new[] { 10, 14, 19, 12, 9, 3 }, r.ProcessingOrder);
        Assert.Equal(25, r.TotalHeadMovement);
    }

    [Fact]
    public void Uhutube_FLOOK()
    {
        var r = Run("F-LOOK", 10, Uhutube(), 0, 199, "up", 0, 5);
        Assert.Equal(new[] { 10, 14, 19, 3, 9, 12 }, r.ProcessingOrder);
        Assert.Equal(34, r.TotalHeadMovement);
    }

    // ---------- Libro 3. El decente (10 sect/pista, 100 cilindros, 2 caras, bloque 1 KB) ----------
    private static readonly DiskSpecs DecenteSpecs = new(10, 100, 2, 512, 1024);

    [Fact]
    public void ElDecente_BloquesAPistas()
    {
        var calc = new DiskCalculationService();
        Assert.Equal(10, calc.CalculateBlocksPerCylinder(DecenteSpecs));
        Assert.Equal(new[] { 75, 43, 28, 17, 66, 82 },
            calc.BlocksToTracks(new List<int> { 754, 433, 285, 176, 667, 827 }, DecenteSpecs));
    }

    private static List<DiskRequest> Decente() => Req((75, 0), (43, 0), (28, 0), (17, 0), (66, 0), (82, 0));

    [Theory]
    [InlineData("SSTF", new[] { 43, 28, 17, 66, 75, 82 }, 98)]
    [InlineData("SCAN", new[] { 66, 75, 82, 43, 28, 17 }, 131)]
    [InlineData("LOOK", new[] { 66, 75, 82, 43, 28, 17 }, 97)]
    public void ElDecente_Algoritmos(string alg, int[] order, int total)
    {
        var r = Run(alg, 50, Decente(), 0, 99, "up", 1, 0);
        Assert.Equal(order, r.ProcessingOrder);
        Assert.Equal(total, r.TotalHeadMovement);
    }

    [Fact]
    public void ElDecente_TiempoDeAcceso_SectoresEnParalelo()
    {
        // 98 pistas × 1 ms + 6 × latencia (30 ms) + 6 × transferencia (1/10 de vuelta = 6 ms) = 314 ms.
        // (La solución oficial escribe 316 por un error al sumar: sus propios sumandos dan 314.)
        var calc = new DiskCalculationService();
        var time = new TimeSpecs(1.0, 1000, calc.CalculateSectorsPerBlock(DecenteSpecs)) { SectorsReadInParallel = true };
        var r = calc.CalculateAccessTime(98, 6, time, DecenteSpecs);
        Assert.Equal(98, r.SeekTimeMs, 6);
        Assert.Equal(180, r.LatencyTimeMs, 6);
        Assert.Equal(36, r.TransferTimeMs, 6);
        Assert.Equal(314, r.TotalTimeMs, 6);
    }

    // ---------- Tabla paso a paso ----------

    [Fact]
    public void Tabla_MiraQuienBaila_FLOOK_ComoLaSolucion()
    {
        var reqs = MiraQuienBaila();
        var r = Run("F-LOOK", 176, reqs, 0, 199, "down", 0, 1);
        var rows = TraceBuilder.Build(r, reqs, 0, 1, out var end);
        Assert.Equal("10, 52, 181, 142", rows[0].Pending);
        Assert.Equal(0, rows[0].Instant);
        Assert.Equal((176, 142, 34), (rows[0].From, rows[0].To, rows[0].Distance));
        Assert.Equal("10, 52, 181, 15, 130, 90, 148", rows[1].Pending);
        Assert.Equal(1, rows[1].Instant);
        Assert.Equal("15, 60, 5, 172, 12", rows[7].Pending);
        Assert.Equal(680, rows[^1].Accumulated);
        Assert.Equal(12, end);
    }

    [Fact]
    public void Tabla_CuartaDosis_CSCAN_ComoLaSolucion()
    {
        var reqs = Req((7, 0), (33, 0), (114, 0), (89, 0), (10, 14), (82, 17),
                       (57, 23), (93, 23), (38, 23), (4, 38), (108, 38), (9, 42));
        var r = Run("C-SCAN", 111, reqs, 1, 128, "up", 0.1, 0);
        var rows = TraceBuilder.Build(r, reqs, 0.1, 0, out var end);
        Assert.Equal("7, 33, 114, 89", rows[0].Pending);
        Assert.Equal((114, 128), (rows[1].From, rows[1].To));      // al extremo, sin atender
        Assert.False(rows[1].ServesRequest);
        Assert.Equal((128, 1, 127), (rows[2].From, rows[2].To, rows[2].Distance)); // retorno
        Assert.Equal(14.4, rows[3].Instant, 6);
        Assert.Equal("7, 33, 89, 10", rows[3].Pending);
        Assert.Equal(66, end, 6);
    }


    [Fact]
    public void Tabla_TiempoFinal_CoincideConElAlgoritmo()
    {
        var casos = new (string alg, int start, List<DiskRequest> reqs, int min, int max, string dir, double pt, double pr, int n)[]
        {
            ("SSTF", 0, Miudino(), 0, 14, "up", 0, 1, 2),
            ("F-LOOK", 0, Miudino(), 0, 14, "up", 0, 1, 2),
            ("F-LOOK", 176, MiraQuienBaila(), 0, 199, "down", 0, 1, 2),
            ("LOOK-N", 176, MiraQuienBaila(), 0, 199, "down", 0, 1, 3),
            ("LOOK", 10, Uhutube(), 0, 199, "up", 0, 5, 2),
            ("F-LOOK", 10, Uhutube(), 0, 199, "up", 0, 5, 2),
            ("C-SCAN", 300, Pkioto(), 1, 512, "up", 1, 0, 2),
        };
        foreach (var c in casos)
        {
            var r = Run(c.alg, c.start, c.reqs, c.min, c.max, c.dir, c.pt, c.pr, c.n);
            var rows = TraceBuilder.Build(r, c.reqs, c.pt, c.pr, out var end);
            Assert.Equal(r.TotalHeadMovement, rows.Count == 0 ? 0 : rows[^1].Accumulated);
            Assert.True(Math.Abs(r.TotalTime - end) < 1e-6, $"{c.alg}: algoritmo {r.TotalTime} vs tabla {end}");
        }
    }

    // ---------- 5. Diagnóstico mental (pistas 1..360, 0,2 por pista) ----------
    [Fact]
    public void DiagnosticoMental_SCAN()
    {
        var reqs = Req((3, 0), (355, 0), (45, 0), (142, 9), (140, 9), (47, 9),
                       (356, 28.2), (350, 28.2), (85, 71), (90, 71), (40, 71), (30, 71));
        var r = Run("SCAN", 2, reqs, 1, 360, "down", 0.2, 0);
        Assert.Equal(new[] { 3, 45, 47, 140, 142, 350, 355, 356, 90, 85, 40, 30 }, r.ProcessingOrder);
        Assert.Equal(690, r.TotalHeadMovement);
        Assert.Equal(138, r.TotalTime, 6);
    }
}
