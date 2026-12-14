using System;
using System.Windows.Forms;

namespace Mission1AP3
{
    public partial class FormConnexion : Form
    {
        private BaseDeDonnees bdd;

        public FormConnexion()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            lblErreur.Text = "";

            // On se connecte à la base une seule fois
            if (bdd == null)
            {
                try
                {
                    bdd = new BaseDeDonnees();
                }
                catch (Exception ex)
                {
                    lblErreur.Text = "Base de données injoignable : " + ex.Message;
                    return;
                }
            }

            Utilisateur utilisateur = bdd.ObtenirUtilisateur(txtIdentifiant.Text, txtMotDePasse.Text);

            if (utilisateur == null)
            {
                lblErreur.Text = "Identifiant ou mot de passe incorrect.";
                return;
            }

            // On ouvre l'écran qui correspond au rôle de l'utilisateur
            Form ecran;
            if (utilisateur.EstResponsable())
            {
                ecran = new FormResponsable(bdd, utilisateur);
            }
            else
            {
                ecran = new FormPraticien(bdd, utilisateur);
            }

            // Quand l'écran est fermé (déconnexion), on revient ici
            ecran.FormClosed += Ecran_FormClosed;
            ecran.Show();
            Hide();
        }

        private void Ecran_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtMotDePasse.Clear();
            Show();
        }
    }
}
