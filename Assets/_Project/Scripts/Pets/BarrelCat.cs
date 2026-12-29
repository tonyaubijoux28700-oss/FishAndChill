using System.Collections;
using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>
    /// Le chat sous un tonneau, dans la rue devant la boutique : quatre pattes et une queue rousse dépassent. Il se promène
    /// quand il se croit seul et se fige dès qu'on approche. E : soulever le tonneau.
    /// </summary>
    public sealed class BarrelCat : Hideout
    {
        private const float Fright = 3.4f;
        private const float Reach = 1.7f;

        private readonly Vector2 _from;
        private readonly Vector2 _to;
        private readonly Sprite[] _walk;    // 4 images, pattes sorties
        private readonly Sprite[] _still;   // 2 images, seule la queue bouge
        private readonly SpriteRenderer _barrel;
        private float _walked;
        private float _clock;
        private bool _scared;
        private bool _open;

        public BarrelCat(PetHunt hunt, PetDefinition pet, Vector2 from, Vector2 to, Sprite[] walk, Sprite[] still) : base(hunt, pet)
        {
            _from = from;
            _to = to;
            _walk = walk;
            _still = still;
            _barrel = hunt.Make("Tonneau de trop", still[0], from, 10);
        }

        private Vector2 At => _barrel.transform.position;

        public override string Prompt(Vector2 player) => Vector2.Distance(player, At) < Reach ? "soulever le tonneau" : null;

        public override void Tick(bool hiding, Vector2 player, Vector2 facing, float dt)
        {
            if (_open) return;
            _barrel.enabled = hiding;
            if (!hiding) return;
            _clock += dt;
            bool scared = Vector2.Distance(player, At) < Fright;
            if (scared && !_scared) Hunt.Pop("!", At + new Vector2(0f, 1.35f));
            _scared = scared;
            float before = HideRules.Patrol(_walked, 7f, 1.6f);
            if (!scared) _walked += dt;
            float now = HideRules.Patrol(_walked, 7f, 1.6f);
            bool moving = now != before;
            _barrel.transform.position = Vector2.Lerp(_from, _to, now);
            if (moving) _barrel.flipX = now > before == _to.x < _from.x;
            _barrel.sprite = moving ? _walk[(int)(_clock * 9f) % _walk.Length] : _still[(int)(_clock * 2f) % _still.Length];
        }

        public override IEnumerator Act(Vector2 player)
        {
            Vector2 at = At;
            _open = true;
            Hunt.Face(at - player);
            Hunt.Pop("?", player + new Vector2(0f, 1.6f));
            yield return new WaitForSeconds(0.6f);
            Hunt.Pop("...miaou ?", at + new Vector2(0f, 1.35f));
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                _barrel.transform.position = at + new Vector2(Mathf.Sin(t * 50f) * 0.04f, 0f);
                yield return null;
            }

            yield return Hunt.Think("(Un tonneau, ça ne miaule pas.)");
            Hunt.Play(Sound.SoundId.StepWood);
            SpriteRenderer cat = Hunt.Make("Chat retrouvé", Pet.Down[0], at, 10);
            _barrel.sprite = Hunt.EmptyBarrel;
            float side = player.x <= at.x ? 1f : -1f;
            for (float t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                _barrel.transform.position = HideRules.Arc(at, at + new Vector2(side * 1.1f, 0.05f), t / 0.6f, 0.9f);
                yield return null;
            }

            Hunt.Play(Sound.SoundId.StepWood);
            yield return Hunt.Rejoice(Pet, cat, "(Le chat te suit. Il garde un oeil sur le tonneau, au cas où.)");
        }
    }
}
