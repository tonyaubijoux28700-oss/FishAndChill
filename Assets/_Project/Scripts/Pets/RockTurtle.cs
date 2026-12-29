using System.Collections;
using UnityEngine;

namespace FishAndChill.Pets
{
    /// <summary>
    /// La tortue sous un rocher, sur la plage du phare : « un, deux, trois, soleil ». Elle avance dans le dos du pêcheur et
    /// se fige dès qu'il se retourne. E : soulever le rocher.
    /// </summary>
    public sealed class RockTurtle : Hideout
    {
        private const float Reach = 1.8f;
        private const float Notice = 11f;
        private const float Speed = 1.7f;
        private const float RockScale = 1.15f;

        private readonly Vector2 _home;
        private readonly float _max;
        private readonly SpriteRenderer _rock;
        private readonly SpriteRenderer _turtle;
        private float _time;
        private float _nextTap;
        private bool _open;

        public RockTurtle(PetHunt hunt, PetDefinition pet, Vector2 home, float maxX, Sprite rock) : base(hunt, pet)
        {
            _home = home;
            _max = maxX;
            _turtle = hunt.Make("Tortue cachée", pet.Side[0], home, 10);
            _rock = hunt.Make("Rocher louche", rock, home, 10);
            _rock.transform.localScale = Vector3.one * RockScale;
        }

        private Vector2 At => _turtle.transform.position;

        public override string Prompt(Vector2 player) => Vector2.Distance(player, At) < Reach ? "soulever le rocher" : null;

        public override void Tick(bool hiding, Vector2 player, Vector2 facing, float dt)
        {
            if (_open) return;
            _rock.enabled = hiding;
            Vector2 at = At;
            bool near = hiding && Vector2.Distance(player, at) < Notice;
            float x = at.x;
            if (near && !HideRules.Watching(player, facing, at)) x = HideRules.Creep(at.x, player.x, _home.x, _max, 1.6f, Speed * dt);
            bool moving = x != at.x;
            _turtle.enabled = moving;
            Vector2 lift = Vector2.zero;
            if (moving)
            {
                _time += dt;
                _turtle.sprite = Pet.Side[1 + (int)(_time * 12f) % 2];
                _turtle.flipX = x < at.x;
                lift = new Vector2(0f, (9f + Mathf.Abs(Mathf.Sin(_time * 16f)) * 2f) / 32f);
                _nextTap -= dt;
                if (_nextTap <= 0f)
                {
                    _nextTap = 1.3f;
                    Hunt.Pop("tap tap tap", at + new Vector2(0f, 1.3f));
                }
            }

            at.x = x;
            _turtle.transform.position = at;
            // Le rocher reste juste devant la tortue, quel que soit le tri.
            _rock.sortingOrder = moving ? 11 : 10;
            _rock.transform.position = at + lift;
        }

        public override IEnumerator Act(Vector2 player)
        {
            _open = true;
            Vector2 at = At;
            Hunt.Face(at - player);
            Hunt.Pop("!", player + new Vector2(0f, 1.6f));
            yield return Hunt.Think("(Ce rocher n'était pas là tout à l'heure...)");
            Hunt.Play(Sound.SoundId.StepStone);
            _turtle.enabled = true;
            _turtle.flipX = false;
            _turtle.sprite = Pet.Idle[0];
            float side = player.x <= at.x ? 1f : -1f;
            for (float t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                _rock.transform.position = HideRules.Arc(at, at + new Vector2(side * 1.2f, 0.05f), t / 0.6f, 0.8f);
                yield return null;
            }

            Hunt.Play(Sound.SoundId.StepSand);
            yield return Hunt.Rejoice(Pet, _turtle, "(La tortue te suit. À fond. Enfin, à son fond.)");
        }
    }
}
