namespace ClinicApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Global exception handlers
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e) => 
            HandleException(e.Exception);
        

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex) HandleException(ex);
        }

        private static void HandleException(Exception ex)
        {
            MessageBox.Show(
                 ex.Message,
                "???????",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_log.txt");
            File.AppendAllText(logPath,
                $"[{DateTime.Now}] {ex.Message}\n{ex.StackTrace}\n--------\n");
        }
    }
}