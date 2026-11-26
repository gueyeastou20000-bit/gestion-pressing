using System;
using System.Windows.Forms;

namespace GestionPressing.Desktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            GestionPressing.Infrastructure.Database.DatabaseBootstrapper.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Impossible de se connecter à la base de données MySQL." +
                Environment.NewLine + Environment.NewLine + ex.Message,
                "Erreur de connexion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        bool running = true;

        while (running)
        {
            using var login = new LoginForm();

            if (login.ShowDialog() != DialogResult.OK ||
                login.AuthenticatedUser == null)
            {
                running = false;
                continue;
            }

            using var main = new MainForm(login.AuthenticatedUser);
            Application.Run(main);

            // Lorsque MainForm se ferme, retour à l'écran de connexion.
        }
    }
}
