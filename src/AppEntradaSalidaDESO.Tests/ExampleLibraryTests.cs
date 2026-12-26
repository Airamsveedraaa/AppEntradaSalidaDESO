using System.IO;
using AppEntradaSalidaDESO.Models;
using AppEntradaSalidaDESO.Services;

namespace AppEntradaSalidaDESO.Tests;

/// <summary>Los ejemplos precargados, de principio a fin (bloques → pistas → algoritmo), dan lo de la solución.</summary>
public class ExampleLibraryTests
{
    private static ExerciseResult RunExample(ExerciseState s, string? alg = null)
    {
        var errors = new List<string>();
        var p = ExerciseService.Prepare(s, errors);
        Assert.True(p != null, string.Join("; ", errors));
        return new AlgorithmService().GetAlgorithm(alg ?? s.Algorithm)!
            .Execute(p!.InitialTrack, p.Requests, s.MinCylinder, s.MaxCylinder, s.Direction, s.TimePerTrack, s.TimePerRequest, s.NStep);
    }

    [Theory]
    [InlineData("Pkioto 2010", "SSTF", 671)]
    [InlineData("Pkioto 2010", "C-SCAN", 945)]
    [InlineData("Pkioto 2010", "LOOK", 508)]
    [InlineData("Uhutube", "LOOK", 25)]
    [InlineData("Uhutube", "F-LOOK", 34)]
    [InlineData("El decente", "SSTF", 98)]
    [InlineData("El decente", "SCAN", 131)]
    [InlineData("El decente", "LOOK", 97)]
    [InlineData("Miudiño", "SSTF", 14)]
    [InlineData("Miudiño", "F-LOOK", 26)]
    [InlineData("Mira quién baila", "F-LOOK", 680)]
    [InlineData("Mira quién baila", "LOOK-N", 834)]
    [InlineData("Cuarta dosis", "C-SCAN", 660)]
    [InlineData("Ola de sensaciones", "C-SCAN", 550)]
    [InlineData("Diagnóstico mental", "SCAN", 690)]
    public void Ejemplo_DaLasPistasDeLaSolucion(string name, string alg, int tracks)
    {
        var ex = ExampleLibrary.All.Single(e => e.Name == name);
        Assert.Equal(tracks, RunExample(ex.Build(), alg).TotalHeadMovement);
    }

    [Theory]
    [InlineData("Cuarta dosis", 66)]
    [InlineData("Ola de sensaciones", 55)]
    [InlineData("Diagnóstico mental", 138)]
    public void Ejemplo_DaElTiempoDeLaSolucion(string name, double time)
    {
        var ex = ExampleLibrary.All.Single(e => e.Name == name);
        Assert.Equal(time, RunExample(ex.Build()).TotalTime, 6);
    }

    [Fact]
    public void GuardarYAbrir_ConservaElEjercicio()
    {
        var path = Path.Combine(Path.GetTempPath(), $"prueba_{Guid.NewGuid():N}.plan");
        try
        {
            var s = ExampleLibrary.CuartaDosis();
            ExerciseService.Save(s, path);
            var back = ExerciseService.Load(path);
            Assert.Equal(s.Requests, back.Requests);
            Assert.Equal(s.FirstTrack, back.FirstTrack);
            Assert.Equal(s.TimePerTrack, back.TimePerTrack);
            Assert.Equal(660, RunExample(back).TotalHeadMovement);
        }
        finally { File.Delete(path); }
    }
}
