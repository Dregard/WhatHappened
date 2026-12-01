using System.Collections.Generic;
using Game.Levels;
using Game.Profile;
using Game.Tutorial;
using UnityEngine;
using Zenject;

namespace Game.Tutorial.Triggers
{
    /// <summary>Routes each tutorial's trigger config to the controller of its type, queues activated tutorials and shows them one at a time in activation order. Completed tutorials are saved in the profile and never queued again.</summary>
    public class TutorialSystem
    {
        private struct PendingTutorial
        {
            public string Id;
            public TutorialController Prefab;
            public bool SurvivesLevelUnload;
        }

        private readonly DiContainer _container;
        private readonly LevelController _levelController;
        private readonly TutorialProfileController _profileController;
        private readonly ProfileSystem _profileSystem;
        private readonly List<PendingTutorial> _pending = new List<PendingTutorial>();
        private TutorialController _running;
        private string _runningId;

        public TutorialSystem(TutorialsData data, List<ITutorialTriggerController> controllers, DiContainer container, LevelController levelController,
            TutorialProfileController profileController, ProfileSystem profileSystem)
        {
            _container = container;
            _levelController = levelController;
            _profileController = profileController;
            _profileSystem = profileSystem;

            var controllersByType = new Dictionary<System.Type, ITutorialTriggerController>();
            foreach (var controller in controllers)
                controllersByType[controller.ConfigType] = controller;

            if (data == null || data.Tutorials == null)
                return;

            foreach (var tutorial in data.Tutorials)
            {
                if (tutorial.TutorialPrefab == null || tutorial.Trigger == null || string.IsNullOrEmpty(tutorial.Id))
                {
                    Debug.LogError("[Tutorial] A tutorial entry requires an ID, a prefab and a trigger config.");
                    continue;
                }

                if (!controllersByType.TryGetValue(tutorial.Trigger.GetType(), out var triggerController))
                {
                    Debug.LogError($"[Tutorial] No trigger controller for {tutorial.Trigger.GetType().Name}.");
                    continue;
                }

                var id = tutorial.Id;
                var prefab = tutorial.TutorialPrefab;
                var survives = triggerController.SurvivesLevelUnload;
                triggerController.Register(tutorial.Trigger, () => Enqueue(id, prefab, survives));
            }
        }

        /// <summary>Shows the next activated tutorial in the loaded level unless one is already running.</summary>
        public void StartPending()
        {
            if (_running != null || _pending.Count == 0)
                return;

            var next = _pending[0];
            _pending.RemoveAt(0);
            _runningId = next.Id;
            _running = _container.InstantiatePrefabForComponent<TutorialController>(next.Prefab, _levelController.transform);
            _running.Completed += HandleCompleted;
            _running.Begin();
        }

        /// <summary>Removes the running tutorial and activations bound to the unloaded level; an unfinished tutorial stays unsaved and is offered again later.</summary>
        public void HandleLevelUnloaded()
        {
            if (_running != null)
            {
                _running.Completed -= HandleCompleted;
                Object.Destroy(_running.gameObject);
                _running = null;
                _runningId = null;
            }

            _pending.RemoveAll(p => !p.SurvivesLevelUnload);
        }

        private void Enqueue(string id, TutorialController prefab, bool survivesLevelUnload)
        {
            if (_profileController.IsCompleted(id) || id == _runningId || _pending.Exists(p => p.Id == id))
                return;

            _pending.Add(new PendingTutorial { Id = id, Prefab = prefab, SurvivesLevelUnload = survivesLevelUnload });
        }

        private void HandleCompleted()
        {
            var finished = _running;
            _profileController.Complete(_runningId);
            _profileSystem.Save();
            _running = null;
            _runningId = null;
            finished.Completed -= HandleCompleted;
            Object.Destroy(finished.gameObject);
            StartPending();
        }
    }
}
