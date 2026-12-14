using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mission1AP3
{
    public partial class FormResponsable : Form
    {
        private BaseDeDonnees bdd;

        public FormResponsable(BaseDeDonnees bdd, Utilisateur responsable)
        {
            InitializeComponent();
            this.bdd = bdd;

            dgvCommandes.AutoGenerateColumns = false;
            lblUtilisateur.Text = "Connecté : " + responsable.Login;

            // Choisir un filtre déclenche cbFiltre_SelectedIndexChanged, donc le chargement
            cbFiltre.SelectedIndex = 0;
        }

        private void Actualiser()
        {
            bdd.LibererPaniersExpires();
            dgvCommandes.DataSource = bdd.ObtenirCommandes(cbFiltre.Text);
            MettreAJourBoutons();
        }

        // Renvoie la commande sélectionnée dans le tableau (ou null)
        private Commande CommandeSelectionnee()
        {
            if (dgvCommandes.CurrentRow == null)
            {
                return null;
            }
            return (Commande)dgvCommandes.CurrentRow.DataBoundItem;
        }

        // Seule une commande "en cours" peut être acceptée ou refusée
        private void MettreAJourBoutons()
        {
            Commande commande = CommandeSelectionnee();
            bool modifiable = commande != null && commande.Statut == "en cours";
            btnAccepter.Enabled = modifiable;
            btnRefuser.Enabled = modifiable;
        }

        private void cbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Actualiser();
        }

        private void dgvCommandes_SelectionChanged(object sender, EventArgs e)
        {
            MettreAJourBoutons();
        }

        private void btnAccepter_Click(object sender, EventArgs e)
        {
            bdd.AccepterCommande(CommandeSelectionnee());
            Actualiser();
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            Commande commande = CommandeSelectionnee();
            DialogResult reponse = MessageBox.Show("Refuser la commande n°" + commande.Id + " ?\nLes produits seront remis en stock.",
                "Refuser", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (reponse == DialogResult.Yes)
            {
                bdd.RefuserCommande(commande);
                Actualiser();
            }
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Met la colonne Statut en couleur pour repérer les commandes d'un coup d'oeil
        private void dgvCommandes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCommandes.Columns[e.ColumnIndex].Name != "colStatut" || e.Value == null)
            {
                return;
            }

            string statut = e.Value.ToString();
            if (statut == "en cours")
            {
                e.CellStyle.ForeColor = Color.DarkOrange;
            }
            else if (statut == "validée")
            {
                e.CellStyle.ForeColor = Color.SeaGreen;
            }
            else if (statut == "refusée")
            {
                e.CellStyle.ForeColor = Color.Firebrick;
            }
        }
    }
}
