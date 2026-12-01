using Game.Profile;
using Zenject;

namespace Game.Tutorial
{
    /// <summary>Owns the saved list of completed tutorials.</summary>
    public class TutorialProfileController : ProfileHolderBase<TutorialProfile>
    {
        public TutorialProfileController(SignalBus signalBus) : base(signalBus, "Tutorials")
        {
        }

        protected override TutorialProfile CreateDefaultProfile()
        {
            return new TutorialProfile();
        }

        protected override void OnProfileSet()
        {
        }

        /// <summary>Reports whether the tutorial was completed in this or an earlier session.</summary>
        public bool IsCompleted(string tutorialId)
        {
            return Profile.CompletedTutorialIds.Contains(tutorialId);
        }

        /// <summary>Records a completed tutorial; the caller saves the profile.</summary>
        public void Complete(string tutorialId)
        {
            if (!Profile.CompletedTutorialIds.Contains(tutorialId))
                Profile.CompletedTutorialIds.Add(tutorialId);
        }
    }
}
