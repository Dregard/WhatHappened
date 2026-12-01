using System;
using Game.Boosters;
using Zenject;

namespace Game.Tutorial.Triggers
{
    /// <summary>Fires when the booster system unlocks the configured booster, and at every level start while that booster is already unlocked, so saves that unlocked it earlier still receive an unfinished tutorial.</summary>
    public class BoosterUnlockTutorialTriggerController : TutorialTriggerController<BoosterUnlockTutorialTriggerConfig>, IDisposable
    {
        private readonly SignalBus _signalBus;
        private readonly BoostersProfileController _boostersProfile;

        public override bool SurvivesLevelUnload
        {
            get { return true; }
        }

        public BoosterUnlockTutorialTriggerController(SignalBus signalBus, BoostersProfileController boostersProfile)
        {
            _signalBus = signalBus;
            _boostersProfile = boostersProfile;
            _signalBus.Subscribe<Boosters.Signals.BoosterUnlocked>(HandleBoosterUnlocked);
            _signalBus.Subscribe<Gameplay.Signals.LevelStarted>(HandleLevelStarted);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<Boosters.Signals.BoosterUnlocked>(HandleBoosterUnlocked);
            _signalBus.TryUnsubscribe<Gameplay.Signals.LevelStarted>(HandleLevelStarted);
        }

        private void HandleBoosterUnlocked(Boosters.Signals.BoosterUnlocked signal)
        {
            Notify(config => config.BoosterKind == signal.BoosterKind);
        }

        private void HandleLevelStarted(Gameplay.Signals.LevelStarted signal)
        {
            Notify(config => _boostersProfile.IsOpened(config.BoosterKind));
        }
    }
}
