using AutoTaller.Desktop.Formularios;

namespace AutoTaller.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var frmLogin = new FrmLogin();
        if (frmLogin.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new FrmMenuPrincipal());
        }
    }
}
