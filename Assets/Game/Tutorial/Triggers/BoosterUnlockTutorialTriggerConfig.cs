using Game.Boosters;
using UnityEngine;

namespace Game.Tutorial.Triggers
{
    /// <summary>Activates a tutorial when the selected booster becomes unlocked for the player, regardless of the unlock level.</summary>
    [CreateAssetMenu(fileName = "BoosterUnlockTutorialTrigger", menuName = "Game/Tutorial/Triggers/Booster Unlock")]
    public class BoosterUnlockTutorialTriggerConfig : TutorialTriggerConfig
    {
        [SerializeField, Tooltip("Booster whose unlock for the player activates the tutorial. Opening its window or using it does not.")]
        private BoosterKind _boosterKind = BoosterKind.Compass;

        public BoosterKind BoosterKind => _boosterKind;
    }
}
