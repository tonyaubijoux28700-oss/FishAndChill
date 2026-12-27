using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La nuit vue par une fenêtre : ce calque, posé par-dessus l'image du jour, apparaît en fondu quand les lampadaires s'allument
    /// et s'efface au lever du jour. L'heure fait foi, pas <see cref="DayNightCycle.LampLight"/>, éteint à l'intérieur. Ses images tournent avec <see cref="SpriteLoop"/>.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class NightWindow : MonoBehaviour
    {
        private DayNightCycle _cycle;

        private SpriteRenderer _renderer;

        private void Start()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _cycle = FindAnyObjectByType<DayNightCycle>();
        }

        private void LateUpdate()
        {
            float night = _cycle != null ? DayCycleMath.LampLevel(_cycle.Hour) : 0f;
            _renderer.enabled = night > 0.001f;
            _renderer.color = new Color(1f, 1f, 1f, night);
        }
    }
}
