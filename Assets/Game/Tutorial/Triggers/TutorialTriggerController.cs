using System;
using System.Collections.Generic;

namespace Game.Tutorial.Triggers
{
    /// <summary>Observes the game for one trigger config type and reports registered tutorials whose trigger fired.</summary>
    public interface ITutorialTriggerController
    {
        Type ConfigType { get; }

        /// <summary>True when an activation that was not shown yet stays pending after the current level is unloaded.</summary>
        bool SurvivesLevelUnload { get; }

        void Register(TutorialTriggerConfig config, Action onTriggered);
    }

    /// <summary>Stores registrations of one config type; derived controllers subscribe to their event source and call <see cref="Notify"/>.</summary>
    public abstract class TutorialTriggerController<TConfig> : ITutorialTriggerController where TConfig : TutorialTriggerConfig
    {
        private readonly List<KeyValuePair<TConfig, Action>> _registrations = new List<KeyValuePair<TConfig, Action>>();

        public Type ConfigType => typeof(TConfig);
        public abstract bool SurvivesLevelUnload { get; }

        /// <summary>Adds a tutorial's trigger so that <paramref name="onTriggered"/> runs whenever the trigger fires.</summary>
        public void Register(TutorialTriggerConfig config, Action onTriggered)
        {
            _registrations.Add(new KeyValuePair<TConfig, Action>((TConfig)config, onTriggered));
        }

        /// <summary>Invokes every registration whose config satisfies the event.</summary>
        protected void Notify(Func<TConfig, bool> matches)
        {
            for (var i = 0; i < _registrations.Count; i++)
            {
                var registration = _registrations[i];
                if (matches(registration.Key))
                    registration.Value();
            }
        }
    }
}
