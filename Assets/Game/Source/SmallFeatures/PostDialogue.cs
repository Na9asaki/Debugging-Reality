using System;
using System.Collections;
using Game.Source.Tasks.TaskCompletedActions;
using Game.Source.Tasks.Types;
using UnityEngine;

namespace Game.Source.SmallFeatures
{
    public class PostDialogue : TaskCompletedAction
    {
        [SerializeField] private string _phrase;
        [SerializeField] private float _duration;
        [SerializeField] private bool _enabled = true;

        private bool _state;

        private void Start()
        {
            _state = _enabled;
        }

        private IEnumerator TalkRoutine()
        {
            yield return new WaitForSeconds(_duration);
            DialogSystem.Ask(_phrase);
            _state = _enabled;
        }

        public void Activate()
        {
            _state = true;
            Do(null);
        }

        protected override void Do(TaskItem task)
        {
            if (_state)
                StartCoroutine(TalkRoutine());
        }
    }
}