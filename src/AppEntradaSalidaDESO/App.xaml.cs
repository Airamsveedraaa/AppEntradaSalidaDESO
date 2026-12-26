using System.Windows;

namespace AppEntradaSalidaDESO;

public partial class App : Application
{
    public App()
    {
        // Que el TextBox no reescriba lo que se está tecleando ("0," o "28.") mientras se actualiza el número.
        FrameworkCompatibilityPreferences.KeepTextBoxDisplaySynchronizedWithTextProperty = false;
    }
}
