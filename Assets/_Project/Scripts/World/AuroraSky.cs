using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// L'aurore boréale de la banquise, une fois l'igloo fini : son reflet sur la glace, trois rideaux verts et violets qui ondulent
    /// lentement en haut de l'écran, les nuits claires, sous les pieds des gens. Un maillage en petites colonnes, aux teintes par paliers, redessiné dix fois par seconde (ondulation pixel art).
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class AuroraSky : MonoBehaviour
    {
        private const int Columns = 200;
        private const int Bands = 7;
        private const int Curtains = 3;
        private const float ColumnWidth = 0.125f;
        private const float BandHeight = 0.5f;
        private const float FrameTime = 0.1f;

        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private DayNightCycle _cycle;
        [SerializeField] private WeatherSystem _weather;
        [SerializeField] private Color _low = new Color(0.16f, 1f, 0.52f);
        [SerializeField] private Color _high = new Color(0.56f, 0.34f, 0.94f);
        [SerializeField, Range(0f, 1f)] private float _strength = 0.42f;

        private MeshRenderer _renderer;
        private Mesh _mesh;
        private Vector3[] _vertices;
        private Color[] _colors;
        private float _level;
        private float _next;

        /// <summary>Force de l'aurore en ce moment, de 0 à 1.</summary>
        public float Level => _level;

        private void Awake()
        {
            _renderer = GetComponent<MeshRenderer>();
            _renderer.enabled = false;
            int quads = Columns * Bands * Curtains;
            _vertices = new Vector3[quads * 4];
            _colors = new Color[quads * 4];
            var triangles = new int[quads * 6];
            for (int q = 0; q < quads; q++)
            {
                int v = q * 4, t = q * 6;
                triangles[t] = v;
                triangles[t + 1] = v + 2;
                triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1;
                triangles[t + 4] = v + 2;
                triangles[t + 5] = v + 3;
            }

            _mesh = new Mesh { name = "Aurore", vertices = _vertices, triangles = triangles };
            _mesh.uv = new Vector2[quads * 4];
            _mesh.MarkDynamic();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void OnDestroy() => Destroy(_mesh);

        private void LateUpdate()
        {
            bool shown = _map != null && _map.CurrentRegion == _region && InteriorBuilding.Occupied == null && IglooBuild.Ready;
            float cover = _weather != null ? Mathf.Max(_weather.Rain, _weather.Fog, _weather.Epic) : 0f;
            float goal = shown && _cycle != null ? Mathf.Clamp01((_cycle.LampLight - 0.5f) * 2f) * (1f - Mathf.Clamp01(cover * 1.4f)) : 0f;
            _level = shown ? Mathf.MoveTowards(_level, goal, Time.deltaTime * 0.25f) : 0f;
            Camera view = Camera.main;
            _renderer.enabled = _level > 0.01f && view != null;
            if (!_renderer.enabled) return;
            Vector3 eye = view.transform.position;
            transform.position = new Vector3(eye.x, eye.y, 0f);
            if (Time.time < _next) return;
            _next = Time.time + FrameTime;
            Draw(eye.x, view.orthographicSize);
        }

        private void Draw(float eyeX, float half)
        {
            int v = 0;
            for (int curtain = 0; curtain < Curtains; curtain++)
            {
                for (int i = 0; i < Columns; i++)
                {
                    float x = (i - Columns * 0.5f) * ColumnWidth;
                    float s = x + eyeX * 0.5f;   // le ciel est loin : il défile moitié moins vite que la glace
                    float foot = half * (0.20f + curtain * 0.30f) + Fold(s, curtain, Time.time);
                    float rays = 0.58f + 0.42f * Mathf.Sin(s * 4.6f + curtain * 2f + Time.time * 0.5f) * Mathf.Sin(s * 1.5f - Time.time * 0.23f);
                    foot = Mathf.Round(foot * 32f) / 32f;
                    for (int band = 0; band < Bands; band++)
                    {
                        float up = band / (Bands - 1f);
                        Color color = Color.Lerp(_low, _high, up * 0.9f);
                        float alpha = band == 0 ? 0.85f : (1f - up) * rays;
                        color.a = Mathf.Round(alpha * 8f) / 8f * _strength * _level;
                        float bottom = band == 0 ? foot : foot + 0.2f + (band - 1) * BandHeight, top = band == 0 ? foot + 0.2f : bottom + BandHeight;
                        _vertices[v] = new Vector3(x, bottom);
                        _vertices[v + 1] = new Vector3(x + ColumnWidth, bottom);
                        _vertices[v + 2] = new Vector3(x, top);
                        _vertices[v + 3] = new Vector3(x + ColumnWidth, top);
                        for (int k = 0; k < 4; k++) _colors[v + k] = color;
                        v += 4;
                    }
                }
            }

            _mesh.vertices = _vertices;
            _mesh.colors = _colors;
            _mesh.RecalculateBounds();
        }

        /// <summary>L'ondulation du bas d'un rideau.</summary>
        private static float Fold(float x, int curtain, float time) =>
            Mathf.Sin(x * 0.35f + curtain * 1.7f + time * 0.12f) * 1.3f + Mathf.Sin(x * 0.86f + curtain - time * 0.19f) * 0.45f;
    }
}
