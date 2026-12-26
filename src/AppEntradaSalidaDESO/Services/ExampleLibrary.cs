using System;
using System.Collections.Generic;
using AppEntradaSalidaDESO.Models;

namespace AppEntradaSalidaDESO.Services
{
    /// <summary>Ejercicios resueltos del libro de problemas del Tema 4, listos para cargar.</summary>
    public static class ExampleLibrary
    {
        public record Example(string Name, string Description, Func<ExerciseState> Build)
        {
            public override string ToString() => Name;
        }

        public static IReadOnlyList<Example> All { get; } = new List<Example>
        {
            new("Pkioto 2010", "SSTF, C-SCAN y LOOK con 10 peticiones de pistas (solución: 671, 945 y 508 pistas)", Pkioto),
            new("Uhutube", "LOOK y F-LOOK con llegadas y 5 instantes por petición (solución: 25 y 34 pistas)", Uhutube),
            new("El decente", "Bloques a pistas, SSTF/SCAN/LOOK y tiempo de acceso con sectores leídos en paralelo", ElDecente),
            new("Miudiño", "Bloques a pistas, SSTF y F-LOOK, 1 instante por petición (solución: 14 y 26 pistas)", Miudino),
            new("Mira quién baila", "F-LOOK y LOOK-3 con bloques y llegadas (solución: 680 y 834 pistas)", MiraQuienBaila),
            new("Cuarta dosis", "C-SCAN con bloques, pistas desde la 1 y 0,1 por pista (solución: 660 pistas, 66 instantes)", CuartaDosis),
            new("Ola de sensaciones", "C-SCAN con bloques, pistas desde la 1 y 0,1 por pista (solución: 550 pistas, 55 instantes)", OlaDeSensaciones),
            new("Diagnóstico mental", "SCAN con bloques, pistas desde la 1 y 0,2 por pista (solución: 690 pistas, 138 instantes)", DiagnosticoMental),
        };

        public static ExerciseState Pkioto() => new()
        {
            Title = "Pkioto 2010",
            Algorithm = "SSTF",
            Direction = "up",
            Requests = "45, 90, 130, 200, 223, 415, 133, 22, 50, 160",
            MinCylinder = 1, MaxCylinder = 512, InitialPosition = 300,
            TimePerTrack = 1, TimePerRequest = 0,
        };

        public static ExerciseState Uhutube() => new()
        {
            Title = "Uhutube",
            Algorithm = "LOOK",
            Direction = "up",
            Requests = "10:0, 19:1, 3:2, 14:3, 12:6, 9:7",
            MinCylinder = 0, MaxCylinder = 199, InitialPosition = 10,
            TimePerTrack = 0, TimePerRequest = 5,
        };

        public static ExerciseState ElDecente() => new()
        {
            Title = "El decente",
            Algorithm = "SSTF",
            Direction = "up",
            Requests = "754, 433, 285, 176, 667, 827",
            InputInBlocks = true, FirstTrack = 0,
            MinCylinder = 0, MaxCylinder = 99, InitialPosition = 50,
            TimePerTrack = 1, TimePerRequest = 0,
            UseAdvancedSpecs = true, Rpm = 1000,
            SectorsPerTrack = 10, Faces = 2, SectorSize = 512, BlockSize = 1024,
            SectorsReadInParallel = true,
        };

        public static ExerciseState Miudino() => new()
        {
            Title = "Miudiño",
            Algorithm = "SSTF",
            Direction = "up",
            Requests = "6:0, 25:0, 63:0, 10:0, 112:2, 18:2, 50:2, 37:2",
            InputInBlocks = true, FirstTrack = 0,
            SectorsPerTrack = 8, Faces = 1, SectorSize = 512, BlockSize = 512,
            MinCylinder = 0, MaxCylinder = 14, InitialPosition = 0,
            TimePerTrack = 0, TimePerRequest = 1,
        };

        public static ExerciseState MiraQuienBaila() => new()
        {
            Title = "Mira quién baila",
            Algorithm = "F-LOOK",
            Direction = "down",
            NStep = 3,
            Requests = "205:0, 1045:0, 3620:0, 2855:0, 313:1, 2600:1, 1801:1, 2965:1, 1215:7, 105:7, 3450:7, 243:7",
            InputInBlocks = true, BlocksPerCylinder = 20, FirstTrack = 0,
            InitialIsBlock = true, InitialPosition = 3520,
            MinCylinder = 0, MaxCylinder = 199,
            TimePerTrack = 0, TimePerRequest = 1,
        };

        public static ExerciseState CuartaDosis() => new()
        {
            Title = "Cuarta dosis",
            Algorithm = "C-SCAN",
            Direction = "up",
            Requests = "215:0, 1055:0, 3620:0, 2840:0, 303:14, 2600:17, 1819:23, 2961:23, 1201:23, 101:38, 3445:38, 259:42",
            InputInBlocks = true, FirstTrack = 1,
            SectorsPerTrack = 16, Faces = 4, SectorSize = 1024, BlockSize = 2048,
            InitialIsBlock = true, InitialPosition = 3520,
            MinCylinder = 1, MaxCylinder = 128,
            TimePerTrack = 0.1, TimePerRequest = 0,
        };

        public static ExerciseState OlaDeSensaciones() => new()
        {
            Title = "Ola de sensaciones",
            Algorithm = "C-SCAN",
            Direction = "up",
            Requests = "4427:0, 120:0, 1300:0, 955:24, 4400:24, 8002:24, 1253:24, 8109:35, 571:35, 4589:35",
            InputInBlocks = true, FirstTrack = 1,
            SectorsPerTrack = 64, Faces = 4, SectorSize = 2048, BlockSize = 8192,
            InitialIsBlock = true, InitialPosition = 1875,
            MinCylinder = 1, MaxCylinder = 128,
            TimePerTrack = 0.1, TimePerRequest = 0,
        };

        public static ExerciseState DiagnosticoMental() => new()
        {
            Title = "Diagnóstico mental",
            Algorithm = "SCAN",
            Direction = "down",
            Requests = "10:0, 1418:0, 179:0, 566:9, 556:9, 185:9, 1422:28.2, 1397:28.2, 336:71, 359:71, 156:71, 117:71",
            InputInBlocks = true, FirstTrack = 1,
            SectorsPerTrack = 8, Faces = 2, SectorSize = 256, BlockSize = 1024,
            InitialIsBlock = true, InitialPosition = 4,
            MinCylinder = 1, MaxCylinder = 360,
            TimePerTrack = 0.2, TimePerRequest = 0,
        };
    }
}
