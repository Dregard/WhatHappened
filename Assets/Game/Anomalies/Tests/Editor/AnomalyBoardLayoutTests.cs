using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Anomalies.Tests
{
    /// <summary>Isolated in-memory checks of the board area: screen margins, HUD offsets and the contour reduction; no scene, canvas or network.</summary>
    public sealed class AnomalyBoardLayoutTests
    {
        private static readonly Vector4 Padding = new Vector4(30f, 39f, 32f, 24f);
        private static readonly Vector4 Margin = new Vector4(10f, 20f, 30f, 40f);
        private GameObject _root;
        private RectTransform _parent;
        private RectTransform _area;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Parent", typeof(RectTransform));
            _parent = (RectTransform)_root.transform;
            _parent.sizeDelta = new Vector2(1080f, 1440f);
            _area = NewRect("Area", _parent);
            _area.anchorMin = Vector2.zero;
            _area.anchorMax = Vector2.one;
            _area.offsetMin = _area.offsetMax = Vector2.zero;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        private static AnomalyBoardSpacing Spacing(float top = 0f, float bottom = 0f, float contourReduction = 0f)
        {
            return new AnomalyBoardSpacing(Padding * (1f - contourReduction), Margin, top, bottom);
        }

        private static RectTransform NewRect(string name, Transform parent)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            return (RectTransform)obj.transform;
        }

        private RectTransform NewBar(float height, bool top)
        {
            var bar = NewRect("Bar", _parent);
            var edge = top ? 1f : 0f;
            bar.anchorMin = new Vector2(0, edge);
            bar.anchorMax = new Vector2(1, edge);
            bar.pivot = new Vector2(0.5f, edge);
            bar.sizeDelta = new Vector2(0, height);
            bar.anchoredPosition = Vector2.zero;
            bar.gameObject.AddComponent<Image>().color = Color.white;
            return bar;
        }

        [Test]
        public void ScreenMarginsKeepFrameFromScreenEdges()
        {
            new AnomalyBoardLayout(_area, Spacing(), null).Refresh();
            var rect = AnomalyUi.LocalRect(_area, _parent);
            var bounds = _parent.rect;
            Assert.AreEqual(bounds.xMin + Margin.x + Padding.x, rect.xMin, 0.1f);
            Assert.AreEqual(bounds.yMin + Margin.y + Padding.y, rect.yMin, 0.1f);
            Assert.AreEqual(bounds.xMax - Margin.z - Padding.z, rect.xMax, 0.1f);
            Assert.AreEqual(bounds.yMax - Margin.w - Padding.w, rect.yMax, 0.1f);
        }

        [Test]
        public void ContourReductionEnlargesArea()
        {
            new AnomalyBoardLayout(_area, Spacing(), null).Refresh();
            var before = AnomalyUi.LocalRect(_area, _parent);
            new AnomalyBoardLayout(_area, Spacing(contourReduction: 0.5f), null).Refresh();
            var after = AnomalyUi.LocalRect(_area, _parent);
            Assert.Greater(after.width, before.width);
            Assert.Greater(after.height, before.height);
        }

        [Test]
        public void TopAndBottomHudOffsetsAreIndependent()
        {
            var top = NewBar(200f, true);
            var bottom = NewBar(150f, false);
            var obstacles = new[] { new AnomalyBoardObstacle(top), new AnomalyBoardObstacle(bottom) };
            new AnomalyBoardLayout(_area, Spacing(10f, 20f), obstacles).Refresh();
            var rect = AnomalyUi.LocalRect(_area, _parent);
            var topRect = AnomalyUi.LocalRect(top, _parent);
            var bottomRect = AnomalyUi.LocalRect(bottom, _parent);
            Assert.AreEqual(topRect.yMin - Padding.w - 10f, rect.yMax, 0.1f);
            Assert.AreEqual(bottomRect.yMax + Padding.y + 20f, rect.yMin, 0.1f);
            new AnomalyBoardLayout(_area, Spacing(60f, 20f), obstacles).Refresh();
            rect = AnomalyUi.LocalRect(_area, _parent);
            Assert.AreEqual(topRect.yMin - Padding.w - 60f, rect.yMax, 0.1f, "Only the top edge moved.");
            Assert.AreEqual(bottomRect.yMax + Padding.y + 20f, rect.yMin, 0.1f);
        }

        [Test]
        public void HiddenObstacleLeavesMarginArea()
        {
            var bar = NewBar(430f, true);
            var layout = new AnomalyBoardLayout(_area, Spacing(), new[] { new AnomalyBoardObstacle(bar) });
            layout.Refresh();
            bar.gameObject.SetActive(false);
            layout.Refresh();
            Assert.AreEqual(_parent.rect.yMax - Margin.w - Padding.w, AnomalyUi.LocalRect(_area, _parent).yMax, 0.1f);
        }

        [Test]
        public void ReservedObstacleKeepsSpaceWhileHidden()
        {
            var bar = NewBar(430f, true);
            bar.gameObject.SetActive(false);
            new AnomalyBoardLayout(_area, Spacing(), new[] { new AnomalyBoardObstacle(bar, false, true) }).Refresh();
            var barRect = AnomalyUi.LocalRect(bar, _parent);
            Assert.LessOrEqual(AnomalyUi.LocalRect(_area, _parent).yMax, barRect.yMin - Padding.w + 0.1f);
        }
    }
}
