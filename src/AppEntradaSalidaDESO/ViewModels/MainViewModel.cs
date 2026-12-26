using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AppEntradaSalidaDESO.Models;
using AppEntradaSalidaDESO.Services;
using Microsoft.Win32;

namespace AppEntradaSalidaDESO.ViewModels
{
    /// <summary>Fila de la comparativa de algoritmos.</summary>
    public record ComparisonRow(string Algorithm, string Sequence, int Tracks, double Time, bool IsBest);

    public partial class MainViewModel : ObservableObject
    {
        private readonly AlgorithmService _algorithmService;
        private readonly DiskCalculationService _calculationService;

        // ---------------- ejercicio ----------------
        [ObservableProperty] private string _exerciseTitle = "Nuevo ejercicio";
        [ObservableProperty] private ObservableCollection<string> _algorithms;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ExecuteCommand))]
        [NotifyCanExecuteChangedFor(nameof(CompareCommand))]
        private string? _selectedAlgorithmName;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ExecuteCommand))]
        [NotifyCanExecuteChangedFor(nameof(CompareCommand))]
        private string _requestsInput = string.Empty;

        [ObservableProperty] private int _initialPosition = 50;
        [ObservableProperty] private int _minCylinder = 0;
        [ObservableProperty] private int _maxCylinder = 199;
        [ObservableProperty] private bool _isDirectionRequired;
        [ObservableProperty] private string _selectedDirection = "up";
        [ObservableProperty] private int _nStep = 2;

        // Bloques → pistas
        [ObservableProperty] private bool _inputInBlocks;
        [ObservableProperty] private double _blocksPerCylinderInput;
        [ObservableProperty] private bool _isFirstTrackOne;
        [ObservableProperty] private bool _initialIsBlock;

        // Tiempos
        [ObservableProperty] private double _timePerTrack = 1.0;
        [ObservableProperty] private double _timePerRequest = 0.0;

        // Geometría / tiempo de acceso
        [ObservableProperty] private bool _useAdvancedSpecs = false;
        [ObservableProperty] private int _sectorsPerTrack = 32;
        [ObservableProperty] private int _faces = 1;
        [ObservableProperty] private int _sectorSize = 512;
        [ObservableProperty] private int _blockSize = 512;
        [ObservableProperty] private int _rpm = 7200;
        [ObservableProperty] private bool _sectorsReadInParallel;

        // Llegadas por grupos
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ExecuteCommand))]
        [NotifyCanExecuteChangedFor(nameof(CompareCommand))]
        private bool _isDynamicArrivals;
        [ObservableProperty] private ObservableCollection<DiskRequestGroup> _arrivalGroups = new();
        [ObservableProperty] private double _newArrivalInstant;
        [ObservableProperty] private string _newArrivalTracks = string.Empty;

        // ---------------- resultados ----------------
        [ObservableProperty] private string _resultOutput = string.Empty;
        [ObservableProperty] private string _warningMessage = string.Empty;
        [ObservableProperty] private ExerciseResult? _currentResult;
        [ObservableProperty] private ObservableCollection<TraceRow> _stepsTable = new();
        [ObservableProperty] private List<AlgorithmStep>? _visualizationSteps;
        [ObservableProperty] private int _graphMinTrack;
        [ObservableProperty] private int _graphMaxTrack = 199;
        [ObservableProperty] private ObservableCollection<ComparisonRow> _comparisonRows = new();
        [ObservableProperty] private string _comparisonSummary = string.Empty;
        [ObservableProperty] private int _selectedResultTab;
        [ObservableProperty] private string _status = string.Empty;

        [ObservableProperty] private ExampleLibrary.Example? _selectedExample;
        public IReadOnlyList<ExampleLibrary.Example> Examples => ExampleLibrary.All;

        public List<string> AlgorithmNames => _algorithmService.GetAlgorithmNames().ToList();
        public bool IsScanNSelected => SelectedAlgorithmName == "SCAN-N" || SelectedAlgorithmName == "LOOK-N";
        public bool ShowGeometry => InputInBlocks || InitialIsBlock || UseAdvancedSpecs;
        public string BlocksPerCylinderInfo
        {
            get
            {
                double g = _calculationService.BlocksPerCylinder(SectorsPerTrack, Faces, SectorSize, BlockSize);
                if (BlocksPerCylinderInput > 0) return $"Se usan {BlocksPerCylinderInput:0.##} bloques por cilindro (los indicados).";
                return g > 0
                    ? $"Con la geometría: {SectorsPerTrack} × {Faces} × {SectorSize} B / {BlockSize} B = {g:0.##} bloques por cilindro"
                    : "Rellena la geometría o los bloques por cilindro.";
            }
        }

        public MainViewModel()
        {
            _algorithmService = new AlgorithmService();
            _calculationService = new DiskCalculationService();
            Algorithms = new ObservableCollection<string>(_algorithmService.GetAlgorithmNames());
            SelectedAlgorithmName = Algorithms.FirstOrDefault();
            ArrivalGroups.Add(new DiskRequestGroup(0.0, ""));
        }

        // ---------------- cambios ----------------
        partial void OnSelectedAlgorithmNameChanged(string? value)
        {
            if (value != null)
            {
                var alg = _algorithmService.GetAlgorithm(value);
                IsDirectionRequired = alg?.RequiresDirection ?? false;
                OnPropertyChanged(nameof(IsScanNSelected));
            }
        }

        partial void OnInputInBlocksChanged(bool value) => OnPropertyChanged(nameof(ShowGeometry));
        partial void OnInitialIsBlockChanged(bool value) => OnPropertyChanged(nameof(ShowGeometry));
        partial void OnUseAdvancedSpecsChanged(bool value) => OnPropertyChanged(nameof(ShowGeometry));
        partial void OnSectorsPerTrackChanged(int value) => OnPropertyChanged(nameof(BlocksPerCylinderInfo));
        partial void OnFacesChanged(int value) => OnPropertyChanged(nameof(BlocksPerCylinderInfo));
        partial void OnSectorSizeChanged(int value) => OnPropertyChanged(nameof(BlocksPerCylinderInfo));
        partial void OnBlockSizeChanged(int value) => OnPropertyChanged(nameof(BlocksPerCylinderInfo));
        partial void OnBlocksPerCylinderInputChanged(double value) => OnPropertyChanged(nameof(BlocksPerCylinderInfo));

        // ---------------- llegadas por grupos ----------------
        [RelayCommand]
        private void AddArrivalGroup()
        {
            if (!string.IsNullOrWhiteSpace(NewArrivalTracks))
            {
                ArrivalGroups.Add(new DiskRequestGroup(NewArrivalInstant, NewArrivalTracks));
                NewArrivalTracks = string.Empty;
                ExecuteCommand.NotifyCanExecuteChanged();
                CompareCommand.NotifyCanExecuteChanged();
            }
        }

        [RelayCommand]
        private void RemoveArrivalGroup(DiskRequestGroup group)
        {
            if (ArrivalGroups.Contains(group))
            {
                ArrivalGroups.Remove(group);
                ExecuteCommand.NotifyCanExecuteChanged();
                CompareCommand.NotifyCanExecuteChanged();
            }
        }

        // ---------------- estado del ejercicio ----------------
        public ExerciseState ToState() => new()
        {
            Title = ExerciseTitle,
            Algorithm = SelectedAlgorithmName ?? "FCFS",
            Direction = SelectedDirection ?? "up",
            NStep = NStep,
            Requests = RequestsInput,
            IsDynamicArrivals = IsDynamicArrivals,
            ArrivalGroups = ArrivalGroups.Where(g => !string.IsNullOrWhiteSpace(g.TracksInput)).ToList(),
            InputInBlocks = InputInBlocks,
            BlocksPerCylinder = BlocksPerCylinderInput,
            FirstTrack = IsFirstTrackOne ? 1 : 0,
            InitialIsBlock = InitialIsBlock,
            MinCylinder = MinCylinder,
            MaxCylinder = MaxCylinder,
            InitialPosition = InitialPosition,
            TimePerTrack = TimePerTrack,
            TimePerRequest = TimePerRequest,
            UseAdvancedSpecs = UseAdvancedSpecs,
            Rpm = Rpm,
            SectorsPerTrack = SectorsPerTrack,
            Faces = Faces,
            SectorSize = SectorSize,
            BlockSize = BlockSize,
            SectorsReadInParallel = SectorsReadInParallel,
        };

        public void ApplyState(ExerciseState s)
        {
            ExerciseTitle = s.Title;
            SelectedAlgorithmName = Algorithms.Contains(s.Algorithm) ? s.Algorithm : Algorithms.FirstOrDefault();
            SelectedDirection = s.Direction == "down" ? "down" : "up";
            NStep = s.NStep;
            RequestsInput = s.Requests ?? "";
            ArrivalGroups = new ObservableCollection<DiskRequestGroup>(s.ArrivalGroups ?? new());
            if (ArrivalGroups.Count == 0) ArrivalGroups.Add(new DiskRequestGroup(0.0, ""));
            IsDynamicArrivals = s.IsDynamicArrivals;
            InputInBlocks = s.InputInBlocks;
            BlocksPerCylinderInput = s.BlocksPerCylinder;
            IsFirstTrackOne = s.FirstTrack == 1;
            InitialIsBlock = s.InitialIsBlock;
            MinCylinder = s.MinCylinder;
            MaxCylinder = s.MaxCylinder;
            InitialPosition = s.InitialPosition;
            TimePerTrack = s.TimePerTrack;
            TimePerRequest = s.TimePerRequest;
            UseAdvancedSpecs = s.UseAdvancedSpecs;
            Rpm = s.Rpm;
            SectorsPerTrack = s.SectorsPerTrack;
            Faces = s.Faces;
            SectorSize = s.SectorSize;
            BlockSize = s.BlockSize;
            SectorsReadInParallel = s.SectorsReadInParallel;
            ClearResults();
        }

        private void ClearResults()
        {
            CurrentResult = null;
            ResultOutput = string.Empty;
            WarningMessage = string.Empty;
            StepsTable.Clear();
            VisualizationSteps = null;
            ComparisonRows.Clear();
            ComparisonSummary = string.Empty;
        }

        [RelayCommand]
        private void LoadExample()
        {
            if (SelectedExample == null) return;
            ApplyState(SelectedExample.Build());
            Status = $"Cargado «{SelectedExample.Name}»: {SelectedExample.Description}";
            if (ExecuteCommand.CanExecute(null)) Execute();
        }

        /// <summary>Carga un ejemplo por nombre (arranque con --ejemplo).</summary>
        public void LoadExampleByName(string name, string? algorithm)
        {
            var e = Examples.FirstOrDefault(x => x.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase));
            if (e == null) { Status = $"No existe el ejemplo «{name}»."; return; }
            SelectedExample = e;
            LoadExample();
            if (algorithm != null && Algorithms.Contains(algorithm))
            {
                SelectedAlgorithmName = algorithm;
                Execute();
            }
        }

        [RelayCommand]
        private void NewExercise()
        {
            ApplyState(new ExerciseState());
            SelectedExample = null;
            Status = "Ejercicio nuevo.";
        }

        [RelayCommand]
        private void Save()
        {
            var dlg = new SaveFileDialog
            {
                Filter = "Ejercicio de planificación (*.plan)|*.plan|JSON (*.json)|*.json",
                FileName = string.IsNullOrWhiteSpace(ExerciseTitle) ? "ejercicio" : ExerciseTitle
            };
            if (dlg.ShowDialog() != true) return;
            try
            {
                ExerciseService.Save(ToState(), dlg.FileName);
                Status = $"Guardado en {dlg.FileName}";
            }
            catch (Exception e) { MessageBox.Show(e.Message, "No se pudo guardar", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        [RelayCommand]
        private void Open()
        {
            var dlg = new OpenFileDialog { Filter = "Ejercicio de planificación (*.plan;*.json)|*.plan;*.json|Todos (*.*)|*.*" };
            if (dlg.ShowDialog() != true) return;
            try
            {
                ApplyState(ExerciseService.Load(dlg.FileName));
                Status = $"Abierto {dlg.FileName}";
            }
            catch (Exception e) { MessageBox.Show(e.Message, "No se pudo abrir", MessageBoxButton.OK, MessageBoxImage.Error); }
        }

        // ---------------- simulación ----------------
        private bool CanExecuteAlgorithm()
        {
            if (string.IsNullOrWhiteSpace(SelectedAlgorithmName)) return false;
            return IsDynamicArrivals ? ArrivalGroups.Any(g => !string.IsNullOrWhiteSpace(g.TracksInput)) : !string.IsNullOrWhiteSpace(RequestsInput);
        }

        private PreparedExercise? Prepare(out ExerciseState state)
        {
            state = ToState();
            var errors = new List<string>();
            var p = ExerciseService.Prepare(state, errors);
            if (p == null)
            {
                WarningMessage = string.Join("\n", errors);
                ResultOutput = "No se puede simular:\n- " + string.Join("\n- ", errors);
            }
            return p;
        }

        private ExerciseResult RunAlgorithm(string name, PreparedExercise p, ExerciseState s)
        {
            var algorithm = _algorithmService.GetAlgorithm(name) ?? throw new InvalidOperationException("Algoritmo no encontrado.");
            return algorithm.Execute(p.InitialTrack, p.Requests, s.MinCylinder, s.MaxCylinder, s.Direction, s.TimePerTrack, s.TimePerRequest, s.NStep);
        }

        [RelayCommand(CanExecute = nameof(CanExecuteAlgorithm))]
        private void Execute()
        {
            try
            {
                WarningMessage = string.Empty;
                var p = Prepare(out var s);
                if (p == null) return;

                var result = RunAlgorithm(SelectedAlgorithmName!, p, s);

                if (UseAdvancedSpecs)
                {
                    var specs = new DiskSpecs { SectorsPerTrack = SectorsPerTrack, Faces = Faces, SectorSize = SectorSize, BlockSize = BlockSize, Cylinders = MaxCylinder };
                    var timeSpecs = new TimeSpecs
                    {
                        SeekTimePerTrack = TimePerTrack,
                        RPM = Rpm,
                        SectorsPerBlock = _calculationService.CalculateSectorsPerBlock(specs),
                        SectorsReadInParallel = SectorsReadInParallel,
                    };
                    result.AccessTime = _calculationService.CalculateAccessTime(result.TotalHeadMovement, p.Requests.Count, timeSpecs, specs);
                }

                CurrentResult = result;
                var rows = TraceBuilder.Build(result, p.Requests, s.TimePerTrack, s.TimePerRequest, out _);
                StepsTable = new ObservableCollection<TraceRow>(rows);
                GraphMinTrack = s.MinCylinder;
                GraphMaxTrack = s.MaxCylinder;
                VisualizationSteps = GraphSteps(rows, result.AlgorithmName, s.Direction);
                ResultOutput = FormatResult(result, p, s);
                SelectedResultTab = 0;
                Status = $"{result.AlgorithmName}: {result.TotalHeadMovement} pistas recorridas.";
            }
            catch (Exception ex)
            {
                ResultOutput = $"Error inesperado: {ex.Message}";
            }
        }

        [RelayCommand(CanExecute = nameof(CanExecuteAlgorithm))]
        private void Compare()
        {
            try
            {
                WarningMessage = string.Empty;
                var p = Prepare(out var s);
                if (p == null) return;
                var results = new List<ExerciseResult>();
                foreach (var name in _algorithmService.GetAlgorithmNames())
                {
                    try { results.Add(RunAlgorithm(name, p, s)); }
                    catch { /* un algoritmo que falle no impide comparar los demás */ }
                }
                int best = results.Count == 0 ? 0 : results.Min(r => r.TotalHeadMovement);
                ComparisonRows = new ObservableCollection<ComparisonRow>(results
                    .OrderBy(r => r.TotalHeadMovement).ThenBy(r => r.TotalTime)
                    .Select(r => new ComparisonRow(r.AlgorithmName, string.Join(" → ", r.ProcessingOrder), r.TotalHeadMovement, r.TotalTime, r.TotalHeadMovement == best)));
                var winners = ComparisonRows.Where(r => r.IsBest).Select(r => r.Algorithm);
                string dirNote = $" (dirección inicial {(s.Direction == "up" ? "ascendente" : "descendente")} para los que la usan, N = {s.NStep} en SCAN-N/LOOK-N)";
                ComparisonSummary = $"Menos pistas recorridas: {string.Join(", ", winners)} con {best} pistas{dirNote}.";
                SelectedResultTab = 1;
                Status = "Comparativa calculada con los mismos datos para todos los algoritmos.";
            }
            catch (Exception ex)
            {
                ResultOutput = $"Error inesperado: {ex.Message}";
            }
        }

        /// <summary>Pasos para la gráfica, marcando idas al extremo y retornos circulares (C-SCAN / C-LOOK).</summary>
        private static List<AlgorithmStep> GraphSteps(List<TraceRow> rows, string algorithm, string direction)
        {
            bool circular = algorithm is "C-SCAN" or "C-LOOK";
            bool up = direction != "down";
            return rows.Select(r =>
            {
                bool against = up ? r.To < r.From : r.To > r.From;
                string kind = circular && against ? "jump" : r.ServesRequest ? "serve" : "limit";
                return new AlgorithmStep { From = r.From, To = r.To, Distance = r.Distance, Instant = r.Instant, Kind = kind };
            }).ToList();
        }

        private string FormatResult(ExerciseResult r, PreparedExercise p, ExerciseState s)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== {r.AlgorithmName} ===");
            foreach (var line in p.ConversionLines) sb.AppendLine(line);
            if (p.ConversionLines.Count > 0) sb.AppendLine();
            sb.AppendLine($"Posición inicial: pista {p.InitialTrack} · Límites: {s.MinCylinder} - {s.MaxCylinder}" +
                          (IsDirectionRequired ? $" · Dirección: {(s.Direction == "up" ? "ascendente (↑)" : "descendente (↓)")}" : ""));
            sb.AppendLine($"Secuencia atendida: {string.Join(" → ", r.ProcessingOrder)}");
            sb.AppendLine($"Total de pistas recorridas: {r.TotalHeadMovement}");
            if (r.ProcessingOrder.Count > 0)
                sb.AppendLine($"Media de pistas por petición: {r.TotalHeadMovement} / {r.ProcessingOrder.Count} = {(double)r.TotalHeadMovement / r.ProcessingOrder.Count:0.##}");
            if (s.TimePerTrack > 0 || s.TimePerRequest > 0)
            {
                sb.AppendLine($"Instante final: {r.TotalTime:0.##}  ({s.TimePerTrack:0.###} por pista, {s.TimePerRequest:0.###} por petición)");
                if (r.TotalTime > 0)
                    sb.AppendLine($"Pistas recorridas por unidad de tiempo: {r.TotalHeadMovement} / {r.TotalTime:0.##} = {r.TotalHeadMovement / r.TotalTime:0.##}");
            }

            if (r.AccessTime != null)
            {
                var a = r.AccessTime;
                var spb = _calculationService.CalculateSectorsPerBlock(new DiskSpecs { SectorSize = SectorSize, BlockSize = BlockSize });
                double rot = 60000.0 / Math.Max(1, Rpm);
                sb.AppendLine();
                sb.AppendLine("=== Tiempo de acceso = búsqueda + latencia + transferencia ===");
                sb.AppendLine($"Búsqueda: {r.TotalHeadMovement} pistas × {s.TimePerTrack:0.###} ms = {a.SeekTimeMs:0.###} ms");
                sb.AppendLine($"Latencia: 1 vuelta = 60000 / {Rpm} rpm = {rot:0.###} ms → media vuelta {rot / 2:0.###} ms × {p.Requests.Count} peticiones = {a.LatencyTimeMs:0.###} ms");
                string sectores = SectorsReadInParallel && Faces > 1
                    ? $"{spb} sectores por bloque en {Faces} caras, se leen a la vez → {Math.Ceiling(spb / (double)Faces)} sector(es)"
                    : $"{spb} sector(es) por bloque";
                sb.AppendLine($"Transferencia: {sectores} de {SectorsPerTrack} por pista → fracción de vuelta × {rot:0.###} ms × {p.Requests.Count} = {a.TransferTimeMs:0.###} ms");
                sb.AppendLine($"Total: {a.SeekTimeMs:0.###} + {a.LatencyTimeMs:0.###} + {a.TransferTimeMs:0.###} = {a.TotalTimeMs:0.###} ms");
            }
            return sb.ToString();
        }

        [RelayCommand]
        private void OpenCalculator()
        {
            var calculatorWindow = new Views.GeometryCalculatorWindow();
            calculatorWindow.Show();
        }
    }
}
