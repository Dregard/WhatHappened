using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Anomalies.Tests
{
    /// <summary>Edit-mode check that the banner layout model reserves the bottom screen area on managed cameras; uses no ad network, scenes or peers.</summary>
    public sealed class BannerViewportEditTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private GameObject _root;

        [TearDown]
        public void TearDown()
        {
            if (_root != null)
                Object.DestroyImmediate(_root);
        }

        [Test]
        public void ReservedBottomPixels_ShrinkCameraViewportAndRestoreIt()
        {
            var modelType = FindType("Game.Ads.BannerLayoutModel");
            var controllerType = FindType("Game.Camera.MainCameraController");
            var model = Activator.CreateInstance(modelType);

            _root = new GameObject("BannerViewportTest");
            var camera = _root.AddComponent<Camera>();
            var controller = _root.AddComponent(controllerType);
            controllerType.GetField("_camera", Flags).SetValue(controller, camera);
            controllerType.GetMethod("Construct", Flags).Invoke(controller, new object[] { null, model });

            Assert.AreEqual(new Rect(0f, 0f, 1f, 1f), camera.rect, "No banner: full screen.");

            var reserved = Mathf.Min(150f, Screen.height * 0.2f);
            var expectedBottom = reserved / Screen.height;
            var setter = modelType.GetMethod("SetReservedBottomPixels", Flags);
            setter.Invoke(model, new object[] { reserved });

            Assert.AreEqual(expectedBottom, camera.rect.y, 1e-4f);
            Assert.AreEqual(1f - expectedBottom, camera.rect.height, 1e-4f);
            Assert.AreEqual(reserved, camera.pixelRect.yMin, 1f, "Playable area starts above the banner.");

            setter.Invoke(model, new object[] { reserved });
            Assert.AreEqual(expectedBottom, camera.rect.y, 1e-4f, "Repeated identical value changes nothing.");

            setter.Invoke(model, new object[] { 0f });
            Assert.AreEqual(new Rect(0f, 0f, 1f, 1f), camera.rect, "Banner released: full screen.");
        }

        [Test]
        public void ExtractReward_WithNullRewardList_DoesNotThrow()
        {
            var controller = Activator.CreateInstance(FindType("Game.Analytics.LionSdkController"));
            var extract = controller.GetType().GetMethod("ExtractReward", Flags);
            var eventData = new System.Collections.Generic.Dictionary<string, object> { { "reward", null } };

            Assert.DoesNotThrow(() => extract.Invoke(controller, new object[] { eventData }));
            Assert.DoesNotThrow(() => extract.Invoke(controller, new object[] { new System.Collections.Generic.Dictionary<string, object>() }));
        }

        private static Type FindType(string name)
        {
            return AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetType(name)).First(type => type != null);
        }
    }
}
