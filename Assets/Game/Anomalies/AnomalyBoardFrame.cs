using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Anomalies
{
    /// <summary>Sits on the board's free area and keeps the decorative frame tightly around the picture that the aspect fitter actually shows, instead of around the whole free area.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class AnomalyBoardFrame : UIBehaviour
    {
        [SerializeField] private RectTransform _frame;
        [SerializeField] private AspectRatioFitter _pictureFitter;
        [Tooltip("Frame border outside the picture in parent units: left, bottom, right, top.")]
        [SerializeField] private Vector4 _padding = new Vector4(30f, 39f, 32f, 24f);

        [Tooltip("Desired free space between the visible picture (its decorative frame's outer edge) and the screen edges in parent units: left, bottom, right, top.")]
        [SerializeField] private Vector4 _screenMargin = new Vector4(12f, 12f, 12f, 12f);
        [Tooltip("Gap between the picture's visible top edge (frame) and the HUD above it, in parent units. Negative values let the picture go under the HUD.")]
        [SerializeField] private float _hudOffsetTop = 8f;
        [Tooltip("Gap between the picture's visible bottom edge (frame) and the HUD below it, in parent units. Negative values let the picture go under the HUD.")]
        [SerializeField] private float _hudOffsetBottom = 8f;
        [Tooltip("Shrinks the decorative contour: 0 keeps the authored border, 1 removes it, so the picture grows.")]
        [Range(0f, 1f)] [SerializeField] private float _contourReduction;

        /// <summary>Frame border outside the picture in parent units after the contour reduction: left, bottom, right, top.</summary>
        public Vector4 Padding { get { return _padding * (1f - _contourReduction); } }

        /// <summary>The configured spacing around the picture, consumed by <see cref="AnomalyBoardLayout"/>.</summary>
        public AnomalyBoardSpacing Spacing { get { return new AnomalyBoardSpacing(Padding, _screenMargin, _hudOffsetTop, _hudOffsetBottom); } }

        /// <summary>Recomputes the frame so it surrounds the picture rectangle that the fitter produces inside this free area.</summary>
        public void Fit()
        {
            var area = (RectTransform)transform;
            var parent = (RectTransform)_frame.parent;
            var free = area.rect.size;
            var ratio = _pictureFitter.aspectRatio;
            if (free.x <= 0f || free.y <= 0f || ratio <= 0f)
                return;
            var picture = free.x / free.y > ratio ? new Vector2(free.y * ratio, free.y) : new Vector2(free.x, free.x / ratio);
            var padding = Padding;
            var min = area.rect.center - picture * 0.5f - new Vector2(padding.x, padding.y);
            var max = area.rect.center + picture * 0.5f + new Vector2(padding.z, padding.w);
            var parentMin = parent.InverseTransformPoint(area.TransformPoint(min));
            var parentMax = parent.InverseTransformPoint(area.TransformPoint(max));
            var size = new Vector2(parentMax.x - parentMin.x, parentMax.y - parentMin.y);
            var center = new Vector2(parentMin.x, parentMin.y) + size * 0.5f;
            _frame.anchorMin = new Vector2(0.5f, 0.5f);
            _frame.anchorMax = new Vector2(0.5f, 0.5f);
            _frame.pivot = new Vector2(0.5f, 0.5f);
            _frame.sizeDelta = size;
            _frame.anchoredPosition = center - parent.rect.center;
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            if (_frame != null && _pictureFitter != null)
                Fit();
        }
    }
}
