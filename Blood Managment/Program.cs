namespace Blood_Managment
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
            Application.Run(new BloodBankApplicationContext());
        }
    }

    internal sealed class BloodBankApplicationContext : ApplicationContext
    {
        private LoginForm? loginForm;
        private MainForm? mainForm;
        private bool isTransitioning;

        public BloodBankApplicationContext()
        {
            loginForm = new LoginForm();
            loginForm.MainFormReady += LoginForm_MainFormReady;
            loginForm.FormClosed += LoginForm_FormClosed;
            loginForm.Show();
        }

        private void LoginForm_MainFormReady(object? sender, MainFormReadyEventArgs e)
        {
            if (isTransitioning || mainForm != null)
            {
                e.MainForm.Dispose();
                return;
            }

            isTransitioning = true;
            mainForm = e.MainForm;
            MainForm = mainForm;
            mainForm.FormClosed += MainForm_FormClosed;
            mainForm.Show();

            if (loginForm != null && !loginForm.IsDisposed)
            {
                loginForm.FormClosed -= LoginForm_FormClosed;
                loginForm.Close();
            }

            loginForm = null;
            isTransitioning = false;
        }

        private void LoginForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            if (!isTransitioning && mainForm == null)
            {
                ExitThread();
            }
        }

        private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            ExitThread();
        }
    }
}