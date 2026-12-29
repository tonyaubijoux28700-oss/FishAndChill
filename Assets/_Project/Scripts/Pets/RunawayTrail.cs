using System.Collections.Generic;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>
    /// Les animaux retrouvés, à la queue leu leu derrière le pêcheur jusqu'à l'animalerie. Quand on franchit une porte ou
    /// qu'on voyage, ils rejoignent aussitôt le pêcheur. <see cref="SendHome"/> les fait rentrer (et disparaître) par une porte.
    /// </summary>
    public sealed class RunawayTrail
    {
        private const float Gap = 1.05f;
        private const float SnapDistance = 9f;
        private const int Length = 140;

        private sealed class Walker
        {
            public PetDefinition Pet;
            public SpriteRenderer Renderer;
            public Vector2 Facing;
            public float Time;
            public SpriteRenderer Carried;
        }

        private readonly List<Walker> _walkers = new List<Walker>();
        private readonly List<Vector2> _trail = new List<Vector2>();
        private Vector2? _home;

        public int Count => _walkers.Count;

        public bool Has(PetDefinition pet) => _walkers.Exists(w => w.Pet == pet);

        public void Add(PetDefinition pet, SpriteRenderer renderer) =>
            _walkers.Add(new Walker { Pet = pet, Renderer = renderer, Facing = Vector2.down });

        public void Remove(PetDefinition pet)
        {
            Walker walker = _walkers.Find(w => w.Pet == pet);
            if (walker == null) return;
            Object.Destroy(walker.Renderer.gameObject);
            _walkers.Remove(walker);
        }

        /// <summary>Où se trouve cet animal ; null s'il n'est pas dans la file.</summary>
        public Vector2? At(PetDefinition pet)
        {
            Walker walker = _walkers.Find(w => w.Pet == pet);
            return walker != null ? (Vector2)walker.Renderer.transform.position : (Vector2?)null;
        }

        /// <summary>L'animal porte ceci dans le bec (null : plus rien).</summary>
        public void Carry(PetDefinition pet, Sprite sprite)
        {
            Walker walker = _walkers.Find(w => w.Pet == pet);
            if (walker == null) return;
            if (walker.Carried == null)
            {
                if (sprite == null) return;
                var go = new GameObject("Dans le bec");
                go.transform.SetParent(walker.Renderer.transform, false);
                walker.Carried = go.AddComponent<SpriteRenderer>();
                walker.Carried.sortingOrder = 11;   // devant lui
                Hold(walker);
            }

            walker.Carried.sprite = sprite;
        }

        private static void Hold(Walker walker)
        {
            Vector2 facing = walker.Facing;
            bool side = Mathf.Abs(facing.x) >= Mathf.Abs(facing.y) && facing.x != 0f;
            walker.Carried.enabled = side || facing.y <= 0f;
            walker.Carried.transform.localPosition = side ? new Vector3(facing.x < 0f ? -0.53f : 0.53f, 0.6f) : new Vector3(0f, 0.42f);
            walker.Carried.transform.localRotation = Quaternion.Euler(0f, 0f, side ? (facing.x < 0f ? 14f : -14f) : 0f);
        }

        public void Clear()
        {
            foreach (Walker walker in _walkers) if (walker.Renderer != null) Object.Destroy(walker.Renderer.gameObject);
            _walkers.Clear();
        }

        public void SendHome(Vector2 door) => _home = door;

        public void Tick(Vector2 player, float dt)
        {
            if (_walkers.Count == 0) return;
            if (_trail.Count > 0 && Vector2.Distance(_trail[0], player) > SnapDistance) _trail.Clear();
            if (_trail.Count == 0 || Vector2.Distance(_trail[0], player) > 0.05f)
            {
                _trail.Insert(0, player);
                if (_trail.Count > Length) _trail.RemoveAt(_trail.Count - 1);
            }

            for (int i = _walkers.Count - 1; i >= 0; i--)
            {
                Walker walker = _walkers[i];
                Vector2 at = walker.Renderer.transform.position;
                bool snapped = !_home.HasValue && Vector2.Distance(at, player) > SnapDistance;
                if (snapped) at = player + Vector2.left * (0.8f + 0.5f * i);
                // Trop peu de chemin parcouru : ils restent où ils sont plutôt que de s'empiler sous le pêcheur.
                Vector2 target = _home ?? PetMath.FollowPoint(_trail, Gap * (i + 1));
                Vector2 to = target - at;
                bool settled = !_home.HasValue && Vector2.Distance(at, player) < Gap * (i + 1) * 0.85f;
                bool moving = to.magnitude > 0.06f && !settled && !snapped;
                if (moving)
                {
                    float calm = walker.Pet.Kind == PetKind.Turtle ? 2.2f : 3.2f;
                    Vector2 step = Vector2.ClampMagnitude(to, Mathf.Max(calm, _home.HasValue ? 0f : to.magnitude * 3f) * dt);
                    at += step;
                    walker.Facing = step;
                    walker.Time += dt;
                }
                else
                {
                    walker.Time = 0f;
                    walker.Facing = player - at;
                    if (_home.HasValue)
                    {
                        Object.Destroy(walker.Renderer.gameObject);
                        _walkers.RemoveAt(i);
                        continue;
                    }
                }

                walker.Renderer.transform.position = at;
                Draw(walker.Pet, walker.Renderer, walker.Facing, walker.Time);
                if (walker.Carried != null) Hold(walker);
            }
        }

        /// <summary>L'image de l'animal selon sa direction et ses pas (à l'arrêt : <paramref name="time"/> nul).</summary>
        public static void Draw(PetDefinition pet, SpriteRenderer renderer, Vector2 facing, float time)
        {
            bool side = Mathf.Abs(facing.x) >= Mathf.Abs(facing.y) && facing.x != 0f;
            Sprite[] frames = side ? pet.Side : facing.y > 0f ? pet.Up : pet.Down;
            if (frames == null || frames.Length == 0) return;
            int frame = time > 0f ? PlayerAnimator.WalkFrameIndex(time, 7f, frames.Length) : 0;
            renderer.sprite = frames[Mathf.Clamp(frame, 0, frames.Length - 1)];
            renderer.flipX = side && facing.x < 0f;
        }
    }
}
