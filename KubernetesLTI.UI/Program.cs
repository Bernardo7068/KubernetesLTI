namespace KubernetesLTI.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            bool restartLogin = true;
            while (restartLogin)
            {
                using var login = new LoginForm();
                if (login.ShowDialog() == DialogResult.OK)
                {
                    var mainForm = new Form1(login.SelectedKubeconfig);
                    Application.Run(mainForm);
                    
                    // Se fecharmos o form com a Tag "LOGOUT", o loop continua e abre o Login novamente
                    restartLogin = (mainForm.Tag?.ToString() == "LOGOUT");
                }
                else
                {
                    restartLogin = false; // Utilizador cancelou o login
                }
            }
        }
    }
}