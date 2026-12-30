using System.Text;

namespace GestionCentreFormation.Services
{
    // Construit un fichier CSV lisible directement par Excel (version française) :
    // séparateur « ; » et encodage UTF-8 avec BOM pour garder les accents
    public static class ExportCsv
    {
        public static byte[] Generer(IEnumerable<string> entetes, IEnumerable<IEnumerable<string?>> lignes)
        {
            var texte = new StringBuilder();
            texte.AppendLine(string.Join(";", entetes.Select(Echapper)));

            foreach (var ligne in lignes)
            {
                texte.AppendLine(string.Join(";", ligne.Select(Echapper)));
            }

            var bom = Encoding.UTF8.GetPreamble();
            var contenu = Encoding.UTF8.GetBytes(texte.ToString());
            return bom.Concat(contenu).ToArray();
        }

        // Nom de fichier avec la date : demandes_2027-01-15.csv
        public static string NomFichier(string prefixe) => $"{prefixe}_{DateTime.Now:yyyy-MM-dd}.csv";

        // Met la valeur entre guillemets si elle contient ; " ou un retour à la ligne.
        // Une valeur qui commence par = + - @ est préfixée d'une apostrophe :
        // Excel ne l'exécutera pas comme une formule (protection contre l'injection CSV)
        private static string Echapper(string? valeur)
        {
            if (string.IsNullOrEmpty(valeur))
            {
                return string.Empty;
            }

            if ("=+-@".Contains(valeur[0]))
            {
                valeur = "'" + valeur;
            }

            if (valeur.Contains(';') || valeur.Contains('"') || valeur.Contains('\n') || valeur.Contains('\r'))
            {
                valeur = "\"" + valeur.Replace("\"", "\"\"") + "\"";
            }

            return valeur;
        }
    }
}
