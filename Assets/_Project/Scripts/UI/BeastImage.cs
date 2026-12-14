using System.Threading.Tasks;
using FishAndChill.Collection;
using UnityEngine;
using UnityEngine.UI;

namespace FishAndChill.UI
{
    /// <summary>
    /// Une bête en pièces (préhistorique ou légende) vivante dans l'interface : ses pièces sont réassemblées une quinzaine de fois par seconde dans la
    /// pose donnée par <see cref="BeastMotion"/>. Le milieu de son dessin immobile reste sur l'ancre, quelle que soit la pose.
    /// Une légende est trop grande pour être redessinée entre deux images : elle l'est à côté, dans une tâche.
    /// </summary>
    public sealed class BeastImage : RawImage
    {
        private const float FrameTime = 1f / 15f;

        private BeastRig _rig;
        private Task _work;
        private bool _aside;
        private AgeStage _stage;
        private IBeastPainter _painter;
        private BeastMotion _motion;
        private Texture2D _picture;
        private float _wait;

        public static BeastImage Create(RectTransform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<BeastImage>();
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Choisit la bête et son âge (sans effet si c'est déjà elle).</summary>
        public void Show(PrehistoricSpecies species, AgeStage stage) => Show(species.Rig, stage, false);

        /// <summary>Une légende, dessinée dans une tâche à part.</summary>
        public void Show(BeastRig legend) => Show(legend, AgeStage.Adult, true);

        private void Show(BeastRig rig, AgeStage stage, bool aside)
        {
            if (_rig == rig && _stage == stage) return;
            _rig = rig;
            _stage = stage;
            _aside = aside;
            _work = null;
            _painter = rig.CreatePainter(stage);
            _motion = new BeastMotion(Random.Range(0, int.MaxValue));
            Forget();
            _picture = new Texture2D(_painter.Width, _painter.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };
            texture = _picture;
            rectTransform.pivot = rig.Pivot(stage);
            _wait = 0f;
            if (!aside) return;
            // Rien à montrer tant que la première image n'est pas prête.
            _picture.SetPixels32(new Color32[_painter.Width * _painter.Height]);
            _picture.Apply(false);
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
            if (_aside && _work != null)
            {
                if (!_work.IsCompleted) return;
                if (_work.IsFaulted) Debug.LogException(_work.Exception);
                _work = null;
                Upload();
            }

            if (_wait > 0f) return;
            _wait = Mathf.Max(0f, _wait + FrameTime);
            if (_aside)
            {
                IBeastPainter painter = _painter;
                BeastPose pose = _motion.Pose;
                _work = Task.Run(() => painter.Paint(pose));
                return;
            }

            _painter.Paint(_motion.Pose);
            Upload();
        }

        private void Upload()
        {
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
