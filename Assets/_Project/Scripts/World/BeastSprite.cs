using System.Threading.Tasks;
using FishAndChill.Collection;
using UnityEngine;

namespace FishAndChill.World
{
    /// <summary>
    /// Une légende animée dans le monde : ses pièces sont réassemblées une quinzaine de fois par seconde, dans une tâche à part
    /// (dans l'interface, voir <see cref="UI.BeastImage"/>). Invisible tant que sa première image n'est pas prête.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class BeastSprite : MonoBehaviour
    {
        private const float FrameTime = 1f / 15f;
        private const float PixelsPerUnit = 32f;

        private SpriteRenderer _renderer;
        private IBeastPainter _painter;
        private BeastMotion _motion;
        private Texture2D _picture;
        private Sprite _sprite;
        private Task _work;
        private float _wait;
        private bool _ready;

        public SpriteRenderer Renderer => _renderer != null ? _renderer : _renderer = GetComponent<SpriteRenderer>();

        public void Show(BeastRig rig)
        {
            Hide();
            _painter = rig.CreatePainter(AgeStage.Adult);
            _motion = new BeastMotion(Random.Range(0, int.MaxValue));
            _picture = new Texture2D(_painter.Width, _painter.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };
            _sprite = Sprite.Create(_picture, new Rect(0f, 0f, _painter.Width, _painter.Height), rig.Pivot(AgeStage.Adult), PixelsPerUnit, 0, SpriteMeshType.FullRect);
            Renderer.sprite = _sprite;
        }

        public void Hide()
        {
            Renderer.enabled = false;
            Renderer.sprite = null;
            _painter = null;
            _work = null;
            _ready = false;
            _wait = 0f;
            Free();
        }

        /// <summary>Avance le temps (voir <see cref="BeastMotion.Step"/>) et redessine quand il le faut.</summary>
        public void Step(float dt, float effort, float gape)
        {
            if (_painter == null) return;
            _motion.Step(dt, effort, gape);
            _wait -= dt;
            if (_work != null)
            {
                if (!_work.IsCompleted) return;
                bool failed = _work.IsFaulted;
                if (failed) Debug.LogException(_work.Exception);
                _work = null;
                if (failed) return;
                _picture.SetPixels32(_painter.Result);
                _picture.Apply(false);
                _ready = true;
            }

            Renderer.enabled = _ready;
            if (_wait > 0f) return;
            _wait = Mathf.Max(0f, _wait + FrameTime);
            IBeastPainter painter = _painter;
            BeastPose pose = _motion.Pose;
            _work = Task.Run(() => painter.Paint(pose));
        }

        private void Free()
        {
            if (_sprite != null) Destroy(_sprite);
            if (_picture != null) Destroy(_picture);
        }

        private void OnDestroy() => Free();
    }
}
