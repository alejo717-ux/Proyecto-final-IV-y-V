using System.Configuration;

namespace AutoTaller.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        string apiBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "https://localhost:7001/api";
        MessageBox.Show(
            $"Núcleo de escritorio listo.\nAPI configurada en: {apiBaseUrl}",
            "AutoTaller Pro",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
