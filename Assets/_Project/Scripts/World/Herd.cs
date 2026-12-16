using System.Collections.Generic;
using FishAndChill.Player;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Le troupeau d'une prairie : chaque bête vit sa vie (<see cref="GrazingAnimal"/>) et barre le passage quand elle est
    /// arrêtée (on en fait le tour). Ne tourne que quand le joueur est dans la région.
    /// </summary>
    public sealed class Herd : MonoBehaviour
    {
        private const float BodyHalf = 0.7f;
        private const float StepSeconds = 0.28f;

        [SerializeField] private WorldMap _map;
        [SerializeField] private int _region;
        [SerializeField] private PlayerMovement _player;
        [SerializeField, Tooltip("Tête vers la droite : debout, broute, pas, pas.")] private Sprite[] _frames = new Sprite[0];
        [SerializeField, Tooltip("Coin de prairie de chaque bête, dans le monde.")] private List<Vector2> _spots = new List<Vector2>();
        [SerializeField, Min(0.5f)] private float _radius = 2.2f;
        [SerializeField, Min(0.05f)] private float _speed = 0.45f;

        private sealed class Beast
        {
            public GrazingAnimal Animal;
            public SpriteRenderer Renderer;
            public Rect Block;
            public bool Blocking;
            public float Walked;
        }

        private readonly List<Beast> _beasts = new List<Beast>();
        private Beast _moving;

        private void Start()
        {
            if (_map == null || _frames.Length < 4)
            {
                enabled = false;
                return;
            }

            for (int i = 0; i < _spots.Count; i++)
            {
                var go = new GameObject($"Vache {i + 1}");
                go.transform.SetParent(transform, false);
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sortingOrder = 10;
                renderer.spriteSortPoint = SpriteSortPoint.Pivot;
                var beast = new Beast { Animal = new GrazingAnimal(_spots[i], _radius, _speed, 41 + i * 23), Renderer = renderer };
                _beasts.Add(beast);
                Show(beast);
            }
        }

        private void Update()
        {
            if (_map.CurrentRegion != _region || InteriorBuilding.Occupied != null) return;
            foreach (Beast beast in _beasts)
            {
                _moving = beast;
                beast.Animal.Step(Time.deltaTime, Free);
                bool walking = beast.Animal.Current == GrazingAnimal.Mood.Walk;
                beast.Walked = walking ? beast.Walked + Time.deltaTime : 0f;
                if (walking && beast.Blocking)
                {
                    _map.RemoveObstacle(beast.Block);
                    beast.Blocking = false;
                }
                else if (!walking && !beast.Blocking && !NearPlayer(beast.Animal.Position, 1.3f))   // jamais sur les pieds du pêcheur
                {
                    beast.Block = BlockAt(beast.Animal.Position);
                    _map.AddObstacle(beast.Block);
                    beast.Blocking = true;
                }

                Show(beast);
            }
        }

        private static Rect BlockAt(Vector2 feet) => new Rect(feet.x - BodyHalf, feet.y - 0.05f, BodyHalf * 2f, 0.4f);

        private bool NearPlayer(Vector2 at, float distance) => _player != null && Vector2.Distance(_player.transform.position, at) < distance;

        private bool Free(Vector2 at)
        {
            foreach (Beast other in _beasts)
            {
                if (other != _moving && Mathf.Abs(other.Animal.Position.x - at.x) < 2f && Mathf.Abs(other.Animal.Position.y - at.y) < 0.9f) return false;
            }

            if (NearPlayer(at, 1.2f)) return false;
            // Son propre pied ne doit pas la retenir : on l'ôte le temps de regarder.
            if (_moving.Blocking) _map.RemoveObstacle(_moving.Block);
            bool free = _map.CanStandAt(at, 0.2f) && _map.CanStandAt(at + Vector2.left * BodyHalf, 0.2f) && _map.CanStandAt(at + Vector2.right * BodyHalf, 0.2f);
            if (_moving.Blocking) _map.AddObstacle(_moving.Block);
            return free;
        }

        private void Show(Beast beast)
        {
            GrazingAnimal animal = beast.Animal;
            int frame = animal.Current == GrazingAnimal.Mood.Graze ? 1
                : animal.Current == GrazingAnimal.Mood.Look ? 0
                : 2 + (int)(beast.Walked / StepSeconds) % 2;
            beast.Renderer.sprite = _frames[frame];
            beast.Renderer.flipX = animal.FacesLeft;
            beast.Renderer.transform.position = animal.Position;
        }
    }
}
