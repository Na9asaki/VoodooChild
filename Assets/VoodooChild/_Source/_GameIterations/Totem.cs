using System;
using UnityEngine;

namespace VoodooChild._Source._GameIterations
{
    public class Totem : MonoBehaviour
    {
        [SerializeField] private MeshRenderer reputationEyes;
        [SerializeField] private MeshRenderer karmaEyes;
        [SerializeField] private Vector2 limitKarma;
        [SerializeField] private Vector2 limitReputation;
        
        private Material reputationEyesMaterial;
        private Material karmaEyesMaterial;

        private void Awake()
        {
            reputationEyesMaterial = reputationEyes.material;
            karmaEyesMaterial = karmaEyes.material;
        }

        private void OnEnable()
        {
            KarmaSystem.OnreputationValueChanged += ChangeReputationEyesColor;
            KarmaSystem.OnKarmaValueChanged += ChangeKarmaEyesColor;
        }

        private void OnDisable()
        {
            KarmaSystem.OnreputationValueChanged -= ChangeReputationEyesColor;
            KarmaSystem.OnKarmaValueChanged -= ChangeKarmaEyesColor;
        }

        private void ChangeReputationEyesColor(float value)
        {
            float temp = Mathf.Lerp(limitReputation.x, limitReputation.y, 1 - value);
            Debug.Log($"Rep {value} | {temp}");
            reputationEyesMaterial.SetFloat("_Temperature", temp);
        }
        private void ChangeKarmaEyesColor(float value)
        {
            float temp = Mathf.Lerp(limitKarma.y, limitKarma.x, 1 - value);
            Debug.Log($"Karma {value} | {temp}");
            karmaEyesMaterial.SetFloat("_Temperature", temp);
        }
    }
}