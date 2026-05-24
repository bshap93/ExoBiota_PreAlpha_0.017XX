using System;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using Utilities.Interface;

namespace JournalData.JournalTopics
{
    [Serializable]
    public enum JournalTopicType
    {
        Character,
        Scenario,
        Location,
        EnvironmentObjects,
        Lore,
        Help
    }

    public enum ExobiotaArea
    {
        AshpoolSprings,
        MagniumMines,
        None
    }

    [CreateAssetMenu(fileName = "JournalTopic", menuName = "Scriptable Objects/Journal/JournalTopic")]
    public class JournalTopic : ScriptableObject, IRequiresUniqueID
    {
        [ReadOnly] [InfoBox("Auto-set from asset name. Rename the asset to change this.")]
        public string uniqueID;
        public string journalTopicName;
        public JournalTopicType topicType;
        public ExobiotaArea associatedArea;

        public string[] keywords;
        // public JournalTopic Copy()
        // {
        //     
        // }

#if UNITY_EDITOR
        void OnValidate()
        {
            if (uniqueID != name)
            {
                uniqueID = name;
                EditorUtility.SetDirty(this);
            }
        }
#endif
        public string UniqueID => uniqueID;
        public void SetUniqueID()
        {
            uniqueID = Guid.NewGuid().ToString();
        }
        public bool IsUniqueIDEmpty()
        {
            return string.IsNullOrEmpty(uniqueID);
        }
    }
}
