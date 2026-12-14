using System;
using System.Threading;
using System.Windows.Forms;

namespace Mission1AP3
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Si une erreur n'est pas gérée (ex : perte de connexion à la base),
            // on l'affiche au lieu de faire planter l'application.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += AfficherErreur;

            Application.Run(new FormConnexion());
        }

        static void AfficherErreur(object sender, ThreadExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
