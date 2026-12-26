using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using AppEntradaSalidaDESO.Converters;
using AppEntradaSalidaDESO.Models;

namespace AppEntradaSalidaDESO.Services
{
    /// <summary>Peticiones ya convertidas a pistas, listas para los algoritmos.</summary>
    public class PreparedExercise
    {
        public List<DiskRequest> Requests { get; } = new();
        public int InitialTrack { get; set; }
        public double BlocksPerCylinder { get; set; }
        public List<string> ConversionLines { get; } = new();
    }

    /// <summary>
    /// Lee las peticiones de la ventana (pistas o bloques, con o sin instante de llegada),
    /// las convierte a pistas y guarda/abre ejercicios.
    /// </summary>
    public static class ExerciseService
    {
        private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
        private static readonly DiskCalculationService Calc = new();

        public static double EffectiveBlocksPerCylinder(ExerciseState s)
            => s.BlocksPerCylinder > 0 ? s.BlocksPerCylinder : Calc.BlocksPerCylinder(s.SectorsPerTrack, s.Faces, s.SectorSize, s.BlockSize);

        /// <summary>
        /// Prepara el ejercicio: lee los valores, convierte bloques a pistas y valida límites.
        /// Devuelve null y rellena <paramref name="errors"/> si algo no cuadra.
        /// </summary>
        public static PreparedExercise? Prepare(ExerciseState s, List<string> errors)
        {
            var p = new PreparedExercise();
            var raw = new List<(long value, double time)>();

            if (s.IsDynamicArrivals)
            {
                foreach (var g in s.ArrivalGroups.OrderBy(g => g.ArrivalTime))
                    foreach (var part in (g.TracksInput ?? "").Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (long.TryParse(part, out var v)) raw.Add((v, g.ArrivalTime));
                        else errors.Add($"'{part}': no es un número");
                    }
            }
            else
            {
                foreach (var part in (s.Requests ?? "").Split(new[] { ',', ';', ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    var seg = part.Split(':');
                    if (!long.TryParse(seg[0], out var v)) { errors.Add($"'{part}': no es un número"); continue; }
                    double t = 0;
                    if (seg.Length > 1 && !NumberParsing.TryParse(seg[1], out t)) { errors.Add($"'{part}': instante de llegada no válido"); continue; }
                    raw.Add((v, t));
                }
            }

            if (raw.Count == 0 && errors.Count == 0) errors.Add("Introduce al menos una petición.");
            if (errors.Count > 0) return null;

            double bpc = 0;
            if (s.InputInBlocks || s.InitialIsBlock)
            {
                bpc = EffectiveBlocksPerCylinder(s);
                if (bpc <= 0)
                {
                    errors.Add("Para convertir bloques a pistas indica los bloques por cilindro o la geometría (sectores/pista, caras, tamaño de sector y de bloque).");
                    return null;
                }
                p.BlocksPerCylinder = bpc;
                if (s.BlocksPerCylinder <= 0)
                    p.ConversionLines.Add($"Bloques por cilindro = {s.SectorsPerTrack} sectores/pista × {s.Faces} caras × {s.SectorSize} B / {s.BlockSize} B = {bpc:0.##}");
                else
                    p.ConversionLines.Add($"Bloques por cilindro = {bpc:0.##}");
                p.ConversionLines.Add($"Pista = ⌊bloque / {bpc:0.##}⌋ + {s.FirstTrack}");
            }

            int Track(long v) => Calc.BlockToTrack(v, bpc, s.FirstTrack);

            p.InitialTrack = s.InitialPosition;
            if (s.InitialIsBlock)
            {
                p.InitialTrack = Track(s.InitialPosition);
                p.ConversionLines.Add($"Posición inicial: bloque {s.InitialPosition} → pista {p.InitialTrack}");
            }

            int order = 1;
            var conv = new List<string>();
            foreach (var (v, t) in raw)
            {
                int track = s.InputInBlocks ? Track(v) : (int)v;
                if (s.InputInBlocks) conv.Add($"{v}→{track}");
                p.Requests.Add(new DiskRequest(track, order++, t));
            }
            if (conv.Count > 0) p.ConversionLines.Add("Bloques → pistas: " + string.Join(", ", conv));

            if (p.InitialTrack < s.MinCylinder || p.InitialTrack > s.MaxCylinder)
                errors.Add($"La posición inicial (pista {p.InitialTrack}) está fuera de los límites {s.MinCylinder}-{s.MaxCylinder}.");
            foreach (var r in p.Requests.Where(r => r.Position < s.MinCylinder || r.Position > s.MaxCylinder).Take(3))
                errors.Add($"La petición a la pista {r.Position} está fuera de los límites {s.MinCylinder}-{s.MaxCylinder}.");

            return errors.Count > 0 ? null : p;
        }

        public static void Save(ExerciseState s, string path) => File.WriteAllText(path, JsonSerializer.Serialize(s, Json), Encoding.UTF8);

        public static ExerciseState Load(string path)
            => JsonSerializer.Deserialize<ExerciseState>(File.ReadAllText(path), Json)
               ?? throw new InvalidDataException("El fichero no contiene un ejercicio.");
    }
}
