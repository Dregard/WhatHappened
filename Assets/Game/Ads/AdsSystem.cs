using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Game.Gameplay;
using UnityEngine;
using Zenject;

namespace Game.Ads
{
    public class AdsSystem
    {
        private const int BannerRetryDelayMs = 1000;
        private const int BannerWarnEveryAttempts = 15;

        private readonly AdsProvider _adsProvider;
        private readonly GameplaySystem _gameplaySystem;
        private readonly GameplayProgressController _progressController;
        private readonly BannerLayoutModel _bannerLayout;

        private bool _bannerEnabled;
        private bool _bannerShown;


        public AdsSystem(AdsProvider adsProvider, GameplaySystem gameplaySystem,
            GameplayProgressController progressController, BannerLayoutModel bannerLayout)
        {
            _bannerLayout = bannerLayout;
            _adsProvider = adsProvider;
            _gameplaySystem = gameplaySystem;
            _progressController = progressController;
        }

        public void TryShowInterstitial(string placement, Action onComplete = null)
        {
            _gameplaySystem.Pause(this);
            _adsProvider.TryShowInterstitial(placement, () =>
            {
                _gameplaySystem.Unpause(this);
                onComplete?.Invoke();
            });
        }

        public async Task<bool> TryShowRewarded(string placement)
        {
            var levelNumber = _progressController.CurrentLevel;
            var levelAttempt = _progressController.CurrentAttempt;
            
            var missionName = $"main_{levelNumber}";
            var rewardAdditionalData = new Dictionary<string, object>
            {
                {
                    "mission_data", new Dictionary<string, object>
                    {
                        { "mission_type", "main" },
                        { "mission_name", missionName },
                        { "mission_id", levelNumber },
                        { "mission_attempt", levelAttempt },
                    }
                },
            };
            
            _gameplaySystem.Pause(this);
            try
            {
                var success = await _adsProvider.TryShowRewarded(placement, rewardAdditionalData);
                return success;
            }
            finally
            {
                _gameplaySystem.Unpause(this);
            }
        }

        /// <summary>Keeps the bottom banner permanently active. Repeated calls are ignored; shows it once LionSdk reports it ready and reserves its height plus the bottom safe-area inset in the layout model.</summary>
        public void EnableBanner()
        {
            if (_bannerEnabled)
                return;

            _bannerEnabled = true;
            ShowBannerWhenReady().Forget();
        }

        /// <summary>Hides the banner, stops further show attempts and releases the reserved screen space.</summary>
        public void DisableBanner()
        {
            _bannerEnabled = false;
            _bannerShown = false;
            _adsProvider.HideBanner();
            _bannerLayout.SetReservedBottomPixels(0f);
        }

        /// <summary>Retries once per interval until the provider shows the banner; stops when disabled. Does not run per frame.</summary>
        private async UniTaskVoid ShowBannerWhenReady()
        {
            var attempt = 0;
            while (_bannerEnabled && !_bannerShown)
            {
                if (attempt % BannerWarnEveryAttempts == 0)
                    Debug.LogWarning($"[Banner] Waiting for LionSdk banner, attempt {attempt}, ready={_adsProvider.IsBannerReady}.");
                attempt++;

                try
                {
                    if (_adsProvider.IsBannerReady && _adsProvider.ShowBanner())
                    {
                        _bannerShown = true;
                        var height = _adsProvider.GetBannerHeightPixels();
                        _bannerLayout.SetReservedBottomPixels(height + Screen.safeArea.yMin);
                        Debug.Log($"[Banner] Shown, reserved {_bannerLayout.ReservedBottomPixels}px at the bottom.");
                        return;
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }

                await UniTask.Delay(BannerRetryDelayMs);
            }
        }
    }
}