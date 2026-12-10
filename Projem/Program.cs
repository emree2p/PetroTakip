namespace Projem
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
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            Application.Run(new frmGiris());
        }
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            // Windows Forms'un tooltip hatasını sessizce yut, diğer hataları göster
            if (e.Exception is KeyNotFoundException &&
                e.Exception.StackTrace != null &&
                e.Exception.StackTrace.Contains("KeyboardToolTipStateMachine"))
            {
                return;
            }
            MessageBox.Show(e.Exception.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}