using FishAndChill.Story;
using UnityEngine;

namespace FishAndChill.Villagers
{
    /// <summary>Le tableau de Camille dans le décor : sur son chevalet, étape par étape, ou fini au mur de la maison du pêcheur.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PaintingEasel : MonoBehaviour
    {
        [SerializeField, Tooltip("Le chevalet à chaque étape du tableau (vide : le tableau offert, au mur).")] private Sprite[] _stages = new Sprite[0];

        private SpriteRenderer _renderer;

        private void Start() => _renderer = GetComponent<SpriteRenderer>();

        private void Update()
        {
            if (_stages.Length == 0) _renderer.enabled = LakePainting.Given;
            else _renderer.sprite = _stages[Mathf.Min(LakePainting.OnEasel, _stages.Length - 1)];
        }
    }
}
