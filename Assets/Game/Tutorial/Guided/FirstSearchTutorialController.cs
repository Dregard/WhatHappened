using System.Collections.Generic;
using Game.Anomalies;
using UnityEngine;

namespace Game.Tutorial.Guided
{
    /// <summary>Points at a random unfound first-stage anomaly and lets only that anomaly be found; completes the moment it is found.</summary>
    public sealed class FirstSearchTutorialController : GuidedTutorialController
    {
        private readonly List<AnomalyData> _candidates = new();
        private AnomalySearchSystem _search;
        private string _targetId;

        protected override bool IsTargetAvailable()
        {
            var search = Level.Search;
            if (!search.IsStarted || search.IsPaused || search.IsCompleted || search.IsTransitionPending || search.StageIndex != 0)
                return false;
            CollectCandidates(search);
            return _candidates.Count > 0;
        }

        protected override RectTransform OnStepStarted()
        {
            _search = Level.Search;
            CollectCandidates(_search);
            var target = _candidates[Random.Range(0, _candidates.Count)];
            _targetId = target.Id;
            _search.RestrictedAnomalyId = _targetId;
            _search.Found += HandleFound;
            return Level.GetAnomalyRect(_targetId);
        }

        protected override void OnStepStopped()
        {
            if (_search == null)
                return;
            _search.Found -= HandleFound;
            _search.RestrictedAnomalyId = null;
            _search = null;
        }

        /// <summary>Lists the displayed first-stage anomalies that are not found yet and have an on-board rectangle to point at.</summary>
        private void CollectCandidates(AnomalySearchSystem search)
        {
            _candidates.Clear();
            foreach (var anomaly in search.CurrentAnomalies)
            {
                if (!search.IsFound(anomaly.Id) && Level.GetAnomalyRect(anomaly.Id) != null)
                    _candidates.Add(anomaly);
            }
        }

        private void HandleFound(AnomalyData anomaly)
        {
            if (anomaly.Id == _targetId)
                FinishStep();
        }
    }
}
