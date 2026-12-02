using UnityEngine;

namespace Game.Anomalies
{
    /// <summary>Slot of the original photo thumbnail authored in the HUD prefab. Its size and position follow the HUD layout; the search view clones the inactive template into it for each level.</summary>
    public sealed class PhotoFrameView : MonoBehaviour
    {
        [SerializeField] private GameObject _template;

        /// <summary>Inactive Polaroid with the thumbnail that fills the slot; it is cloned, never shown itself.</summary>
        public GameObject Template { get { return _template; } }
    }
}
