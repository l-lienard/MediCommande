using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Mission1AP3
{
    public partial class FormPraticien : Form
    {
        private BaseDeDonnees bdd;
        private Utilisateur praticien;

        public FormPraticien(BaseDeDonnees bdd, Utilisateur praticien)
        {
            InitializeComponent();
            this.bdd = bdd;
            this.praticien = praticien;

            dgvPanier.AutoGenerateColumns = false;
            lblUtilisateur.Text = "Connecté : " + praticien.Login;
            Actualiser();
        }

        // Recharge les médicaments et le panier depuis la base
        private void Actualiser()
        {
            bdd.LibererPaniersExpires();

            int position = cbMedicaments.SelectedIndex;
            cbMedicaments.DataSource = bdd.ObtenirMedicaments();
            if (position >= 0 && position < cbMedicaments.Items.Count)
            {
                cbMedicaments.SelectedIndex = position;
            }

            List<Commande> panier = bdd.ObtenirPanier(praticien);
            dgvPanier.DataSource = panier;

            decimal total = 0;
            foreach (Commande ligne in panier)
            {
                total += ligne.Total;
            }
            lblTotal.Text = "Total : " + total.ToString("0.00") + " €";

            btnValider.Enabled = panier.Count > 0;
            btnRetirer.Enabled = panier.Count > 0;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Medicament medicament = (Medicament)cbMedicaments.SelectedItem;
            int quantite = (int)numQuantite.Value;

            if (medicament == null)
            {
                return;
            }

            if (!bdd.AjouterAuPanier(praticien, medicament, quantite))
            {
                MessageBox.Show("Stock insuffisant pour " + medicament.Designation + ".", "Panier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            numQuantite.Value = 1;
            Actualiser();
        }

        private void btnRetirer_Click(object sender, EventArgs e)
        {
            if (dgvPanier.CurrentRow == null)
            {
                return;
            }

            Commande ligne = (Commande)dgvPanier.CurrentRow.DataBoundItem;
            bdd.RetirerDuPanier(ligne);
            Actualiser();
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            bdd.ValiderPanier(praticien);
            MessageBox.Show("Votre commande a été envoyée au responsable.", "Commande", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Actualiser();
        }

        // Toutes les minutes, on libère les paniers de plus de 2h
        private void timerPanier_Tick(object sender, EventArgs e)
        {
            Actualiser();
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
