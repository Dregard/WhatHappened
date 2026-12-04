using Game.Boosters;
using UnityEngine;

namespace Game.Tutorial.Guided
{
    /// <summary>Points at the original's thumbnail; its tap opens the photo through the regular booster path.</summary>
    public sealed class PhotoTutorialController : BoosterGuidedTutorialController
    {
        protected override BoosterKind Kind
        {
            get { return BoosterKind.FreezeTimer; }
        }

        protected override RectTransform GetTarget()
        {
            var rect = Level.PhotoThumbnailRect;
            return rect != null && rect.gameObject.activeInHierarchy ? rect : null;
        }
    }
}
