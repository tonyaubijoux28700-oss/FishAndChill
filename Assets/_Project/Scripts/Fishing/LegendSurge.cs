using System.Threading.Tasks;
using FishAndChill.Collection;
using FishAndChill.UI;
using FishAndChill.World;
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
        private readonly RawImage _inkImage;
        private readonly Texture2D _inkPicture;
        private SurgeEffect _effect;
        private ISurgePicture _ink;
        private Task _inkWork;
        private float _inkWait;
        private bool _snapped;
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
            // L'encre passe devant la bête, mais sous son cri.
            var ink = new GameObject("Encre", typeof(RectTransform), typeof(CanvasRenderer));
            ink.transform.SetParent(rect, false);
            _inkImage = ink.AddComponent<RawImage>();
            _inkImage.raycastTarget = false;
            UiFactory.Stretch(_inkImage.rectTransform);
            _inkPicture = new Texture2D(SurgeCloud.Width, SurgeCloud.Height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            _inkImage.texture = _inkPicture;
            _title = UiFactory.Label(rect, "Phase", 34, TextAnchor.MiddleCenter, Color.white);
            UiFactory.Center(_title.rectTransform, new Vector2(0f, 425f), new Vector2(1400f, 44f));
            _cry = UiFactory.Label(rect, "Cri", 52, TextAnchor.MiddleCenter, Gold);
            UiFactory.Bold(_cry);
            UiFactory.Center(_cry.rectTransform, new Vector2(0f, 365f), new Vector2(1700f, 70f));
            Ring(_title, 3f);
            Ring(_cry, 4f);
            _root.SetActive(false);
        }

        /// <summary>Cerne un texte de bleu nuit (deux passes : droit et en biais), lisible même sur la glace blanche.</summary>
        private static void Ring(Text text, float width)
        {
            var ink = new Color(0.03f, 0.05f, 0.12f, 1f);
            for (int i = 0; i < 2; i++)
            {
                Outline ring = text.gameObject.AddComponent<Outline>();
                ring.effectColor = ink;
                ring.effectDistance = i == 0 ? new Vector2(width, 0f) : new Vector2(width * 0.5f, width);
            }
        }

        /// <param name="gaugeOnTop">La jauge est en haut de l'écran : le cri s'écrit en bas, sinon en haut.</param>
        public void Show(LegendFish legend, int phase, int phaseCount, string cry, bool gaugeOnTop)
        {
            _title.rectTransform.anchoredPosition = new Vector2(0f, gaugeOnTop ? -355f : 425f);
            _cry.rectTransform.anchoredPosition = new Vector2(0f, gaugeOnTop ? -415f : 365f);
            _root.SetActive(true);
            _beast.Show(legend.Rig);
            _beast.SetScale(legend.Art != null ? Mathf.Min(Scale, Tallest / legend.Art.rect.height) : Scale);
            _effect = legend.SurgeEffect;
            _ink = _effect switch
            {
                SurgeEffect.Ink or SurgeEffect.Mud => new SurgeCloud(_effect, new System.Random()),
                SurgeEffect.Bite => new FangSlashes(new System.Random()),
                SurgeEffect.Frost => new FrostScreen(new System.Random()),
                SurgeEffect.Fog => new FogBank(new System.Random()),
                SurgeEffect.Eyes => new WakingEyes(new System.Random()),
                SurgeEffect.Sting => new StingingStrands(new System.Random()),
                SurgeEffect.Hooks => new HookTear(new System.Random()),
                SurgeEffect.Pitons => new KarstWave(new System.Random()),
                _ => null,
            };
            _snapped = false;
            _inkImage.gameObject.SetActive(_ink != null);
            _inkWait = 0f;
            _inkWork = null;
            _inkImage.enabled = false;   // jusqu'à la première image prête
            _title.text = $"{legend.Title}   •   Phase {phase + 1} / {phaseCount}";
            _cry.text = cry;
            _age = 0f;
            Animate(0f, true);
        }

        /// <summary>L'encre, redessinée une quinzaine de fois par seconde dans une tâche à part.</summary>
        private void Spread(float deltaTime, float t)
        {
            _inkWait -= deltaTime;
            if (_ink == null) return;
            if (_inkWork != null)
            {
                if (!_inkWork.IsCompleted) return;
                if (_inkWork.IsFaulted) Debug.LogException(_inkWork.Exception);
                _inkWork = null;
                _inkPicture.SetPixels32(_ink.Pixels);
                _inkPicture.Apply(false);
                _inkImage.enabled = true;
            }

            if (_inkWait > 0f) return;
            _inkWait = Mathf.Max(0f, _inkWait + 1f / 15f);
            ISurgePicture ink = _ink;
            _inkWork = Task.Run(() => ink.Paint(t));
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

            // Le coup de pince, de crocs ou de scie, la glace qui éclate, les filaments ou les hameçons qui s'arrachent, les pitons qui volent en éclats, secoue tout l'écran.
            float blowAt = _effect switch { SurgeEffect.Frost => FrostScreen.Shatter, SurgeEffect.Fog => FogBank.Tear, SurgeEffect.Sting => StingingStrands.Lash, SurgeEffect.Hooks => HookTear.Yank, SurgeEffect.Pitons => KarstWave.Strike, _ => LegendSurgeMath.Snap };
            if (_effect >= SurgeEffect.Mud && !_snapped && t >= blowAt)
            {
                _snapped = true;
                if (Camera.main != null && Camera.main.TryGetComponent(out CameraFollow follow)) follow.Shake(0.45f, 0.7f);
            }

            float blow = _snapped ? Mathf.Clamp01(1f - (t - blowAt) / 0.22f) * 26f : 0f;
            ((RectTransform)_root.transform).anchoredPosition = new Vector2(Mathf.Sin(_age * 83f), Mathf.Sin(_age * 97f)) * blow;
            _beast.Step(deltaTime, 1.15f, LegendSurgeMath.Gape(t));
            float flash = LegendSurgeMath.Flash(t), veil = LegendSurgeMath.Veil(t);
            // Elle tremble en passant devant nous.
            float shake = flash * 14f;
            _beast.rectTransform.anchoredPosition = new Vector2(
                LegendSurgeMath.Across(t) * Edge + Mathf.Sin(_age * 91f) * shake,
                Mathf.Lerp(-680f, 20f, LegendSurgeMath.Rise(t)) + Mathf.Sin(_age * 77f) * shake);
            _beast.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(16f, -16f, t));
            _veil.color = new Color(0.01f, 0.03f, 0.07f, 0.62f * veil);
            _flash.color = _effect == SurgeEffect.Bite
                ? new Color(0.62f, 0.02f, 0.05f, _snapped ? 0.5f * Mathf.Clamp01(1f - (t - LegendSurgeMath.Snap) / 0.36f) : 0f)
                : new Color(0.78f, 0.94f, 1f, _effect == SurgeEffect.Lightning ? 0.4f * flash : 0f);
            Spread(deltaTime, t);
            _title.color = new Color(1f, 1f, 1f, veil);
            _cry.color = new Color(Gold.r, Gold.g, Gold.b, veil);
            _cry.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.35f, 1f, Mathf.Clamp01(t / 0.1f));
        }
    }
}
