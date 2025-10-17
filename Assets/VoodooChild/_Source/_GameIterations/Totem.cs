using System;
using UnityEngine;

namespace VoodooChild._Source._GameIterations
{
    public class Totem : MonoBehaviour
    {
        [SerializeField] private MeshRenderer[] reputationEyes;
        [SerializeField] private MeshRenderer[] karmaEyes;
        [SerializeField] private Color lowReputation;
        [SerializeField] private Color lowKarma;
        
        private Material reputationEyesMaterial;
        private Material karmaEyesMaterial;
        
        private Color baseReputationEyesColor;
        private Color baseKarmaEyesColor;

        private void Awake()
        {
            reputationEyesMaterial = reputationEyes[0].material;
            karmaEyesMaterial = karmaEyes[0].material;
            baseReputationEyesColor = reputationEyes[0].material.color;
            baseKarmaEyesColor = karmaEyes[0].material.color;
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
            float t = value / 100;
            Color tColor = Color.Lerp(baseReputationEyesColor, lowReputation, t);
            reputationEyesMaterial.color = tColor;
        }
        private void ChangeKarmaEyesColor(float value)
        {
            float t = value / 100;
            Color tColor = Color.Lerp(baseKarmaEyesColor, lowKarma, t);
            karmaEyesMaterial.color = tColor;
        }
    }
}