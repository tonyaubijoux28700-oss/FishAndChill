using System.Collections;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.Story
{
    /// <summary>
    /// Un personnage de scène écrite (<see cref="PetSeller"/>, <see cref="CardSeller"/>) : ses neuf images de marche (face, dos,
    /// côté vers la droite, trois chacun), où il se tient et comment il marche. Il traverse tout : c'est la scène qui choisit son chemin.
    /// </summary>
    public sealed class StoryActor
    {
        public const int Frames = 9;
        private const float WalkSpeed = 5.2f;

        private readonly SpriteRenderer _renderer;
        private readonly Sprite[] _sprites;

        public StoryActor(string name, Transform parent, Sprite[] sprites)
        {
            _sprites = sprites;
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            _renderer = go.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = 10;
            _renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            _renderer.enabled = false;
        }

        public Vector2 Feet
        {
            get => _renderer.transform.position;
            set => _renderer.transform.position = value;
        }

        public bool Visible
        {
            get => _renderer.enabled;
            set => _renderer.enabled = value;
        }

        public IEnumerator Walk(Vector2 target)
        {
            float time = 0f;
            while (Vector2.Distance(Feet, target) > 0.03f)
            {
                Vector2 step = Vector2.MoveTowards(Feet, target, WalkSpeed * Time.deltaTime) - Feet;
                time += Time.deltaTime;
                Feet += step;
                Show(step, time);
                yield return null;
            }
        }

        /// <summary>L'image selon la direction et les pas (à l'arrêt : <paramref name="time"/> nul).</summary>
        public void Show(Vector2 facing, float time = 0f)
        {
            bool side = Mathf.Abs(facing.x) >= Mathf.Abs(facing.y) && facing.x != 0f;
            int first = side ? 6 : facing.y > 0f ? 3 : 0;
            _renderer.sprite = _sprites[first + (time > 0f ? PlayerAnimator.WalkFrameIndex(time, 11f, 3) : 0)];
            _renderer.flipX = side && facing.x < 0f;
        }
    }
}
