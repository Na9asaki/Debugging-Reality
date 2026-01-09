using UnityEngine.Events;

namespace Game.Source.GlobalChanges.Changes
{
    public class ConceptsEnabled : RuleChanger
    {
        public UnityEvent OnConceptsActivated;
        
        public override void Apply()
        {
            OnConceptsActivated.Invoke();
        }
    }
}