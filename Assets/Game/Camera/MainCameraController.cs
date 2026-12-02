using System.Collections.Generic;
using System.Linq;
using Game.Ads;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace Game.Camera
{
    public class MainCameraController : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera _camera;

        public UnityEngine.Camera Camera => _camera;

        private readonly List<UnityEngine.Camera> _managedCameras = new();
        private BannerLayoutModel _bannerLayout;
        private float _targetDistance;
        private float _currentDistance;


        /// <summary>Builds the camera stack from providers and confines every camera to the screen area not reserved for the banner.</summary>
        [Inject]
        private void Construct(IEnumerable<IAdditionalCameraProvider> providers, BannerLayoutModel bannerLayout)
        {
            _bannerLayout = bannerLayout;
            _managedCameras.Add(_camera);

            if (providers != null)
            {
                var cameraData = _camera.GetUniversalAdditionalCameraData();
                cameraData.cameraStack.Clear();

                var additionalCameraProviders = providers as IAdditionalCameraProvider[] ?? providers.ToArray();
                var cameras = additionalCameraProviders.SelectMany(p => p.CameraDatas)
                    .OrderBy(p => p.Priority)
                    .Select(p => p.Camera);
                foreach (var additionalCamera in cameras)
                {
                    cameraData.cameraStack.Add(additionalCamera);
                    _managedCameras.Add(additionalCamera);
                }
            }

            _bannerLayout.Changed += ApplyViewport;
            ApplyViewport();
        }

        /// <summary>Unsubscribes from banner layout changes.</summary>
        private void OnDestroy()
        {
            if (_bannerLayout != null)
                _bannerLayout.Changed -= ApplyViewport;
        }

        /// <summary>Sets one bottom-reduced viewport on the base and stacked cameras so rendering, canvases and pointer mapping share the same area.</summary>
        private void ApplyViewport()
        {
            var bottom = Mathf.Clamp01(_bannerLayout.ReservedBottomPixels / Mathf.Max(1f, Screen.height));
            var viewport = new Rect(0f, bottom, 1f, 1f - bottom);
            foreach (var managedCamera in _managedCameras)
            {
                if (managedCamera != null)
                    managedCamera.rect = viewport;
            }
        }
    }
}
