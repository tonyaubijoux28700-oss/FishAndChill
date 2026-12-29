using System.Collections;
using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>
    /// La poule sur la girouette de la chaumière de Mamie Rose : elle tourne avec le vent, glousse, pond un oeuf sur la tête
    /// du pêcheur, et descend pour un ver. La girouette, elle, reste sur le toit toute la partie.
    /// </summary>
    public sealed class WeathervaneHen : Hideout
    {
        private const float Reach = 3.4f;

        private readonly Vector2 _roof;
        private readonly Vector2 _yard;
        private readonly SpriteRenderer _arrow;
        private readonly SpriteRenderer _hen;
        private readonly Sprite _egg;
        private readonly Sprite _worm;
        private float _time;
        private float _nextCluck = 2f;
        private bool _laid;
        private bool _down;

        public WeathervaneHen(PetHunt hunt, PetDefinition pet, Vector2 roof, Vector2 yard, Sprite mast, Sprite arrow, Sprite egg, Sprite worm) : base(hunt, pet)
        {
            _roof = roof;
            _yard = yard;
            _egg = egg;
            _worm = worm;
            hunt.Make("Girouette - Mât", mast, roof, 11);
            _arrow = hunt.Make("Girouette - Flèche", arrow, roof + new Vector2(0f, 0.6f), 11);
            _hen = hunt.Make("Girouette - Poule", pet.Side[0], roof + new Vector2(0f, 0.78f), 12);
        }

        public override string Prompt(Vector2 player) =>
            Vector2.Distance(player, _yard) > Reach ? null : _laid ? "poser un ver par terre" : "observer la girouette";

        public override void Tick(bool hiding, Vector2 player, Vector2 facing, float dt)
        {
            _time += dt;
            float angle = HideRules.Vane(_time);
            float cos = Mathf.Cos(angle);
            float width = Mathf.Max(0.14f, Mathf.Abs(cos)) * (cos < 0f ? -1f : 1f);
            _arrow.transform.localScale = new Vector3(width, 1f, 1f);
            if (_down) return;
            _hen.enabled = hiding;
            _hen.transform.localScale = new Vector3(width, 1f, 1f);
            if (!hiding || Vector2.Distance(player, _yard) > 8f) return;
            _nextCluck -= dt;
            if (_nextCluck > 0f) return;
            _nextCluck = 4.5f;
            Hunt.Pop("Cot ?", _roof + new Vector2(1.3f, 1.3f));
        }

        public override IEnumerator Act(Vector2 player)
        {
            Hunt.Face(_laid ? Vector2.down : Vector2.up);
            if (!_laid)
            {
                yield return new WaitForSeconds(0.5f);
                Hunt.Pop("Cooot !", _roof + new Vector2(1.3f, 1.3f));
                SpriteRenderer egg = Hunt.Make("Oeuf", _egg, _roof, 101);
                Vector2 from = _roof + new Vector2(0f, 0.7f), head = player + new Vector2(0f, 1.35f);
                for (float t = 0f; t < 0.8f; t += Time.deltaTime)
                {
                    float k = t / 0.8f;
                    egg.transform.position = HideRules.Arc(from, head, k * k, 0.4f);
                    egg.transform.rotation = Quaternion.Euler(0f, 0f, k * 340f);
                    yield return null;
                }

                Object.Destroy(egg.gameObject);
                Hunt.Play(Sound.SoundId.FossilCrack);
                Hunt.Pop("POC !", head + new Vector2(0f, 0.2f));
                yield return new WaitForSeconds(0.6f);
                _laid = true;
                yield return Hunt.Think("(La girouette de Mamie Rose vient de pondre.)", "(Une poule, ça ne résiste pas à un bon ver...)");
                yield break;
            }

            Vector2 ground = player + new Vector2(player.x > _yard.x ? -1f : 1f, -0.1f);
            SpriteRenderer worm = Hunt.Make("Ver", _worm, ground, 10);
            Hunt.Play(Sound.SoundId.StepGrass);
            yield return new WaitForSeconds(0.9f);
            Hunt.Pop("COOOT !", _roof + new Vector2(1.3f, 1.3f));
            _down = true;
            _hen.transform.localScale = Vector3.one;
            Vector2 perch = _hen.transform.position;
            for (float t = 0f; t < 1.1f; t += Time.deltaTime)
            {
                float k = t / 1.1f;
                _hen.transform.position = HideRules.Arc(perch, ground, k * k * (1.6f - 0.6f * k), 0.5f);
                _hen.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 22f) * 10f);
                _hen.sprite = Pet.Side[1 + (int)(t * 16f) % 2];
                _hen.flipX = ground.x < perch.x;
                yield return null;
            }

            _hen.transform.SetPositionAndRotation(ground, Quaternion.identity);
            _hen.sortingOrder = 10;
            for (float t = 0f; t < 1f; t += Time.deltaTime)
            {
                _hen.sprite = Pet.Side[(int)(t * 8f) % 2];   // elle picore
                yield return null;
            }

            Object.Destroy(worm.gameObject);
            yield return Hunt.Rejoice(Pet, _hen, "(La poule te suit. Elle a l'air d'attendre un deuxième ver.)");
        }
    }
}
