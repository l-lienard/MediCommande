using System;

namespace Mission1AP3
{
    // Représente une ligne de la table "commande".
    // Statuts possibles :
    //   "panier"   -> dans le panier du praticien, pas encore validée (stock réservé 2h)
    //   "en cours" -> validée par le praticien, en attente du responsable
    //   "validée"  -> acceptée par le responsable (commande terminée)
    //   "refusée"  -> refusée par le responsable (commande terminée, stock rendu)
    public class Commande
    {
        public int Id { get; set; }
        public int IdUtilisateur { get; set; }
        public string Praticien { get; set; }
        public int IdMedicament { get; set; }
        public string Medicament { get; set; }
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
        public DateTime DateCommande { get; set; }
        public string Statut { get; set; }

        // Prix total de la ligne
        public decimal Total
        {
            get { return PrixUnitaire * Quantite; }
        }

        // Heure à laquelle la ligne du panier sera libérée si elle n'est pas validée
        public DateTime DateExpiration
        {
            get { return DateCommande.AddHours(BaseDeDonnees.DUREE_PANIER_HEURES); }
        }
    }
}
