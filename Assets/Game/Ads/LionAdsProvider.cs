using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LionStudios.Suite.Ads;
using UnityEngine;

namespace Game.Ads
{
    public class LionAdsProvider : AdsProvider
    {
        public override void TryShowInterstitial(string placement, Action onComplete = null)
        {
            LionAds.TryShowInterstitial(placement, onComplete);
        }

        public override Task<bool> TryShowRewarded(string placement,
            Dictionary<string, object> rewardAdditionalData = null)
        {
            var tcs = new TaskCompletionSource<bool>();
            var rewarded = false;

            LionAds.TryShowRewarded(
                placement,
                onRewarded: () => rewarded = true,
                onClosed: () => tcs.TrySetResult(rewarded),
                additionalData: rewardAdditionalData
            );

            return tcs.Task;
        }

        public override bool IsBannerReady
        {
#if UNITY_EDITOR
            // The editor MAX stub never loads banners; simulate readiness so the reserved layout can be inspected without any network.
            get { return true; }
#else
            get { return LionAds.IsBannerReady; }
#endif
        }

        /// <summary>Asks LionSdk to show the banner; returns false while the SDK or the banner is not ready. In the editor it only simulates a shown banner.</summary>
        public override bool ShowBanner()
        {
#if UNITY_EDITOR
            return true;
#else
            return LionAds.ShowBanner();
#endif
        }

        public override void HideBanner()
        {
            LionAds.HideBanner();
        }

        /// <summary>Returns the adaptive banner height reported by MAX converted from density-independent units to screen pixels; falls back to the standard 50 dp when MAX reports none.</summary>
        public override float GetBannerHeightPixels()
        {
            var heightDp = MaxSdkUtils.GetAdaptiveBannerHeight();
            if (heightDp <= 0f)
                heightDp = 50f;

            var density = MaxSdkUtils.GetScreenDensity();
            if (density <= 0f)
                density = Screen.dpi > 0f ? Screen.dpi / 160f : 1f;

            return Mathf.Ceil(heightDp * density);
        }
    }
}
