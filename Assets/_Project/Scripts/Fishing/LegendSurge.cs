using FishAndChill.Collection;
using FishAndChill.UI;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// La légende surgit en grand à l'écran au début de chaque phase de son combat : elle traverse l'écran gueule ouverte, avec son cri écrit du côté où la jauge n'est pas, puis replonge. Seulement pour les légendes en pièces animées
    /// (<see cref="LegendFish.Rig"/>). Trajectoire : <see cref="LegendSurgeMath"/>.
    /// </summary>
    public sealed class LegendSurge
    {
        private const float Scale = 3f;
        private const float Tallest = 700f;
        private const float Edge = 1750f;
        private static readonly Color Gold = new Color(1f, 0.84f, 0.30f);

        private readonly GameObject _root;
        private readonly Image _veil;
        private readonly Image _flash;
        private readonly BeastImage _beast;
        private readonly Text _title;
        private readonly Text _cry;
        private Color _light;
        private float _age;

        public bool IsVisible => _root.activeSelf;

        public LegendSurge(RectTransform canvas)
        {
            _root = new GameObject("La légende surgit", typeof(RectTransform));
            var rect = _root.GetComponent<RectTransform>();
            rect.SetParent(canvas, false);
            UiFactory.Stretch(rect);
            _veil = UiFactory.Plain(rect, "Voile", Color.clear);
            UiFactory.Stretch(_veil.rectTransform);
            _beast = BeastImage.Create(rect, "La légende");
            _flash = UiFactory.Plain(rect, "Éclair", Color.clear);
            UiFactory.Stretch(_flash.rectTransform);
            _title = UiFactory.Label(rect, "Phase", 34, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_title.rectTransform, new Vector2(0f, 425f), new Vector2(1400f, 44f));
            _cry = UiFactory.Label(rect, "Cri", 52, TextAnchor.MiddleCenter, Gold);
            UiFactory.Bold(_cry);
            UiFactory.Center(_cry.rectTransform, new Vector2(0f, 365f), new Vector2(1700f, 70f));
            _root.SetActive(false);
        }

        /// <param name="gaugeOnTop">La jauge est en haut de l'écran : le cri s'écrit en bas, sinon en haut.</param>
        public void Show(LegendFish legend, int phase, int phaseCount, string cry, bool gaugeOnTop)
        {
            _title.rectTransform.anchoredPosition = new Vector2(0f, gaugeOnTop ? -355f : 425f);
            _cry.rectTransform.anchoredPosition = new Vector2(0f, gaugeOnTop ? -415f : 365f);
            _root.SetActive(true);
            _beast.Show(legend.Rig);
            _beast.SetScale(legend.Art != null ? Mathf.Min(Scale, Tallest / legend.Art.rect.height) : Scale);
            _light = legend.SurgeFlash;
            _title.text = $"{legend.Title}   •   Phase {phase + 1} / {phaseCount}";
            _cry.text = cry;
            _age = 0f;
            Animate(0f, true);
        }

        public void Hide() => _root.SetActive(false);

        /// <summary>Avance l'animation ; <paramref name="fighting"/> : faux dès que le combat est fini, elle disparaît.</summary>
        public void Animate(float deltaTime, bool fighting)
        {
            if (!IsVisible) return;
            _age += deltaTime;
            float t = _age / LegendSurgeMath.Seconds;
            if (!fighting || t >= 1f)
            {
                Hide();
                return;
            }

            _beast.Step(deltaTime, 1.15f, LegendSurgeMath.Gape(t));
            float flash = LegendSurgeMath.Flash(t), veil = LegendSurgeMath.Veil(t);
            // Elle tremble en passant devant nous.
            float shake = flash * 14f;
            _beast.rectTransform.anchoredPosition = new Vector2(
                LegendSurgeMath.Across(t) * Edge + Mathf.Sin(_age * 91f) * shake,
                Mathf.Lerp(-680f, 20f, LegendSurgeMath.Rise(t)) + Mathf.Sin(_age * 77f) * shake);
            _beast.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(16f, -16f, t));
            _veil.color = new Color(0.01f, 0.03f, 0.07f, 0.62f * veil);
            _flash.color = new Color(_light.r, _light.g, _light.b, _light.a * flash);
            _title.color = new Color(1f, 1f, 1f, veil);
            _cry.color = new Color(Gold.r, Gold.g, Gold.b, veil);
            _cry.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.35f, 1f, Mathf.Clamp01(t / 0.1f));
        }
    }
}
