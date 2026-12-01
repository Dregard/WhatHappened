using System;
using System.Collections.Generic;
using Game.Profile;

namespace Game.Tutorial
{
    /// <summary>Saved tutorial progress: IDs of tutorials the player has completed for good.</summary>
    [Serializable]
    public class TutorialProfile : IProfile
    {
        public List<string> CompletedTutorialIds = new();
    }
}
