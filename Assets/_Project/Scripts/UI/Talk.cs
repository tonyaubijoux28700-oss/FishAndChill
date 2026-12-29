using System;

namespace FishAndChill.UI
{
    /// <summary>
    /// Quelqu'un parle, dans n'importe quel écran (dialogues, laboratoire, boutiques). L'écran le signale ici ; le son écoute
    /// et fait entendre la voix. <b>Tout nouvel écran où un personnage parle doit appeler l'une des deux méthodes.</b>
    /// </summary>
    public static class Talk
    {
        public const string Merchant = "Le marchand";
        public const string PetSeller = "La vendeuse d'animaux";
        public const string Dressmaker = "La couturière";
        public const string CardSeller = "La vendeuse de cartes";

        /// <summary>Des lettres viennent de s'écrire : qui, la réplique, première lettre (comprise), dernière (exclue).</summary>
        public static event Action<string, string, int, int> Typed;

        /// <summary>Une réplique affichée d'un coup : qui, et le texte entier (seul ce qui est entre « » est dit).</summary>
        public static event Action<string, string> Said;

        public static void Type(string speaker, string line, int from, int to)
        {
            if (!string.IsNullOrEmpty(speaker) && to > from) Typed?.Invoke(speaker, line, from, to);
        }

        public static void Say(string speaker, string text) => Said?.Invoke(speaker, text);
    }
}
