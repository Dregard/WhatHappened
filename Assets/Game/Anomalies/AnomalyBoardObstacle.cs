using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Anomalies
{
    /// <summary>A HUD element the board must not be covered by. Its visible footprint is measured from the graphics actually drawn under its root, or from the root rectangle itself when the slot is solid (it must keep its space even before its content appears).</summary>
    public sealed class AnomalyBoardObstacle
    {
        /// <summary>Graphics larger than this share of the measured space are treated as backgrounds, not as HUD elements.</summary>
        private const float BackgroundShare = 0.6f;
        private const float MinAlpha = 0.01f;

        private readonly RectTransform _root;
        private readonly bool _isSolid;
        private readonly bool _isReserved;
        private readonly Graphic[] _graphics;

        /// <param name="isSolid">The whole root rectangle counts, not only the graphics drawn in it.</param>
        /// <param name="isReserved">The element is known to appear during the level intro (it is hidden only temporarily), so its space is kept while it is hidden and the picture never resizes when it shows up.</param>
        public AnomalyBoardObstacle(RectTransform root, bool isSolid = false, bool isReserved = false)
        {
            _root = root;
            _isSolid = isSolid;
            _isReserved = isReserved;
            _graphics = isSolid ? null : root.GetComponentsInChildren<Graphic>(true);
        }

        /// <summary>Name of the measured HUD root, for diagnostics.</summary>
        public string Name { get { return _root != null ? _root.name : "(destroyed)"; } }

        /// <summary>Returns the visible footprint in the local space of <paramref name="space"/>; false when nothing of this element is currently visible.</summary>
        public bool TryGetBounds(RectTransform space, out Rect bounds)
        {
            bounds = default;
            if (_root == null || (!_isReserved && !_root.gameObject.activeInHierarchy))
                return false;
            if (_isSolid)
            {
                bounds = AnomalyUi.LocalRect(_root, space);
                return bounds.width > 0f && bounds.height > 0f;
            }
            var hasAny = false;
            var limit = space.rect.width * space.rect.height * BackgroundShare;
            foreach (var graphic in _graphics)
            {
                if (!IsVisible(graphic))
                    continue;
                var rect = AnomalyUi.LocalRect(graphic.rectTransform, space);
                if (rect.width <= 0f || rect.height <= 0f || rect.width * rect.height > limit)
                    continue;
                bounds = hasAny ? Union(bounds, rect) : rect;
                hasAny = true;
            }
            return hasAny;
        }

        private bool IsVisible(Graphic graphic)
        {
            if (graphic == null)
                return false;
            if (_isReserved)
                return graphic.enabled && graphic.color.a > MinAlpha && !(graphic is TMP_Text reservedText && string.IsNullOrEmpty(reservedText.text));
            if (!graphic.isActiveAndEnabled || graphic.canvasRenderer.cull)
                return false;
            if (graphic is TMP_Text text && string.IsNullOrEmpty(text.text))
                return false;
            return graphic.color.a > MinAlpha && graphic.canvasRenderer.GetAlpha() > MinAlpha && GroupAlpha(graphic.transform) > MinAlpha;
        }

        /// <summary>Product of the CanvasGroup alphas above a graphic, which hide whole sub-trees without disabling them.</summary>
        private static float GroupAlpha(Transform node)
        {
            var alpha = 1f;
            for (var current = node; current != null && alpha > 0f; current = current.parent)
            {
                if (!current.TryGetComponent<CanvasGroup>(out var group))
                    continue;
                alpha *= group.alpha;
                if (group.ignoreParentGroups)
                    break;
            }
            return alpha;
        }

        private static Rect Union(Rect a, Rect b)
        {
            return Rect.MinMaxRect(Mathf.Min(a.xMin, b.xMin), Mathf.Min(a.yMin, b.yMin), Mathf.Max(a.xMax, b.xMax), Mathf.Max(a.yMax, b.yMax));
        }
    }
}
