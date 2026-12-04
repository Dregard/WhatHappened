using System.Collections.Generic;
using Game.Anomalies;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Tutorial.Guided
{
    /// <summary>Screen layer of one guided tutorial: a pointing finger, a top message and an input blocker that lets taps through only inside the allowed rectangles. Rectangles are read live from their targets, so the layer follows any layout change.</summary>
    public sealed class TutorialOverlay : MonoBehaviour, ICanvasRaycastFilter
    {
        /// <summary>Alpha of the blocker; a fully transparent graphic would be culled and stop catching taps.</summary>
        private const float BlockerAlpha = 0.01f;


        /// <summary>Normalized screen gap kept between the finger and the message plate when the plate is moved away from the finger.</summary>
        private const float PlateGap = 0.01f;

        private readonly List<RectTransform> _allowedRects = new();
        private RectTransform _rect;
        private RectTransform _fingerRect;
        private Image _finger;
        private UnityEngine.Camera _camera;
        private RectTransform _fingerTarget;
        private AnomalyHintData _fingerData;
        private RectTransform _plateRect;
        private Vector2 _plateMin;
        private Vector2 _plateMax;
        private readonly Vector3[] _corners = new Vector3[4];

        /// <summary>Creates the layer above the HUD, showing the message at the given normalized screen area.</summary>
        public static TutorialOverlay Create(Canvas hudCanvas, string message, AnomalyHintData fingerData, Vector2 textMin, Vector2 textMax,
            Color plateColor, Color outlineColor, float outlineWidth)
        {
            var root = new GameObject("TutorialOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Canvas),
                typeof(GraphicRaycaster), typeof(Image), typeof(TutorialOverlay));
            root.layer = hudCanvas.gameObject.layer;
            root.transform.SetParent(hudCanvas.transform, false);
            var overlay = root.GetComponent<TutorialOverlay>();
            overlay.Build(hudCanvas, message, fingerData, textMin, textMax, plateColor, outlineColor, outlineWidth);
            return overlay;
        }

        /// <summary>Points the finger at the target and allows taps inside the target and the extra rectangles only.</summary>
        public void SetTargets(RectTransform fingerTarget, params RectTransform[] allowedRects)
        {
            _fingerTarget = fingerTarget;
            _allowedRects.Clear();
            _allowedRects.AddRange(allowedRects);
        }

        /// <summary>Returns false (pass the tap through) inside an allowed rectangle and true (block) elsewhere.</summary>
        public bool IsRaycastLocationValid(Vector2 screenPoint, UnityEngine.Camera eventCamera)
        {
            for (var i = 0; i < _allowedRects.Count; i++)
            {
                var allowed = _allowedRects[i];
                if (allowed != null && allowed.gameObject.activeInHierarchy &&
                    RectTransformUtility.RectangleContainsScreenPoint(allowed, screenPoint, eventCamera))
                    return false;
            }
            return true;
        }

        private void Build(Canvas hudCanvas, string message, AnomalyHintData fingerData, Vector2 textMin, Vector2 textMax,
            Color plateColor, Color outlineColor, float outlineWidth)
        {
            _camera = hudCanvas.worldCamera;
            _fingerData = fingerData;
            _rect = (RectTransform)transform;
            AnomalyUi.Bounds(_rect, Vector2.zero, Vector2.one);
            var canvas = GetComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingLayerID = hudCanvas.sortingLayerID;
            canvas.sortingOrder = hudCanvas.sortingOrder + 100;
            var blocker = GetComponent<Image>();
            blocker.color = new Color(0, 0, 0, BlockerAlpha);
            blocker.raycastTarget = true;

            var plate = AnomalyUi.Image("MessagePlate", transform);
            plate.color = plateColor;
            if (outlineWidth > 0f)
                BuildOutline(plate.transform, outlineColor, outlineWidth);
            _plateRect = plate.rectTransform;
            _plateMin = textMin;
            _plateMax = textMax;
            AnomalyUi.Bounds(_plateRect, textMin, textMax);
            var text = AnomalyUi.Text("Message", plate.transform, new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f));
            UiKit.Style(UiThemeData.LoadOrDefault(), text, UiKit.TextStyleAlias.Light);
            text.text = message;

            _finger = AnomalyUi.Image("Finger", transform, fingerData.FingerSprite);
            _fingerRect = _finger.rectTransform;
            _fingerRect.anchorMin = _fingerRect.anchorMax = new Vector2(0.5f, 0.5f);
            _fingerRect.pivot = fingerData.Fingertip;
            _fingerRect.sizeDelta = fingerData.GuideFingerSize;
            _finger.enabled = false;
        }

        /// <summary>Draws the plate outline as four edge strips, so the translucent plate fill is not tinted by the outline color.</summary>
        private static void BuildOutline(Transform plate, Color color, float width)
        {
            for (var i = 0; i < 4; i++)
            {
                var edge = AnomalyUi.Image("Outline" + i, plate);
                edge.color = color;
                var rect = edge.rectTransform;
                var isHorizontal = i < 2;
                var side = i % 2;
                if (isHorizontal)
                {
                    rect.anchorMin = new Vector2(0, side);
                    rect.anchorMax = new Vector2(1, side);
                    rect.pivot = new Vector2(0.5f, side);
                    rect.sizeDelta = new Vector2(0, width);
                }
                else
                {
                    rect.anchorMin = new Vector2(side, 0);
                    rect.anchorMax = new Vector2(side, 1);
                    rect.pivot = new Vector2(side, 0.5f);
                    rect.sizeDelta = new Vector2(width, 0);
                }
                rect.anchoredPosition = Vector2.zero;
            }
        }

        /// <summary>Keeps the fingertip on the target's actual position and pulses it in real time, so the animation runs under any pause.</summary>
        private void LateUpdate()
        {
            var isVisible = _fingerTarget != null && _fingerTarget.gameObject.activeInHierarchy;
            _finger.enabled = isVisible;
            if (!isVisible)
            {
                AnomalyUi.Bounds(_plateRect, _plateMin, _plateMax);
                return;
            }
            var world = _fingerTarget.TransformPoint(_fingerTarget.rect.center);
            var screen = RectTransformUtility.WorldToScreenPoint(_camera, world);
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(_rect, screen, _camera, out var position))
                _fingerRect.position = position;
            // The plate is placed against the resting (unscaled) finger, so the pulse never moves the text.
            _fingerRect.localScale = Vector3.one;
            AvoidFinger();
            var pulse = Mathf.PingPong(Time.unscaledTime / _fingerData.PulseDuration * 2, 1) * _fingerData.PulseScale;
            _fingerRect.localScale = Vector3.one * (1 - pulse);
        }

        /// <summary>Moves the message plate just below the finger when the finger would cover it, so the text stays readable at any target position.</summary>
        private void AvoidFinger()
        {
            _fingerRect.GetWorldCorners(_corners);
            var size = _rect.rect.size;
            if (size.x <= 0 || size.y <= 0)
                return;
            var low = _rect.InverseTransformPoint(_corners[0]);
            var high = _rect.InverseTransformPoint(_corners[2]);
            var fingerMinX = (Mathf.Min(low.x, high.x) - _rect.rect.xMin) / size.x;
            var fingerMaxX = (Mathf.Max(low.x, high.x) - _rect.rect.xMin) / size.x;
            var fingerMinY = (Mathf.Min(low.y, high.y) - _rect.rect.yMin) / size.y;
            var fingerMaxY = (Mathf.Max(low.y, high.y) - _rect.rect.yMin) / size.y;
            var overlaps = fingerMaxX > _plateMin.x && fingerMinX < _plateMax.x && fingerMaxY > _plateMin.y && fingerMinY < _plateMax.y;
            if (!overlaps)
            {
                AnomalyUi.Bounds(_plateRect, _plateMin, _plateMax);
                return;
            }
            var height = _plateMax.y - _plateMin.y;
            var top = Mathf.Max(height, fingerMinY - PlateGap);
            AnomalyUi.Bounds(_plateRect, new Vector2(_plateMin.x, top - height), new Vector2(_plateMax.x, top));
        }
    }
}
