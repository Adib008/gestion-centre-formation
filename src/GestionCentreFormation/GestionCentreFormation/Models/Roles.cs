namespace GestionCentreFormation.Models
{
    // Noms des rôles de l'application (utilisés par Identity et par les autorisations)
    public static class Roles
    {
        public const string Candidat = "Candidat";
        public const string Responsable = "Responsable";
        public const string Formateur = "Formateur";

        public static readonly string[] Tous = { Candidat, Responsable, Formateur };
    }
}
