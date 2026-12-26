using System.Collections.Generic;

namespace AppEntradaSalidaDESO.Models
{
    /// <summary>
    /// Todos los datos de un ejercicio tal y como se introducen en la ventana.
    /// Se usa para los ejemplos precargados y para guardar/abrir ejercicios (.plan).
    /// </summary>
    public class ExerciseState
    {
        public string Title { get; set; } = "Nuevo ejercicio";
        public string Algorithm { get; set; } = "FCFS";
        public string Direction { get; set; } = "up";
        public int NStep { get; set; } = 2;

        // Peticiones
        /// <summary>Valores separados por comas; cada uno puede llevar su instante de llegada: "215:0, 303:14.5".</summary>
        public string Requests { get; set; } = "";
        public bool IsDynamicArrivals { get; set; }
        public List<DiskRequestGroup> ArrivalGroups { get; set; } = new();

        // Bloques → pistas
        public bool InputInBlocks { get; set; }
        /// <summary>Bloques por cilindro (0 = se calculan con la geometría).</summary>
        public double BlocksPerCylinder { get; set; }
        public int FirstTrack { get; set; }
        public bool InitialIsBlock { get; set; }

        // Disco
        public int MinCylinder { get; set; } = 0;
        public int MaxCylinder { get; set; } = 199;
        public int InitialPosition { get; set; } = 50;

        // Tiempos
        public double TimePerTrack { get; set; } = 1.0;
        public double TimePerRequest { get; set; } = 0.0;

        // Geometría y tiempos de acceso
        public bool UseAdvancedSpecs { get; set; }
        public int Rpm { get; set; } = 7200;
        public int SectorsPerTrack { get; set; } = 32;
        public int Faces { get; set; } = 1;
        public int SectorSize { get; set; } = 512;
        public int BlockSize { get; set; } = 512;
        public bool SectorsReadInParallel { get; set; }
    }
}
