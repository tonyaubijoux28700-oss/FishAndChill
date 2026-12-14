using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Une bête préhistorique vivante dans l'interface : ses pièces sont réassemblées une quinzaine de fois par seconde dans la
    /// pose donnée par <see cref="BeastMotion"/>. Le milieu de son dessin immobile reste sur l'ancre, quelle que soit la pose.
    /// </summary>
    public sealed class BeastImage : RawImage
    {
        private const float FrameTime = 1f / 15f;

        private PrehistoricSpecies _species;
        private AgeStage _stage;
        private IBeastPainter _painter;
        private BeastMotion _motion;
        private Texture2D _picture;
        private float _wait;

        /// <summary>Choisit la bête et son âge (sans effet si c'est déjà elle).</summary>
        public void Show(PrehistoricSpecies species, AgeStage stage)
        {
            if (_species == species && _stage == stage) return;
            _species = species;
            _stage = stage;
            _painter = species.Rig.CreatePainter(stage);
            _motion = new BeastMotion(Random.Range(0, int.MaxValue));
            Forget();
            _picture = new Texture2D(_painter.Width, _painter.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };
            texture = _picture;
            rectTransform.pivot = species.Rig.Pivot(stage);
            _wait = 0f;
        }

        /// <summary>Taille à l'écran d'un pixel du dessin.</summary>
        public void SetScale(float scale)
        {
            if (_painter != null) rectTransform.sizeDelta = new Vector2(_painter.Width, _painter.Height) * scale;
        }

        /// <summary>Avance le temps (voir <see cref="BeastMotion.Step"/>) et redessine quand il le faut.</summary>
        public void Step(float dt, float effort, float gape)
        {
            if (_painter == null) return;
            _motion.Step(dt, effort, gape);
            _wait -= dt;
            if (_wait > 0f) return;
            _wait = Mathf.Max(0f, _wait + FrameTime);
            _painter.Paint(_motion.Pose);
            _picture.SetPixels32(_painter.Result);
            _picture.Apply(false);
        }

        private void Forget()
        {
            if (_picture != null) Destroy(_picture);
        }

        protected override void OnDestroy()
        {
            Forget();
            base.OnDestroy();
        }
    }
}
