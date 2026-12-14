namespace Mission1AP3
{
    // Représente une ligne de la table "utilisateur"
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }

        // Le rôle "responsable" donne accès à la gestion des commandes
        public bool EstResponsable()
        {
            return Role.ToLower() == "responsable";
        }
    }
}
