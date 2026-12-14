using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// La salle de la nurserie : un bassin s'allume quand un petit y vit, il y nage à sa taille, et le fossile entier attend
    /// dans la cuve de réanimation. Connaît aussi les fiches des espèces pour <see cref="UI.NurseryView"/>.
    /// </summary>
    public sealed class NurseryRoom : MonoBehaviour
    {
        private const float Pixel = 1f / 32f;

        /// <summary>Milieu de l'eau d'un bassin et du liquide de la cuve, au-dessus de leur pied.</summary>
        private const float WaterY = 62f * Pixel;
        private const float VatY = 80f * Pixel;
        private const float WaterHalf = 46f;

        [SerializeField] private LabBuilding _lab;
        [SerializeField] private PlayerProgress _progress;
        [SerializeField] private PrehistoricSpecies[] _species = new PrehistoricSpecies[0];
        [SerializeField, Tooltip("Fond allumé de chaque bassin, avec son décor.")] private Sprite[] _litBacks = new Sprite[0];
        [SerializeField] private Sprite _darkBack;
        [SerializeField] private Sprite _litFront;
        [SerializeField] private Sprite _darkFront;
        [SerializeField] private SpriteRenderer[] _backs = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer[] _babies = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer[] _fronts = new SpriteRenderer[0];
        [SerializeField] private SpriteRenderer _fossil;

        private readonly float[] _x = new float[Nursery.TankCount];
        private readonly float[] _direction = { 1f, -1f, 1f };

        /// <summary>Toutes les espèces préhistoriques, dans l'ordre de la table.</summary>
        public System.Collections.Generic.IReadOnlyList<PrehistoricSpecies> Species => _species;

        public PrehistoricSpecies Find(string id) => System.Array.Find(_species, s => s != null && s.Id == id);

        /// <summary>Le premier fossile complet qui attend d'être ranimé (null : aucun).</summary>
        public PrehistoricSpecies Waiting()
        {
            FossilHunt hunt = _progress.Fossils;
            return System.Array.Find(_species, s => s != null && !hunt.IsRevived(s.Id) && hunt.FoundPieces(s.Id, s.Pieces.Count) == s.Pieces.Count);
        }

        /// <summary>Les bêtes relâchées, dans l'ordre de la table.</summary>
        public System.Collections.Generic.IEnumerable<PrehistoricSpecies> Released()
        {
            foreach (PrehistoricSpecies s in _species) if (s != null && _progress.Nursery.IsReleased(s.Id)) yield return s;
        }

        private void Update()
        {
            if (_lab == null || !_lab.InNursery || _progress == null) return;
            for (int i = 0; i < Nursery.TankCount; i++) UpdateTank(i);

            PrehistoricSpecies waiting = Waiting();
            _fossil.enabled = waiting != null;
            if (waiting == null) return;
            _fossil.sprite = waiting.SmallFossil;
            _fossil.transform.localPosition = new Vector3(0f, VatY + Mathf.Round(Mathf.Sin(Time.time * 1.6f) * 2f) * Pixel, 0f);
        }

        private void UpdateTank(int i)
        {
            PrehistoricSpecies species = Find(_progress.Nursery.SpeciesIn(i));
            bool lit = species != null;
            _backs[i].sprite = lit ? _litBacks[i] : _darkBack;
            _fronts[i].sprite = lit ? _litFront : _darkFront;
            SpriteRenderer baby = _babies[i];
            baby.enabled = lit;
            if (!lit) return;

            // Il va et vient d'un bord à l'autre ; un adulte occupe presque tout le bassin.
            baby.sprite = species.SmallAtAge(_progress.Nursery.Stage(i));
            float range = Mathf.Max(1f, WaterHalf - baby.sprite.rect.width * 0.5f);
            _x[i] += _direction[i] * Time.deltaTime * 7f;
            if (Mathf.Abs(_x[i]) > range)
            {
                _x[i] = Mathf.Clamp(_x[i], -range, range);
                _direction[i] = -_direction[i];
            }

            baby.flipX = _direction[i] < 0f;
            float bob = Mathf.Round(Mathf.Sin(Time.time * 1.3f + i * 2f) * 2f);
            baby.transform.localPosition = new Vector3(Mathf.Round(_x[i]) * Pixel, WaterY + bob * Pixel, 0f);
        }
    }
}
