namespace FishAndChill.Gear
{
    /// <summary>Les trois hameçons du marchand, dans l'ordre de la famille « Hameçon » du catalogue (le numéro d'objet équipé est ce type).</summary>
    public enum HookType
    {
        /// <summary>Petit hameçon, celui du départ : les petits poissons et les délicats.</summary>
        Small,

        /// <summary>Hameçon triple : les chasseurs (barracuda, carangues, payara, taimen).</summary>
        Treble,

        /// <summary>Gros hameçon : les géants (thons, requins, raies, mérous).</summary>
        Big,
    }
}
