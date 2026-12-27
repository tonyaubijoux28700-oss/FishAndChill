namespace FishAndChill.Sound
{
    /// <summary>Où tombent les syllabes d'une réplique qui s'écrit : un son au début de chaque groupe de voyelles.</summary>
    public static class SpeechMath
    {
        private const string Vowels = "aeiouyàâäãéèêëîïíôöõóùûüú0123456789";
        private const int QuestionLetters = 10;

        /// <summary>Une réplique entre parenthèses est une action ou une pensée : personne ne la dit.</summary>
        public static bool IsAside(string line) => string.IsNullOrEmpty(line) || line.TrimStart().StartsWith("(");

        /// <summary>Une syllabe commence-t-elle parmi les lettres écrites de <paramref name="from"/> (compris) à <paramref name="to"/> (exclu) ?</summary>
        public static bool HasSyllable(string line, int from, int to)
        {
            for (int i = from < 0 ? 0 : from; i < to && i < line.Length; i++)
            {
                if (IsVowel(line[i]) && (i == 0 || !IsVowel(line[i - 1]))) return true;
            }

            return false;
        }

        /// <summary>La voix monte juste avant un point d'interrogation.</summary>
        public static bool IsRising(string line, int at)
        {
            for (int i = at < 0 ? 0 : at; i < line.Length && i <= at + QuestionLetters; i++)
            {
                if (line[i] == '?') return true;
                if (line[i] == '.' || line[i] == '!') return false;
            }

            return false;
        }

        private static bool IsVowel(char letter) => Vowels.IndexOf(char.ToLowerInvariant(letter)) >= 0;
    }
}
