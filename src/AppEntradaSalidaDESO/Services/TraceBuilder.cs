using System;
using System.Collections.Generic;
using System.Linq;
using AppEntradaSalidaDESO.Models;

namespace AppEntradaSalidaDESO.Services
{
    /// <summary>Una fila de la tabla paso a paso, con las columnas de las soluciones de clase.</summary>
    public record TraceRow(
        int Step,
        double Instant,
        string Pending,
        int From,
        int To,
        int Distance,
        int Accumulated,
        string Direction,
        bool ServesRequest,
        string Note);

    /// <summary>
    /// Reconstruye la tabla "Instante | Pendientes | Actual | Siguiente | Recorridas" a partir del resultado
    /// de cualquier algoritmo. Los pendientes son las peticiones que han llegado y aún no se han atendido
    /// en el instante de cada decisión (incluida la que se va a atender), en orden de llegada.
    /// </summary>
    public static class TraceBuilder
    {
        public static List<TraceRow> Build(ExerciseResult result, IReadOnlyList<DiskRequest> requests,
            double timePerTrack, double timePerRequest, out double finalTime)
        {
            var rows = new List<TraceRow>();
            var unserved = requests.OrderBy(r => r.ArrivalTime).ThenBy(r => r.OriginalIndex).ToList();
            var order = result.ProcessingOrder;
            int k = 0;
            double t = 0;
            int acc = 0;
            int n = 1;
            const double eps = 1e-9;

            foreach (var step in result.DetailedSteps)
            {
                bool serves = k < order.Count && order[k] == step.To;
                // Pasos "de relleno" (estado inicial) que no mueven ni atienden nada
                if (!serves && step.Distance == 0 && step.From == step.To) continue;

                if (serves)
                {
                    // Si el disco estaba parado esperando, se salta hasta que llega la petición
                    bool anyArrived = unserved.Any(r => r.ArrivalTime <= t + eps);
                    if (!anyArrived)
                    {
                        var target = unserved.FirstOrDefault(r => r.Position == step.To);
                        if (target != null) t = Math.Max(t, target.ArrivalTime);
                    }
                }

                var pending = unserved.Where(r => r.ArrivalTime <= t + eps).Select(r => r.Position).ToList();
                acc += step.Distance;
                string dir = step.To > step.From ? "↑" : step.To < step.From ? "↓" : "—";
                string note = serves ? "" : (step.Distance > 0 ? "sin atender (extremo / retorno)" : "");
                rows.Add(new TraceRow(n++, t, string.Join(", ", pending), step.From, step.To, step.Distance, acc, dir, serves, note));

                t += step.Distance * timePerTrack;
                if (serves)
                {
                    t += timePerRequest;
                    var done = unserved.FirstOrDefault(r => r.Position == step.To && r.ArrivalTime <= t + eps)
                               ?? unserved.FirstOrDefault(r => r.Position == step.To);
                    if (done != null) unserved.Remove(done);
                    k++;
                }
            }

            finalTime = t;
            return rows;
        }
    }
}
