using Game.Boosters;
using UnityEngine;

namespace Game.Tutorial.Guided
{
    /// <summary>Base of tutorials that point at a booster control and complete only after the booster was actually used.</summary>
    public abstract class BoosterGuidedTutorialController : GuidedTutorialController
    {
        /// <summary>The booster the player has to use.</summary>
        protected abstract BoosterKind Kind { get; }

        /// <summary>The control that uses the booster, or null when it is not displayed.</summary>
        protected abstract RectTransform GetTarget();

        protected override bool IsTargetAvailable()
        {
            return BoosterSystem.IsOpened(Kind) && BoosterSystem.CanUse(Kind) && GetTarget() != null;
        }

        protected override RectTransform OnStepStarted()
        {
            EnsureStock(Kind);
            Bus.Subscribe<Game.Boosters.Signals.BoosterUsed>(HandleBoosterUsed);
            return GetTarget();
        }

        protected override void OnStepStopped()
        {
            Bus.TryUnsubscribe<Game.Boosters.Signals.BoosterUsed>(HandleBoosterUsed);
        }

        /// <summary>Booster use is announced only after stock was spent and the effect applied, so rejected taps never complete the tutorial.</summary>
        private void HandleBoosterUsed(Game.Boosters.Signals.BoosterUsed signal)
        {
            if (signal.BoosterKind == Kind)
                FinishStep();
        }
    }
}
