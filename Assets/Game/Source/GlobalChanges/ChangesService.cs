using System;
using System.Collections.Generic;
using Game.Source.GlobalChanges.Changes;
using UnityEngine;

namespace Game.Source.GlobalChanges
{
    public class ChangesService : MonoBehaviour
    {
        [Serializable]
        public struct Changes
        {
            [SerializeField] public List<RuleChanger> _ruleChangers;
        }

        [SerializeField] private List<Changes> _ruleChangers;

        private void OnEnable()
        {
            DayService.OnDayChange += Apply;
        }

        private void OnDisable()
        {
            DayService.OnDayChange -= Apply;
        }

        private void Apply(int day)
        {
            Debug.Log($"[LOG] Change service: {day} {_ruleChangers[day]._ruleChangers.Count}");
            foreach (var ruleChanger in _ruleChangers[day]._ruleChangers)
            {
                ruleChanger?.Apply();
            }
        }
    }
}