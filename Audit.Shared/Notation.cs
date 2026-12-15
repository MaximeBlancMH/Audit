using System.Collections.Generic;
using System.Linq;

namespace Audit.Shared
{
    // Règle unique du score, utilisée par le client et le serveur :
    // on ne compte que les sous-parties notées
    public static class Notation
    {
        public const int NoteMin = 0;
        public const int NoteMax = 2;

        // Moyenne des notes données (0 à NoteMax), null si aucune note
        public static double? Moyenne(IEnumerable<int?> notes)
        {
            var donnees = notes.Where(n => n != null).Select(n => (double)n!.Value).ToList();
            return donnees.Count == 0 ? null : donnees.Average();
        }

        // Moyenne ramenée en pourcentage (0 à 100), null si aucune note
        public static double? Pourcentage(IEnumerable<int?> notes)
        {
            return Moyenne(notes) / NoteMax * 100;
        }
    }
}
