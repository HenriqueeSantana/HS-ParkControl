namespace HS_ParkControl
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            while (true)
            {
                using var login = new FrmLogin();
                if (login.ShowDialog() != DialogResult.OK || login.Usuario is null)
                    break;

                using var principal = new FrmPrincipal(login.Usuario);
                Application.Run(principal);

                if (!principal.TrocarConta)
                    break;
            }
        }
    }
}