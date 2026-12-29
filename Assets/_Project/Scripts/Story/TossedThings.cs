using System;
using System.Collections.Generic;
using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>Des objets lancés en cloche dans une scène (capsules, panier...) et de petits nuages de fumée ; ils s'effacent tout seuls.</summary>
    public sealed class TossedThings
    {
        private sealed class Thing
        {
            public SpriteRenderer Renderer;
            public Vector2 From, To;
            public float Height, Seconds, Time, Spin, Linger, Size;
            public bool Smoke;
            public Action Done;
        }

        private readonly Transform _parent;
        private readonly Sprite _smoke;
        private readonly List<Thing> _things = new List<Thing>();

        public TossedThings(Transform parent, Sprite smoke)
        {
            _parent = parent;
            _smoke = smoke;
        }

        /// <param name="linger">Combien de temps il reste par terre, en s'effaçant.</param>
        public void Toss(Sprite sprite, Vector2 from, Vector2 to, float height, float seconds, float size = 1f, float spin = -400f, float linger = 0f, Action done = null)
        {
            Thing thing = Make(sprite, from, 42);
            thing.To = to;
            thing.Height = height;
            thing.Seconds = seconds;
            thing.Size = size;
            thing.Spin = to.x < from.x ? -spin : spin;
            thing.Linger = linger;
            thing.Done = done;
            Draw(thing);
        }

        public void Puff(Vector2 at, int count, float size = 0.8f)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * 2.4f;
                Thing thing = Make(_smoke, at, 43);
                thing.To = at + new Vector2(Mathf.Cos(angle) * 0.7f, 0.5f + Mathf.Sin(angle) * 0.35f) * size;
                thing.Seconds = 0.9f + 0.1f * (i % 3);
                thing.Size = size;
                thing.Smoke = true;
                Draw(thing);
            }
        }

        private Thing Make(Sprite sprite, Vector2 from, int order)
        {
            var go = new GameObject("Lancé");
            go.transform.SetParent(_parent, false);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            var thing = new Thing { Renderer = renderer, From = from };
            _things.Add(thing);
            return thing;
        }

        public void Tick(float dt)
        {
            // Une fin de course peut en relancer une autre : on ne parcourt que celles d'avant.
            for (int i = _things.Count - 1; i >= 0; i--)
            {
                Thing thing = _things[i];
                thing.Time += dt;
                if (thing.Time >= thing.Seconds && thing.Done != null)
                {
                    Action done = thing.Done;
                    thing.Done = null;
                    done();
                }

                if (thing.Time >= thing.Seconds + thing.Linger)
                {
                    UnityEngine.Object.Destroy(thing.Renderer.gameObject);
                    _things.Remove(thing);
                    continue;
                }

                Draw(thing);
            }
        }

        private static void Draw(Thing thing)
        {
            float k = Mathf.Clamp01(thing.Time / thing.Seconds);
            float rest = thing.Linger > 0f ? Mathf.Clamp01((thing.Time - thing.Seconds) / thing.Linger) : 0f;
            Transform at = thing.Renderer.transform;
            at.position = Vector2.Lerp(thing.From, thing.To, k) + new Vector2(0f, Mathf.Sin(k * Mathf.PI) * thing.Height + Mathf.Abs(Mathf.Sin(rest * Mathf.PI * 2f)) * 0.25f * (1f - rest));
            at.localRotation = Quaternion.Euler(0f, 0f, thing.Spin * Mathf.Min(thing.Time, thing.Seconds));
            at.localScale = Vector3.one * (thing.Smoke ? thing.Size * (0.4f + 0.8f * k) : thing.Size);
            thing.Renderer.color = new Color(1f, 1f, 1f, thing.Smoke ? 0.8f * (1f - k) : 1f - Mathf.Clamp01(rest * 2f - 1f));
        }

        public void Clear()
        {
            foreach (Thing thing in _things) if (thing.Renderer != null) UnityEngine.Object.Destroy(thing.Renderer.gameObject);
            _things.Clear();
        }
    }
}
