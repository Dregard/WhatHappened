using UnityEngine;

namespace Game.Tutorial.Triggers
{
    /// <summary>Activates a tutorial when the level with the configured number is launched.</summary>
    [CreateAssetMenu(fileName = "LevelStartTutorialTrigger", menuName = "Game/Tutorial/Triggers/Level Start")]
    public class LevelStartTutorialTriggerConfig : TutorialTriggerConfig
    {
        [SerializeField, Min(1), Tooltip("Player level number (first level is 1) whose launch activates the tutorial.")]
        private int _levelNumber = 1;

        public int LevelNumber => _levelNumber;
    }
}
