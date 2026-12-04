#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Anomalies.Tests
{
    /// <summary>Checks the tutorial input blocker without application startup, scenes or network peers.</summary>
    public sealed class TutorialOverlayTests
    {
        private GameObject _root;
        private Texture2D _texture;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
                Object.DestroyImmediate(_root);
            if (_texture != null)
                Object.DestroyImmediate(_texture);
        }

        /// <summary>Taps pass only inside the allowed rectangle, follow its live position and block everywhere else.</summary>
        [Test]
        public void BlocksEverywhereExceptLiveAllowedRect()
        {
            _root = new GameObject("TestCanvas", typeof(Canvas));
            var canvas = _root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var target = new GameObject("Target", typeof(RectTransform)).GetComponent<RectTransform>();
            target.SetParent(_root.transform, false);
            target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f);
            target.sizeDelta = new Vector2(100, 100);
            _texture = new Texture2D(2, 2);
            var hint = new AnomalyHintData { FingerSprite = Sprite.Create(_texture, new Rect(0, 0, 2, 2), Vector2.zero) };
            var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("Game.Tutorial.Guided.TutorialOverlay")).First(t => t != null);
            var overlay = type.GetMethod("Create").Invoke(null, new object[] { canvas, "Text", hint, new Vector2(0.1f, 0.8f), new Vector2(0.9f, 0.9f), new Color(0, 0, 0, 0.85f), Color.white, 3f });
            type.GetMethod("SetTargets").Invoke(overlay, new object[] { target, new RectTransform[] { target } });
            var isValid = type.GetMethod("IsRaycastLocationValid");
            Func<Vector2, bool> blocks = point => (bool)isValid.Invoke(overlay, new object[] { point, null });
            var center = (Vector2)RectTransformUtility.WorldToScreenPoint(null, target.position);
            Assert.That(blocks(center), Is.False, "the target tap must pass through");
            Assert.That(blocks(center + new Vector2(300, 0)), Is.True, "other taps are blocked");
            target.anchoredPosition = new Vector2(200, 0);
            Assert.That(blocks(center), Is.True, "the old position is blocked after the target moved");
            Assert.That(blocks(center + new Vector2(200, 0)), Is.False, "the allowed area follows the target");
            Object.DestroyImmediate(((Component)overlay).gameObject);
        }
    }
}
#endif
