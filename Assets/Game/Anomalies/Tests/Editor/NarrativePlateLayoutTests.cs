using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Anomalies.Tests
{
    /// <summary>Checks the bottom narrative plate of the search HUD: tape-free sprite, task label style, wrapping to at most two centered lines at a readable size.</summary>
    public sealed class NarrativePlateLayoutTests
    {
        private const string PrefabPath = "Assets/Game/Anomalies/AnomalySearch.prefab";

        [TestCase("Find 3 changes!")]
        [TestCase("The alley behind the tent. Did the thief run this way?")]
        [TestCase("The judges' gazebo. Judge Crumble is busy with his papers... or is he hiding something?")]
        public void NarrativePlate_UsesTaskStyleAndFitsInTwoCenteredLines(string text)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var canvasGo = new GameObject("TestCanvas", typeof(Canvas), typeof(CanvasScaler));
            ((RectTransform)canvasGo.transform).sizeDelta = new Vector2(1080f, 1920f);
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab, canvasGo.transform);
            try
            {
                var plate = FindDeep(root.transform, "NarrativePlate");
                var task = FindDeep(root.transform, "TaskPlate");
                Assert.NotNull(plate);
                Assert.NotNull(task);
                Assert.AreEqual(task.GetComponent<Image>().sprite, plate.GetComponent<Image>().sprite, "Narrative plate must reuse the tape-free task plate sprite.");

                var label = plate.GetComponentInChildren<TMP_Text>(true);
                var taskLabel = task.GetComponentInChildren<TMP_Text>(true);
                Assert.AreEqual(taskLabel.font, label.font);
                Assert.AreEqual(taskLabel.fontSharedMaterial, label.fontSharedMaterial);
                Assert.AreEqual(taskLabel.color, label.color);
                Assert.AreEqual(TextAlignmentOptions.Center, label.alignment);

                plate.gameObject.SetActive(true);
                label.text = text;
                Canvas.ForceUpdateCanvases();
                label.ForceMeshUpdate();

                var area = label.rectTransform.rect;
                var bounds = label.textBounds;
                Debug.Log($"[NarrativePlateLayout] '{text}' lines={label.textInfo.lineCount} size={label.fontSize:F1} rect={area.size} bounds={bounds.size} center={bounds.center}");
                Assert.LessOrEqual(label.textInfo.lineCount, 2, "More than two lines for: " + text);
                Assert.GreaterOrEqual(label.fontSize, 30f, "Font shrunk too much for: " + text);
                Assert.LessOrEqual(bounds.size.y, area.height + 0.5f, "Text taller than plate for: " + text);
                Assert.LessOrEqual(bounds.size.x, area.width + 0.5f);
                Assert.AreEqual(area.center.x, bounds.center.x, 2f, "Not centered horizontally");
                Assert.AreEqual(area.center.y, bounds.center.y, area.height * 0.15f, "Not centered vertically");
            }
            finally
            {
                Object.DestroyImmediate(canvasGo);
            }
        }

        private static Transform FindDeep(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name)
                    return child;
                var found = FindDeep(child, name);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}
