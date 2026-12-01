using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Anomalies;
using Game.Boosters;
using Game.Gameplay;
using Game.Levels;
using Game.UI.Hud;
using Game.UI.Windows.General;
using UnityEngine;
using Zenject;

namespace Game.Tutorial.Guided
{
    /// <summary>Single-step tutorial that points at one target, restricts input to it and the pause button, and completes only when the player performs the target action. Waits, without any visuals, until that action is available.</summary>
    public abstract class GuidedTutorialController : TutorialController
    {
        [SerializeField, TextArea, Tooltip("English message shown at the top of the screen while the tutorial is active.")]
        private string _message;
        [SerializeField, Tooltip("Lower-left corner of the message plate in normalized screen coordinates (0..1); raise Y to move the plate up.")]
        private Vector2 _messageMin = new Vector2(0.06f, 0.78f);
        [SerializeField, Tooltip("Upper-right corner of the message plate in normalized screen coordinates (0..1); must be above and right of the lower-left corner.")]
        private Vector2 _messageMax = new Vector2(0.94f, 0.88f);

        private HudView _hud;
        private WindowSystem _windowSystem;
        private LevelsManager _levelsManager;
        private SignalBus _guidedSignalBus;
        private TutorialOverlay _overlay;
        private bool _isActive;
        private bool _isFinished;

        protected BoosterSystem BoosterSystem { get; private set; }
        protected HudView Hud
        {
            get { return _hud; }
        }
        protected SignalBus Bus
        {
            get { return _guidedSignalBus; }
        }
        /// <summary>The anomaly level of the loaded attempt, or null when none is loaded.</summary>
        protected AnomalyLevelController Level
        {
            get { return _levelsManager.CurrentLevelController != null ? _levelsManager.CurrentLevelController.AnomalyLevel : null; }
        }

        [Inject]
        public void ConstructGuided(HudView hud, WindowSystem windowSystem, LevelsManager levelsManager, BoosterSystem boosterSystem, SignalBus signalBus)
        {
            _hud = hud;
            _windowSystem = windowSystem;
            _levelsManager = levelsManager;
            BoosterSystem = boosterSystem;
            _guidedSignalBus = signalBus;
        }

        /// <summary>Waits for the target action to become available, then shows the guidance.</summary>
        public override void Begin()
        {
            RunAsync().Forget();
        }

        /// <summary>Tutorial-specific availability of the target action; evaluated while no other window is open.</summary>
        protected abstract bool IsTargetAvailable();

        /// <summary>Activates the tutorial's state and returns the rectangle the finger points at; the overlay allows taps inside it.</summary>
        protected abstract RectTransform OnStepStarted();

        /// <summary>Releases the subscriptions and input restrictions taken in <see cref="OnStepStarted"/>.</summary>
        protected abstract void OnStepStopped();

        /// <summary>Grants one unit through the regular replenishment path when the booster's stock is empty.</summary>
        protected void EnsureStock(BoosterKind kind)
        {
            if (BoosterSystem.GetCount(kind) <= 0)
                BoosterSystem.Add(kind, 1);
        }

        /// <summary>Ends the tutorial successfully: removes guidance and restrictions, then reports completion once.</summary>
        protected void FinishStep()
        {
            if (_isFinished)
                return;
            _isFinished = true;
            StopStep();
            RaiseCompleted();
        }

        private async UniTaskVoid RunAsync()
        {
            var token = this.GetCancellationTokenOnDestroy();
            var compass = BoosterSystem.Boosters.OfType<CompassBooster>().FirstOrDefault();
            var finger = compass != null ? compass.FingerPresentation : null;
            if (!AnomalyBoosterController.IsValidHint(finger))
            {
                Debug.LogError("[Tutorial] The hint finger presentation is missing or invalid, so the pointer cannot be shown.");
                return;
            }

            await UniTask.WaitUntil(IsReadyToStart, cancellationToken: token);
            _isActive = true;
            var target = OnStepStarted();
            _overlay = TutorialOverlay.Create(_hud.HudCanvas, _message, finger, _messageMin, _messageMax);
            _overlay.SetTargets(target, target, _hud.PauseButtonRect);
        }

        private bool IsReadyToStart()
        {
            return _windowSystem.OpenWindowsCount == 0 && Level != null && IsTargetAvailable();
        }

        private void StopStep()
        {
            if (!_isActive)
                return;
            _isActive = false;
            OnStepStopped();
            if (_overlay != null)
                Destroy(_overlay.gameObject);
            _overlay = null;
        }

        protected override void OnDestroy()
        {
            StopStep();
            base.OnDestroy();
        }
    }
}
