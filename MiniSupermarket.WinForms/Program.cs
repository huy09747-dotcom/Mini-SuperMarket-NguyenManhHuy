namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            while (true)
            {
                using (var login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using var main = new FormCategoryManagement();
                var result = main.ShowDialog();
                ApiClientService.Logout();
                if (result != DialogResult.Retry)
                    return;
            }
        }
    }
}
