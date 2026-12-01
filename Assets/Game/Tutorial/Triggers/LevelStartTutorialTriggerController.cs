using System;
using Zenject;

namespace Game.Tutorial.Triggers
{
    /// <summary>Fires when a level is launched and its number equals the trigger's configured number.</summary>
    public class LevelStartTutorialTriggerController : TutorialTriggerController<LevelStartTutorialTriggerConfig>, IDisposable
    {
        private readonly SignalBus _signalBus;

        public override bool SurvivesLevelUnload => false;

        public LevelStartTutorialTriggerController(SignalBus signalBus)
        {
            _signalBus = signalBus;
            _signalBus.Subscribe<Gameplay.Signals.LevelStarted>(HandleLevelStarted);
        }

        public void Dispose()
        {
            _signalBus.TryUnsubscribe<Gameplay.Signals.LevelStarted>(HandleLevelStarted);
        }

        private void HandleLevelStarted(Gameplay.Signals.LevelStarted signal)
        {
            Notify(config => config.LevelNumber == signal.LevelNumber);
        }
    }
}
