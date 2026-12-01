using Game.Boosters;
using UnityEngine;

namespace Game.Tutorial.Guided
{
    /// <summary>Points at the hint booster button; pressing it activates the regular hint.</summary>
    public sealed class HintTutorialController : BoosterGuidedTutorialController
    {
        protected override BoosterKind Kind
        {
            get { return BoosterKind.Compass; }
        }

        protected override RectTransform GetTarget()
        {
            return Hud.GetBoosterButtonRect(Kind);
        }
    }
}
