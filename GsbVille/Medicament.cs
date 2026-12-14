namespace Mission1AP3
{
    // Représente une ligne de la table "medicament"
    public class Medicament
    {
        public int Id { get; set; }
        public string Designation { get; set; }
        public decimal Prix { get; set; }
        public int Stock { get; set; }

        // Texte affiché dans la liste déroulante du praticien
        public override string ToString()
        {
            return Designation + " (" + Prix.ToString("0.00") + " €) - stock : " + Stock;
        }
    }
}
