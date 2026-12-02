using System;
using UnityEngine;

namespace Game.Ads
{
    /// <summary>Holds the screen height in pixels reserved at the bottom for the banner; zero while no banner is shown.</summary>
    public class BannerLayoutModel
    {
        public event Action Changed;

        public float ReservedBottomPixels { get; private set; }

        /// <summary>Stores the reserved height (negative values become zero) and notifies listeners only when it changes.</summary>
        public void SetReservedBottomPixels(float pixels)
        {
            var value = pixels > 0f ? pixels : 0f;
            if (Mathf.Approximately(value, ReservedBottomPixels))
                return;

            ReservedBottomPixels = value;
            Changed?.Invoke();
        }
    }
}
