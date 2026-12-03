using UnityEngine;

namespace FishAndChill.Fishing
{
    /// <summary>
    /// Gouttes, bulles et écume en pixel art autour du bouchon et du poisson : la gerbe du plouf, les bulles de la touche,
    /// le sillage et les gerbes du combat. Chaque grain est un pixel du monde (16 par case), calé sur la grille ; une goutte
    /// est lancée en l'air (hauteur simulée, vue de dessus) et retombe dans l'eau.
    /// </summary>
    public sealed class WaterSplashes
    {
        private const float PixelsPerUnit = 16f;
        private const int Capacity = 64;

        private static readonly Color DropBright = new Color(0.91f, 0.98f, 1f, 1f);
        private static readonly Color DropFalling = new Color(0.62f, 0.84f, 0.90f, 1f);
        private static readonly Color Bubble = new Color(0.80f, 0.93f, 0.97f, 0.9f);
        private static readonly Color Foam = new Color(0.85f, 0.95f, 0.98f, 0.8f);

        private enum Kind { Drop, Bubble, Foam }

        private struct Grain
        {
            public Kind Kind;
            public Vector2 Position;
            public Vector2 Velocity;
            public float Height;
            public float Lift;
            public float Age;
            public float Life;
            public float Seed;
        }

        private readonly SpriteRenderer[] _renderers = new SpriteRenderer[Capacity];
        private readonly Grain[] _grains = new Grain[Capacity];
        private readonly bool[] _alive = new bool[Capacity];
        private int _next;

        public WaterSplashes(Transform parent, int sortingOrder)
        {
            var root = new GameObject("Gouttes et bulles");
            root.transform.SetParent(parent, false);
            Sprite pixel = CreatePixelSprite();
            for (int i = 0; i < Capacity; i++)
            {
                var go = new GameObject("Goutte");
                go.transform.SetParent(root.transform, false);
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = pixel;
                renderer.sortingOrder = sortingOrder;
                renderer.enabled = false;
                _renderers[i] = renderer;
            }
        }

        /// <summary>Gerbe de gouttes qui jaillit de <paramref name="at"/> et retombe (plus forte avec <paramref name="strength"/>).</summary>
        public void Splash(Vector2 at, int count, float strength)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(0.35f, 0.9f) * strength;
                Spawn(new Grain
                {
                    Kind = Kind.Drop,
                    Position = at + new Vector2(Random.Range(-0.05f, 0.05f), 0f),
                    Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.45f) * speed,
                    Lift = Random.Range(1.1f, 1.9f) * strength,
                    Life = 2f,
                });
            }
        }

        /// <summary>Bulles qui remontent du bouchon tiré sous l'eau.</summary>
        public void Bubbles(Vector2 at, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Spawn(new Grain
                {
                    Kind = Kind.Bubble,
                    Position = at + new Vector2(Random.Range(-0.12f, 0.12f), Random.Range(-0.1f, 0f)),
                    Velocity = new Vector2(0f, Random.Range(0.45f, 0.75f)),
                    Life = Random.Range(0.5f, 0.9f),
                    Age = -i * 0.09f,   // les bulles sortent l'une après l'autre
                    Seed = Random.Range(0f, 10f),
                });
            }
        }

        /// <summary>Écume du sillage : deux grains qui s'écartent de chaque côté du poisson qui file vers <paramref name="heading"/>.</summary>
        public void Wake(Vector2 at, Vector2 heading)
        {
            Vector2 along = heading.sqrMagnitude > 0.0001f ? heading.normalized : Vector2.right;
            Vector2 across = new Vector2(-along.y, along.x);
            for (int side = -1; side <= 1; side += 2)
            {
                Spawn(new Grain
                {
                    Kind = Kind.Foam,
                    Position = at + across * side * 0.07f,
                    Velocity = across * side * 0.35f - along * 0.1f,
                    Life = 0.55f,
                });
            }
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (!_alive[i])
                {
                    continue;
                }

                ref Grain grain = ref _grains[i];
                grain.Age += deltaTime;
                if (grain.Age < 0f)
                {
                    _renderers[i].enabled = false;
                    continue;
                }

                grain.Position += grain.Velocity * deltaTime;
                Color color;
                Vector2 shown = grain.Position;
                switch (grain.Kind)
                {
                    case Kind.Drop:
                        // Vue de dessus : la goutte monte puis retombe (hauteur simulée) ; elle disparaît en touchant l'eau.
                        grain.Height += grain.Lift * deltaTime;
                        grain.Lift -= 7f * deltaTime;
                        if (grain.Height < 0f)
                        {
                            Kill(i);
                            continue;
                        }

                        shown += Vector2.up * grain.Height;
                        color = grain.Lift > 0f ? DropBright : DropFalling;
                        break;
                    case Kind.Bubble:
                        shown += Vector2.right * Mathf.Sin(grain.Age * 14f + grain.Seed) * 0.03f;
                        color = Bubble;
                        color.a *= 1f - grain.Age / grain.Life;
                        break;
                    default:
                        grain.Velocity *= Mathf.Max(0f, 1f - 3f * deltaTime);
                        color = Foam;
                        color.a *= 1f - grain.Age / grain.Life;
                        break;
                }

                if (grain.Age >= grain.Life)
                {
                    Kill(i);
                    continue;
                }

                SpriteRenderer renderer = _renderers[i];
                renderer.enabled = true;
                renderer.color = color;
                renderer.transform.position = new Vector3(
                    (Mathf.Floor(shown.x * PixelsPerUnit) + 0.5f) / PixelsPerUnit,
                    (Mathf.Floor(shown.y * PixelsPerUnit) + 0.5f) / PixelsPerUnit, 0f);
            }
        }

        /// <summary>Tout effacer (ligne remontée).</summary>
        public void Clear()
        {
            for (int i = 0; i < Capacity; i++)
            {
                Kill(i);
            }
        }

        private void Spawn(Grain grain)
        {
            int slot = _next;
            _next = (_next + 1) % Capacity;
            _grains[slot] = grain;
            _alive[slot] = true;
        }

        private void Kill(int i)
        {
            _alive[i] = false;
            _renderers[i].enabled = false;
        }

        private static Sprite CreatePixelSprite()
        {
            var texture = new Texture2D(1, 1) { filterMode = FilterMode.Point };
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), PixelsPerUnit);
        }
    }
}
