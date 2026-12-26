using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AppEntradaSalidaDESO.ViewModels;
using Microsoft.Win32;

namespace AppEntradaSalidaDESO.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new MainViewModel();
        DataContext = _vm;

        // Arranque directo en un ejemplo:  SimuladorDiscos.exe --ejemplo "Cuarta dosis" [--algoritmo C-SCAN] [--comparar]
        var args = Environment.GetCommandLineArgs();
        string? example = Arg(args, "--ejemplo");
        string? algorithm = Arg(args, "--algoritmo");
        if (example != null)
        {
            Loaded += (_, _) =>
            {
                _vm.LoadExampleByName(example, algorithm);
                if (args.Any(a => a.Equals("--comparar", StringComparison.OrdinalIgnoreCase)) && _vm.CompareCommand.CanExecute(null))
                    _vm.CompareCommand.Execute(null);
            };
        }
    }

    private static string? Arg(string[] args, string name)
    {
        int i = Array.FindIndex(args, a => a.Equals(name, StringComparison.OrdinalIgnoreCase));
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    /// <summary>Guarda como PNG la pestaña de resultados que se está viendo (simulación o comparativa).</summary>
    private void ExportImage_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Filter = "Imagen PNG (*.png)|*.png",
            FileName = (string.IsNullOrWhiteSpace(_vm.ExerciseTitle) ? "ejercicio" : _vm.ExerciseTitle)
                       + (_vm.SelectedResultTab == 1 ? " - comparativa" : _vm.CurrentResult != null ? " - " + _vm.CurrentResult.AlgorithmName : "")
        };
        if (dlg.ShowDialog() != true) return;

        try
        {
            FrameworkElement element = ResultsPanel;
            if (_vm.SelectedResultTab == 1 && ResultTabs.SelectedItem is TabItem { Content: FrameworkElement content })
                element = content;
            element.UpdateLayout();
            double w = Math.Max(element.ActualWidth, 400), h = Math.Max(element.ActualHeight, 200);
            const double dpi = 144;
            var bmp = new RenderTargetBitmap((int)(w * dpi / 96), (int)(h * dpi / 96), dpi, dpi, PixelFormats.Pbgra32);
            var dv = new DrawingVisual();
            using (var ctx = dv.RenderOpen())
            {
                ctx.DrawRectangle(Brushes.White, null, new Rect(0, 0, w, h));
                ctx.DrawRectangle(new VisualBrush(element), null, new Rect(0, 0, w, h));
            }
            bmp.Render(dv);
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using var fs = File.Create(dlg.FileName);
            enc.Save(fs);
            _vm.Status = $"Imagen guardada en {dlg.FileName}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "No se pudo exportar", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
