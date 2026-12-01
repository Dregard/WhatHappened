using System;
using UnityEngine;

namespace Game.Tutorial.Triggers
{
    /// <summary>Authored tutorials, each pairing a tutorial prefab with the trigger config that activates it.</summary>
    [CreateAssetMenu(fileName = "TutorialsData", menuName = "Game/Tutorial/TutorialsData")]
    public class TutorialsData : ScriptableObject
    {
        public TutorialConfig[] Tutorials = Array.Empty<TutorialConfig>();
    }

    [Serializable]
    public struct TutorialConfig
    {
        [Tooltip("Unique ID under which completion of this tutorial is saved in the profile. Changing it makes players see the tutorial again; it must not be empty or shared with another tutorial.")]
        public string Id;
        [Tooltip("Tutorial shown when the trigger fires.")]
        public TutorialController TutorialPrefab;
        [Tooltip("Trigger config of either type (level start or booster unlock) with its own settings.")]
        public TutorialTriggerConfig Trigger;
    }
}
