using System.Collections.Generic;
using FishAndChill.Story;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FishAndChill.World
{
    /// <summary>
    /// La passerelle du village flottant d'Ha Long : ses lanternes apparaissent par paires (<see cref="LanternFestival"/>) ; une fois
    /// toutes accrochées, elles s'allument à la tombée de la nuit et des lanternes-lotus dérivent sur la baie.
    /// </summary>
    public sealed class LanternWalk : MonoBehaviour
    {
        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private Sprite _off;
        [SerializeField] private Sprite _on;
        [SerializeField] private Sprite[] _lotus = new Sprite[0];
        [SerializeField, Tooltip("Matériau non éclairé : elles brillent dans le noir.")] private Material _glow;
        [SerializeField, Tooltip("Pied des poteaux de gauche, du village vers la plage.")] private List<Vector2> _posts = new List<Vector2>();
        [SerializeField, Tooltip("Largeur entre les deux poteaux d'une paire.")] private float _gap = 1.7f;
        [SerializeField, Tooltip("Où flottent les lanternes-lotus.")] private List<Vector2> _floating = new List<Vector2>();
        [SerializeField] private Color _warm = new Color(1f, 0.62f, 0.32f);

        private readonly List<SpriteRenderer> _lanterns = new List<SpriteRenderer>();
        private readonly List<Light2D> _lights = new List<Light2D>();
        private readonly List<SpriteRenderer> _flowers = new List<SpriteRenderer>();
        private readonly List<Light2D> _flowerLights = new List<Light2D>();
        private Material _plain;

        private void Start()
        {
            foreach (Vector2 post in _posts)
            {
                for (int side = 0; side < 2; side++)
                {
                    SpriteRenderer lantern = Draw("Lanterne", post + Vector2.right * (side * _gap), _off, 10);
                    lantern.flipX = side == 0;   // la lanterne pend au-dessus de l'eau
                    _lanterns.Add(lantern);
                    _plain = lantern.sharedMaterial;
                }

                _lights.Add(Glow("Lueur des lanternes", post + new Vector2(_gap * 0.5f, 1.2f), 3.4f));
            }

            for (int i = 0; i < _floating.Count && _lotus.Length > 0; i++)
            {
                SpriteRenderer flower = Draw("Lanterne-lotus", _floating[i], _lotus[i % _lotus.Length], -8);
                flower.sharedMaterial = _glow;
                _flowers.Add(flower);
                _flowerLights.Add(Glow("Lueur du lotus", _floating[i], 1.7f));
            }
        }

        private SpriteRenderer Draw(string label, Vector2 at, Sprite sprite, int order)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            renderer.enabled = false;
            return renderer;
        }

        private Light2D Glow(string label, Vector2 at, float radius)
        {
            var go = new GameObject(label);
            go.transform.SetParent(transform, false);
            go.transform.position = at;
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = _warm;
            light.pointLightInnerRadius = radius * 0.15f;
            light.pointLightOuterRadius = radius;
            light.falloffIntensity = 0.6f;
            light.enabled = false;
            return light;
        }

        private void Update()
        {
            if (_map != null && _map.CurrentRegion != _region) return;
            int hung = LanternFestival.Hung;
            float level = LanternFestival.Ready && _cycle != null ? _cycle.LampLight : 0f;
            bool lit = level > 0.3f;
            for (int i = 0; i < _lanterns.Count; i++)
            {
                _lanterns[i].enabled = i / 2 < hung;
                _lanterns[i].sprite = lit ? _on : _off;
                _lanterns[i].sharedMaterial = lit ? _glow : _plain;
            }

            for (int i = 0; i < _lights.Count; i++)
            {
                _lights[i].enabled = lit;
                _lights[i].intensity = level * (1.1f + Mathf.Sin(Time.time * 2.3f + i * 1.7f) * 0.08f);
            }

            for (int i = 0; i < _flowers.Count; i++)
            {
                _flowers[i].enabled = _flowerLights[i].enabled = lit;
                if (!lit) continue;
                // Elles dérivent doucement, calées sur la grille de pixels.
                float t = Time.time * 0.25f + i * 2.1f;
                Vector2 at = _floating[i] + new Vector2(Mathf.Sin(t) * 0.6f, Mathf.Sin(t * 1.7f) * 0.15f);
                _flowers[i].transform.position = new Vector3(Mathf.Round(at.x * 32f) / 32f, Mathf.Round(at.y * 32f) / 32f, 0f);
                _flowers[i].color = new Color(1f, 1f, 1f, Mathf.Clamp01((level - 0.3f) * 3f));
                _flowerLights[i].transform.position = at;
                _flowerLights[i].intensity = level * 0.8f;
            }
        }
    }
}
