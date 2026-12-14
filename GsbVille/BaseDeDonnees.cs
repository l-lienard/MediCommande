using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Generators;

namespace Mission1AP3
{
    // Toutes les requêtes SQL de l'application sont dans cette classe.
    // Les formulaires ne font jamais de SQL : ils travaillent uniquement
    // avec des objets (Utilisateur, Medicament, Commande).
    public class BaseDeDonnees
    {
        private const string CHAINE_CONNEXION = "server=172.23.32.11;port=3306;database=gsb_praticien;uid=admin;pwd=sio";

        // Durée pendant laquelle un panier non validé bloque le stock
        public const int DUREE_PANIER_HEURES = 2;

        // Début de requête commun à toutes les lectures de commandes
        // (on récupère aussi le login du praticien et le nom du médicament)
        private const string SELECT_COMMANDES =
            "SELECT c.id_commande, c.id_utilisateur, u.login, c.id_medicament, m.designation, m.prix, " +
            "c.quantite, c.date_commande, c.statut " +
            "FROM commande c " +
            "JOIN utilisateur u ON u.id = c.id_utilisateur " +
            "JOIN medicament m ON m.id = c.id_medicament ";

        private MySqlConnection connexion;

        public BaseDeDonnees()
        {
            connexion = new MySqlConnection(CHAINE_CONNEXION);
            connexion.Open();
        }

        // ---------- Connexion ----------

        // Renvoie l'utilisateur si le login et le mot de passe sont bons, sinon null.
        // Les mots de passe sont hachés en bcrypt dans la base ($2y$...) :
        // on ne peut pas les comparer en SQL, on récupère le hash puis on le vérifie en C#.
        public Utilisateur ObtenirUtilisateur(string login, string motDePasse)
        {
            MySqlCommand cmd = new MySqlCommand("SELECT id, login, mdp, role FROM utilisateur WHERE login = @login", connexion);
            cmd.Parameters.AddWithValue("@login", login);

            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                if (lecteur.Read() && MotDePasseCorrect(motDePasse, lecteur.GetString("mdp")))
                {
                    Utilisateur u = new Utilisateur();
                    u.Id = lecteur.GetInt32("id");
                    u.Login = lecteur.GetString("login");
                    u.Role = lecteur.GetString("role");
                    return u;
                }
            }
            return null;
        }

        // Compare le mot de passe tapé avec le hash bcrypt de la base
        // (OpenBsdBCrypt vient de BouncyCastle, déjà installé avec MySql.Data)
        private bool MotDePasseCorrect(string motDePasse, string hash)
        {
            try
            {
                return OpenBsdBCrypt.CheckPassword(hash, motDePasse.ToCharArray());
            }
            catch
            {
                // Le mot de passe en base n'est pas un hash bcrypt valide
                return false;
            }
        }

        // ---------- Médicaments ----------

        public List<Medicament> ObtenirMedicaments()
        {
            List<Medicament> liste = new List<Medicament>();
            MySqlCommand cmd = new MySqlCommand("SELECT id, designation, prix, stock FROM medicament ORDER BY designation", connexion);

            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Medicament m = new Medicament();
                    m.Id = lecteur.GetInt32("id");
                    m.Designation = lecteur.GetString("designation");
                    m.Prix = lecteur.GetDecimal("prix");
                    m.Stock = lecteur.GetInt32("stock");
                    liste.Add(m);
                }
            }
            return liste;
        }

        // Ajoute (quantite) au stock d'un médicament. Une quantité négative retire du stock.
        private void ModifierStock(int idMedicament, int quantite)
        {
            MySqlCommand cmd = new MySqlCommand("UPDATE medicament SET stock = stock + @qte WHERE id = @id", connexion);
            cmd.Parameters.AddWithValue("@qte", quantite);
            cmd.Parameters.AddWithValue("@id", idMedicament);
            cmd.ExecuteNonQuery();
        }

        // ---------- Panier du praticien ----------

        // Le panier est stocké dans la table commande avec le statut "panier".
        // Le stock est retiré tout de suite : les produits sont donc réservés au praticien.
        // Renvoie false s'il n'y a pas assez de stock.
        public bool AjouterAuPanier(Utilisateur praticien, Medicament medicament, int quantite)
        {
            // "AND stock >= @qte" : la mise à jour ne se fait que s'il reste assez de stock
            MySqlCommand reserver = new MySqlCommand("UPDATE medicament SET stock = stock - @qte WHERE id = @id AND stock >= @qte", connexion);
            reserver.Parameters.AddWithValue("@qte", quantite);
            reserver.Parameters.AddWithValue("@id", medicament.Id);

            if (reserver.ExecuteNonQuery() == 0)
            {
                return false;
            }

            MySqlCommand ajouter = new MySqlCommand(
                "INSERT INTO commande (id_utilisateur, id_medicament, quantite, date_commande, statut) " +
                "VALUES (@user, @med, @qte, NOW(), 'panier')", connexion);
            ajouter.Parameters.AddWithValue("@user", praticien.Id);
            ajouter.Parameters.AddWithValue("@med", medicament.Id);
            ajouter.Parameters.AddWithValue("@qte", quantite);
            ajouter.ExecuteNonQuery();
            return true;
        }

        // Supprime une ligne du panier et remet les produits en stock
        public void RetirerDuPanier(Commande ligne)
        {
            ModifierStock(ligne.IdMedicament, ligne.Quantite);

            MySqlCommand cmd = new MySqlCommand("DELETE FROM commande WHERE id_commande = @id AND statut = 'panier'", connexion);
            cmd.Parameters.AddWithValue("@id", ligne.Id);
            cmd.ExecuteNonQuery();
        }

        public List<Commande> ObtenirPanier(Utilisateur praticien)
        {
            MySqlCommand cmd = new MySqlCommand(SELECT_COMMANDES + "WHERE c.statut = 'panier' AND c.id_utilisateur = @user ORDER BY c.date_commande", connexion);
            cmd.Parameters.AddWithValue("@user", praticien.Id);
            return LireCommandes(cmd);
        }

        // Le panier passe en "en cours" : il est envoyé au responsable.
        // La date de commande devient la date de validation.
        public void ValiderPanier(Utilisateur praticien)
        {
            MySqlCommand cmd = new MySqlCommand("UPDATE commande SET statut = 'en cours', date_commande = NOW() WHERE id_utilisateur = @user AND statut = 'panier'", connexion);
            cmd.Parameters.AddWithValue("@user", praticien.Id);
            cmd.ExecuteNonQuery();
        }

        // Les lignes de panier de plus de 2h sont supprimées et les produits reviennent en stock.
        // Appelée à chaque actualisation des écrans.
        public void LibererPaniersExpires()
        {
            MySqlCommand cmd = new MySqlCommand(SELECT_COMMANDES + "WHERE c.statut = 'panier' AND c.date_commande < NOW() - INTERVAL " + DUREE_PANIER_HEURES + " HOUR", connexion);

            foreach (Commande ligne in LireCommandes(cmd))
            {
                RetirerDuPanier(ligne);
            }
        }

        // ---------- Responsable ----------

        // filtre : "Toutes", "En cours" ou "Terminées" (validées + refusées)
        // Les paniers non validés ne sont jamais montrés au responsable.
        public List<Commande> ObtenirCommandes(string filtre)
        {
            string requete = SELECT_COMMANDES;

            if (filtre == "En cours")
            {
                requete += "WHERE c.statut = 'en cours' ";
            }
            else if (filtre == "Terminées")
            {
                requete += "WHERE c.statut IN ('validée', 'refusée') ";
            }
            else
            {
                requete += "WHERE c.statut <> 'panier' ";
            }

            requete += "ORDER BY c.date_commande DESC";
            return LireCommandes(new MySqlCommand(requete, connexion));
        }

        public void AccepterCommande(Commande commande)
        {
            MySqlCommand cmd = new MySqlCommand("UPDATE commande SET statut = 'validée' WHERE id_commande = @id AND statut = 'en cours'", connexion);
            cmd.Parameters.AddWithValue("@id", commande.Id);
            cmd.ExecuteNonQuery();
        }

        // Une commande refusée rend ses produits au stock
        public void RefuserCommande(Commande commande)
        {
            MySqlCommand cmd = new MySqlCommand("UPDATE commande SET statut = 'refusée' WHERE id_commande = @id AND statut = 'en cours'", connexion);
            cmd.Parameters.AddWithValue("@id", commande.Id);

            if (cmd.ExecuteNonQuery() > 0)
            {
                ModifierStock(commande.IdMedicament, commande.Quantite);
            }
        }

        // ---------- Outil commun ----------

        // Exécute une requête basée sur SELECT_COMMANDES et transforme chaque ligne en objet Commande
        private List<Commande> LireCommandes(MySqlCommand cmd)
        {
            List<Commande> liste = new List<Commande>();

            using (MySqlDataReader lecteur = cmd.ExecuteReader())
            {
                while (lecteur.Read())
                {
                    Commande c = new Commande();
                    c.Id = lecteur.GetInt32("id_commande");
                    c.IdUtilisateur = lecteur.GetInt32("id_utilisateur");
                    c.Praticien = lecteur.GetString("login");
                    c.IdMedicament = lecteur.GetInt32("id_medicament");
                    c.Medicament = lecteur.GetString("designation");
                    c.PrixUnitaire = lecteur.GetDecimal("prix");
                    c.Quantite = lecteur.GetInt32("quantite");
                    c.DateCommande = lecteur.GetDateTime("date_commande");
                    c.Statut = lecteur.GetString("statut");
                    liste.Add(c);
                }
            }
            return liste;
        }
    }
}
