using UnityEngine;
using VoodooChild._Source.Tutorials.TutorialsStateMachine.States;

namespace VoodooChild._Source.Tutorials.TutorialStepData
{
    [CreateAssetMenu(menuName = "VoodooChild/Tutorial/StepData", fileName = "StepData")]
    public class StepData : ScriptableObject
    {
        [field: SerializeField, SerializeReference, SubclassSelector] public TutorialStep Step { get; private set; }
        [field: SerializeField] public string Subtitle { get; private set; }
        [field: SerializeField] public string HintMessage { get; private set; }
    }
}