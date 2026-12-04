using System.Collections.Generic;
using UnityEngine;

namespace Game.Anomalies
{
    /// <summary>Keeps the board's free area (the picture's fitter parent) clear of visible HUD elements. The authored anchors are the largest allowed area; obstacles only cut it from the top or bottom, so the aspect fitter inside still shows the whole picture unstretched, and the decorative frame (which follows the area) stays clear too.</summary>
    public sealed class AnomalyBoardLayout
    {
        private const float Epsilon = 0.05f;
        private const float MinSize = 8f;

        private readonly RectTransform _area;
        private readonly RectTransform _parent;
        private readonly AnomalyBoardSpacing _spacing;
        private readonly List<AnomalyBoardObstacle> _obstacles;
        private Rect _applied;
        private Vector2 _appliedParentSize;

        /// <param name="area">The board's free area (the picture's fitter parent); it is re-anchored inside its parent.</param>
        /// <param name="spacing">Frame border, screen margins and HUD offsets; the frame's outer edge keeps these distances.</param>
        public AnomalyBoardLayout(RectTransform area, AnomalyBoardSpacing spacing, IEnumerable<AnomalyBoardObstacle> obstacles)
        {
            _area = area;
            _parent = (RectTransform)area.parent;
            _spacing = spacing;
            _obstacles = new List<AnomalyBoardObstacle>(obstacles ?? System.Array.Empty<AnomalyBoardObstacle>());
        }

        /// <summary>Recomputes the free area from the current screen size and the visible obstacles; touches the RectTransform only when the result changed.</summary>
        public void Refresh()
        {
            var bounds = _parent.rect;
            if (bounds.width <= 0f || bounds.height <= 0f)
                return;
            var padding = _spacing.Padding;
            var margin = _spacing.ScreenMargin;
            // The picture area is the screen minus the margin and the frame border, so the frame's outer edge (what the player sees as the picture) keeps the margin.
            var free = Rect.MinMaxRect(
                bounds.xMin + margin.x + padding.x, bounds.yMin + margin.y + padding.y,
                bounds.xMax - margin.z - padding.z, bounds.yMax - margin.w - padding.w);
            if (free.width < MinSize || free.height < MinSize)
                free = bounds;
            var yMin = free.yMin;
            var yMax = free.yMax;
            foreach (var obstacle in _obstacles)
            {
                if (!obstacle.TryGetBounds(_parent, out var rect))
                    continue;
                // The obstacle is inflated by the frame border and the HUD offset: the frame's outer edge keeps that distance from the HUD above and below it.
                var inflated = Rect.MinMaxRect(rect.xMin - padding.z, rect.yMin - padding.w - _spacing.HudOffsetTop, rect.xMax + padding.x, rect.yMax + padding.y + _spacing.HudOffsetBottom);
                if (inflated.xMax <= free.xMin + Epsilon || inflated.xMin >= free.xMax - Epsilon ||
                    inflated.yMax <= yMin + Epsilon || inflated.yMin >= yMax - Epsilon)
                    continue;
                if (inflated.center.y >= (yMin + yMax) * 0.5f)
                    yMax = Mathf.Min(yMax, inflated.yMin);
                else
                    yMin = Mathf.Max(yMin, inflated.yMax);
            }
            if (yMax - yMin < MinSize)
            {
                yMin = free.yMin;
                yMax = free.yMax;
            }
            var result = Rect.MinMaxRect(free.xMin, yMin, free.xMax, yMax);
            if (Approximately(result, _applied) && _appliedParentSize == bounds.size)
                return;
            _applied = result;
            _appliedParentSize = bounds.size;
            _area.anchorMin = new Vector2((result.xMin - bounds.xMin) / bounds.width, (result.yMin - bounds.yMin) / bounds.height);
            _area.anchorMax = new Vector2((result.xMax - bounds.xMin) / bounds.width, (result.yMax - bounds.yMin) / bounds.height);
            _area.offsetMin = _area.offsetMax = Vector2.zero;
        }

        /// <summary>Lists every currently measured obstacle with its vertical span in the parent's local space, for diagnosing which HUD element limits the picture.</summary>
        public string Describe()
        {
            var text = new System.Text.StringBuilder();
            foreach (var obstacle in _obstacles)
            {
                text.Append(obstacle.Name);
                text.Append(obstacle.TryGetBounds(_parent, out var rect) ? $" y[{rect.yMin:F0}..{rect.yMax:F0}] x[{rect.xMin:F0}..{rect.xMax:F0}]; " : " hidden; ");
            }
            return text.ToString();
        }

        private static bool Approximately(Rect a, Rect b)
        {
            return Mathf.Abs(a.xMin - b.xMin) < Epsilon && Mathf.Abs(a.xMax - b.xMax) < Epsilon &&
                   Mathf.Abs(a.yMin - b.yMin) < Epsilon && Mathf.Abs(a.yMax - b.yMax) < Epsilon;
        }
    }

    /// <summary>Spacing around the board picture in parent units; the frame's outer edge keeps the screen margin and HUD offsets.</summary>
    public readonly struct AnomalyBoardSpacing
    {
        /// <summary>Frame border outside the picture: left, bottom, right, top.</summary>
        public readonly Vector4 Padding;
        /// <summary>Free space from the frame's outer edge to the screen: left, bottom, right, top.</summary>
        public readonly Vector4 ScreenMargin;
        /// <summary>Free space between the frame's outer edge and the HUD above it.</summary>
        public readonly float HudOffsetTop;
        /// <summary>Free space between the frame's outer edge and the HUD below it.</summary>
        public readonly float HudOffsetBottom;

        public AnomalyBoardSpacing(Vector4 padding, Vector4 screenMargin, float hudOffsetTop, float hudOffsetBottom)
        {
            Padding = padding;
            ScreenMargin = screenMargin;
            HudOffsetTop = hudOffsetTop;
            HudOffsetBottom = hudOffsetBottom;
        }
    }
}
