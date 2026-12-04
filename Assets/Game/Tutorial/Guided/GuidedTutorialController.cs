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
        private Vector2 _messageMin = new Vector2(0.06f, 0.68f);
        [SerializeField, Tooltip("Upper-right corner of the message plate in normalized screen coordinates (0..1); must be above and right of the lower-left corner.")]
        private Vector2 _messageMax = new Vector2(0.94f, 0.78f);
        [SerializeField, Range(0f, 0.6f), Tooltip("Extra downward shift of the message plate, as a fraction of the screen height (0.1 = 10% of the screen); 0 keeps Message Min/Max as is, larger values move the plate lower. Must keep the plate clear of the target area.")]
        private float _messageOffsetDown;
        [SerializeField, Tooltip("Sprite of the pointing finger used by this tutorial; when empty the finger of the Hint booster is used.")]
        private Sprite _fingerSprite;
        [SerializeField, Tooltip("Finger width and height in canvas units; both must be positive. Applies only with a Finger Sprite.")]
        private Vector2 _fingerSize = new Vector2(110f, 128f);
        [SerializeField, Tooltip("Normalized fingertip location inside the Finger Sprite from its bottom-left corner (0..1); the tip is placed at the target center. Applies only with a Finger Sprite.")]
        private Vector2 _fingertip = new Vector2(0.17f, 0.97f);
        [SerializeField, Tooltip("Fill color of the message plate including its opacity (alpha 0 = invisible, 1 = fully opaque); lower alpha lets the game show through, higher improves text contrast.")]
        private Color _plateColor = new Color(0f, 0f, 0f, 0.85f);
        [SerializeField, Tooltip("Color of the outline drawn around the message plate; its alpha sets the outline opacity.")]
        private Color _plateOutlineColor = Color.white;
        [SerializeField, Min(0f), Tooltip("Thickness of the plate outline in canvas pixels; 0 hides the outline.")]
        private float _plateOutlineWidth = 3f;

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
            if (finger != null && _fingerSprite != null)
                finger = new AnomalyHintData
                {
                    FingerSprite = _fingerSprite, FingerSize = _fingerSize, Fingertip = _fingertip,
                    PulseDuration = finger.PulseDuration, PulseScale = finger.PulseScale
                };
            if (!AnomalyBoosterController.IsValidHint(finger))
            {
                Debug.LogError("[Tutorial] The hint finger presentation is missing or invalid, so the pointer cannot be shown.");
                return;
            }

            await UniTask.WaitUntil(IsReadyToStart, cancellationToken: token);
            _isActive = true;
            var target = OnStepStarted();
            _overlay = TutorialOverlay.Create(_hud.HudCanvas, _message, finger,
                new Vector2(_messageMin.x, _messageMin.y - _messageOffsetDown), new Vector2(_messageMax.x, _messageMax.y - _messageOffsetDown), _plateColor, _plateOutlineColor, _plateOutlineWidth);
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
