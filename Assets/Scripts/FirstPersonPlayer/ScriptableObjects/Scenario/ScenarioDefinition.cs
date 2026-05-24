using System;
using System.Collections.Generic;
using System.Linq;
using JournalData.JournalTopics;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;

namespace FirstPersonPlayer.ScriptableObjects.Scenario
{
    [CreateAssetMenu(
        fileName = "ScenarioDefinition", menuName = "Scriptable Objects/Scenario/Scenario Definition",
        order = 0)]
    public class ScenarioDefinition : ScriptableObject
    {
        [Header("Reference")] [ReadOnly] [InfoBox("Auto-set from asset name. Rename the asset to change this.")]
        public string scenarioUniqueID;
        public string scenarioName;
        [Required] [AssetsOnly] public JournalTopic scenarioJournalTopic;

        [Header("Data Definitions")]
        [ListDrawerSettings(ShowItemCount = true, DraggableItems = false)]
        public List<BooleanFlag> booleanFlags;
        [FormerlySerializedAs("intFlags")]
        public List<IntCounter> intCounters;

        [Serializable]
        public class BooleanFlag
        {
            public string flagID;
            public bool initialValue;
        }

        [Serializable]
        public class IntCounter
        {
            public string counterID;
            public int initialValue;
        }


#if UNITY_EDITOR
        void OnValidate()
        {
            if (scenarioUniqueID != name)
            {
                scenarioUniqueID = name;
                EditorUtility.SetDirty(this);
            }
        }
#endif


#if UNITY_EDITOR
        [Button("Copy Boolean Flags to Clipboard")]
        [PropertyOrder(-1)]
        void CopyBooleanFlags()
        {
            GUIUtility.systemCopyBuffer = string.Join("\n", booleanFlags);
            Debug.Log($"Copied {booleanFlags.Count} boolean flags to clipboard.");
        }

        [Button("Copy Int Counters to Clipboard")]
        [PropertyOrder(-1)]
        void CopyIntCounters()
        {
            GUIUtility.systemCopyBuffer = string.Join("\n", intCounters);
            Debug.Log($"Copied {intCounters.Count} int counters to clipboard.");
        }
#endif
    }
}
