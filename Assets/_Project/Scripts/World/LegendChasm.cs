using System;
using FishAndChill.Collection;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FishAndChill.World
{
    /// <summary>
    /// Le Gouffre, sous le laboratoire : derrière la baie vitrée, les légendes vaincues nagent en grand, une à la fois. Chaque socle
    /// porte l'artefact d'une légende ; l'activer (E) l'allume et appelle sa bête, qui se promène dans tout le bassin
    /// (<see cref="ChasmSwim"/>) jusqu'à ce qu'on en active une autre, même d'une visite à l'autre. Légende pas encore vaincue : une silhouette sur le socle, et rien derrière la vitre. Ne bouge que si l'on est dans la salle.
    /// </summary>
    public sealed class LegendChasm : MonoBehaviour
    {
        [SerializeField] private LabBuilding _lab;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField, Tooltip("Une légende par socle, de gauche à droite.")] private LegendFish[] _legends = new LegendFish[0];
        [SerializeField, Tooltip("L'artefact posé sur chaque socle.")] private SpriteRenderer[] _artifacts = new SpriteRenderer[0];
        [SerializeField, Tooltip("La lueur derrière chaque artefact.")] private SpriteRenderer[] _glows = new SpriteRenderer[0];
        [SerializeField] private BeastSprite _beast;
        [SerializeField, Tooltip("Milieu de la baie (relatif à la salle).")] private Vector2 _glass;
        [SerializeField, Tooltip("Reflets de l'eau sur le sol.")] private SpriteRenderer _ripples;
        [SerializeField] private Sprite _bubble;

        private const int BubbleCount = 16;
        private const float ArtifactHeight = 1.9f;
        private const float PulseTime = 0.7f;
        private static readonly Color Unlit = new Color(0.66f, 0.68f, 0.74f);
        private static readonly Color Missing = new Color(0.12f, 0.15f, 0.21f);
        private static readonly Color Deep = new Color(0.10f, 0.30f, 0.38f);

        private ChasmSwim _swim;
        private SpriteRenderer[] _bubbles;
        private float[] _light;
        private LegendFish _called;
        private LegendFish _shown;
        private bool _watched;
        private int _near = -1;
        private float _pulse;

        /// <summary>La légende du socle devant lequel on se tient (null : aucun).</summary>
        public LegendFish Near => _near >= 0 && _near < _legends.Length ? _legends[_near] : null;

        /// <summary>La légende qui nage derrière la vitre (null : personne).</summary>
        public LegendFish Swimming => _shown;

        public bool Beaten(LegendFish legend) => legend != null && _progress != null && _progress.Legends.State(legend.Id) == LegendState.Beaten;

        private void Awake()
        {
            _swim = new ChasmSwim(() => Random.value);
            _light = new float[_artifacts.Length];
            _bubbles = new SpriteRenderer[BubbleCount];
            for (int i = 0; i < BubbleCount; i++)
            {
                var bubble = new GameObject($"Bulle {i + 1}").AddComponent<SpriteRenderer>();
                bubble.transform.SetParent(transform, false);
                bubble.sprite = _bubble;
                bubble.sortingOrder = _beast.Renderer.sortingOrder + (i % 3 == 0 ? -1 : 1);
                bubble.enabled = false;
                _bubbles[i] = bubble;
            }
        }

        private void Update()
        {
            bool watched = _lab != null && _lab.IsPlayerInside && _lab.InChasm && _lab.Visitor != null;
            if (watched != _watched)
            {
                _watched = watched;
                foreach (SpriteRenderer bubble in _bubbles) bubble.enabled = watched;
                _near = -1;
                _shown = null;
                _swim.Vanish();
                _beast.Hide();
                _pulse = 0f;
                _called = watched ? Array.Find(_legends, l => Beaten(l) && l.Id == _progress.Legends.Swimming) : null;
            }

            if (!watched) return;
            Vector2 feet = (Vector2)_lab.Visitor.position - (Vector2)transform.position;
            FindStand(feet);
            CallBeast();
            LightStands();
            MoveWater();
        }

        /// <summary>Cette légende peut être appelée : vaincue, et pas déjà dans le bassin.</summary>
        public bool CanCall(LegendFish legend) => Beaten(legend) && legend != _called;

        /// <summary>Active l'artefact d'une légende : sa bête vient dans le bassin et y reste jusqu'à l'appel d'une autre.</summary>
        public void Call(LegendFish legend)
        {
            if (!CanCall(legend)) return;
            _called = legend;
            _pulse = PulseTime;
            _progress.Legends.LetSwim(legend.Id);
        }

        private void FindStand(Vector2 feet)
        {
            int near = -1;
            if (feet.y > LabBuilding.ChasmWalkTop - 1.5f)
            {
                for (int i = 0; i < _legends.Length; i++) if (Mathf.Abs(feet.x - LabBuilding.StandFoot(i).x) < 1.2f) near = i;
            }

            _near = near;
        }

        private void CallBeast()
        {
            if (_called != _shown)
            {
                if (_shown != null) _swim.Leave();
                if (_swim.Away)
                {
                    _beast.Hide();
                    _shown = _called != null && _called.Rig != null ? _called : null;
                    _called = _shown;
                    if (_shown != null)
                    {
                        _beast.Show(_shown.Rig);
                        _swim.Arrive();
                    }
                }
            }
            else if (_shown != null && _swim.Leaving)
            {
                _swim.Stay();   // rappelée avant d'avoir disparu
            }

            if (_shown == null) return;
            _swim.Step(Time.deltaTime);
            _beast.Step(Time.deltaTime, _swim.Effort, _swim.Gape);
            float far = _swim.Far, t = Time.time, size = _swim.Size;
            _beast.transform.localPosition = new Vector3(_glass.x + _swim.X, _glass.y + _swim.Height + Mathf.Sin(t * 1.1f) * 0.18f, 0f);
            _beast.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.6f) * 1.2f);
            // Retournée par l'échelle et non par flipX : son pivot n'est pas au milieu de l'image.
            _beast.transform.localScale = new Vector3(size * _swim.Direction, size, 1f);
            Color tint = Color.Lerp(Color.white, Deep, far * 0.95f);
            tint.a = 1f - Mathf.InverseLerp(ChasmSwim.Farthest, 1f, far);
            _beast.Renderer.color = tint;
        }

        private void LightStands()
        {
            _pulse = Mathf.Max(0f, _pulse - Time.deltaTime);
            float burst = _pulse / PulseTime;
            for (int i = 0; i < _artifacts.Length; i++)
            {
                LegendFish legend = i < _legends.Length ? _legends[i] : null;
                bool beaten = Beaten(legend), lit = beaten && legend == _called;
                // Allumé : activé. À demi : on est devant, on peut l'activer.
                _light[i] = Mathf.MoveTowards(_light[i], lit ? 1f : beaten && i == _near ? 0.3f : 0f, Time.deltaTime * 3f);
                _artifacts[i].sprite = legend == null ? null : legend.Artifact;
                _artifacts[i].color = beaten ? Color.Lerp(Unlit, Color.white, _light[i]) : Missing;
                _artifacts[i].transform.localPosition = new Vector3(0f, ArtifactHeight + _light[i] * (0.08f + 0.05f * Mathf.Sin(Time.time * 2.6f)), 0f);
                Color glow = _glows[i].color;
                glow.a = _light[i] * (0.8f + 0.2f * Mathf.Sin(Time.time * 3f));
                _glows[i].color = glow;
                _glows[i].transform.localScale = Vector3.one * (lit ? 1f + 0.9f * burst : 1f);
                _artifacts[i].transform.localScale = Vector3.one * (lit ? 1f + 0.25f * burst : 1f);
            }
        }

        private void MoveWater()
        {
            float t = Time.time;
            for (int i = 0; i < _bubbles.Length; i++)
            {
                float rise = Mathf.Repeat(t * (0.07f + i % 5 * 0.016f) + i * 0.377f, 1f);
                float x = (Mathf.Repeat(i * 0.618f, 1f) - 0.5f) * 25f + Mathf.Sin(t * 2f + i) * 0.15f;
                _bubbles[i].transform.localPosition = new Vector3(_glass.x + x, _glass.y - 4.4f + rise * 8.8f, 0f);
            }

            if (_ripples == null) return;
            _ripples.transform.localPosition = new Vector3(Mathf.Sin(t * 0.35f) * 0.6f, 0f, 0f);
            Color c = _ripples.color;
            c.a = 0.55f + 0.3f * Mathf.Sin(t * 0.9f);
            _ripples.color = c;
        }
    }
}
