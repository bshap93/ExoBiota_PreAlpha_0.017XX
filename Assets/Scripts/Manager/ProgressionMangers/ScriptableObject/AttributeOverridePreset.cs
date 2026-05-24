using Sirenix.OdinInspector;
using UnityEngine;

namespace Manager.ProgressionMangers.ScriptableObject
{
    [CreateAssetMenu(
        fileName = "AttributeOverridePreset", menuName = "Scriptable Objects/Character/AttributeOverridePreset",
        order = 1)]
    public class AttributeOverridePreset : UnityEngine.ScriptableObject
    {
        public bool overrideAttributesOnLoad;
        [ShowIf("overrideAttributesOnLoad")] [SerializeField]
        int overrideStrength = 2;
        [ShowIf("overrideAttributesOnLoad")] [SerializeField]
        int overrideAgility = 2;
        [ShowIf("overrideAttributesOnLoad")] [SerializeField]
        int overrideDexterity = 2;
        [ShowIf("overrideAttributesOnLoad")] [SerializeField]
        int overrideToughness = 2;
        [ShowIf("overrideAttributesOnLoad")] [SerializeField]
        int overrideExobiotic = 2;
        [ShowIf("overrideAttributesOnLoad")] [SerializeField]
        int overrideWillpower = 2;

        public int GetOverrideStrength()
        {
            return overrideStrength;
        }
        public int GetOverrideAgility()
        {
            return overrideAgility;
        }
        public int GetOverrideDexterity()
        {
            return overrideDexterity;
        }

        public int GetOverrideToughness()
        {
            return overrideToughness;
        }
        public int GetOverrideExobiotic()
        {
            return overrideExobiotic;
        }
        public int GetOverrideWillpower()
        {
            return overrideWillpower;
        }
    }
}
