using System.Collections.Generic;
using FirstPersonPlayer.InputHandling;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;

namespace Helpers.ScriptableObjects.Interactable
{
    [CreateAssetMenu(
        fileName = "InteractableDefaultData", menuName = "Scriptable Objects/Interactable/InteractableDefaultData")]
    public class InteractableDefaultData : ScriptableObject
    {
        [Header("Reference")] [ReadOnly] [InfoBox("Auto-set from asset name. Rename the asset to change this.")]
        public string uniqueId;
        public float interactionDistance;
        public string interactableName;
        public Sprite interactableIcon;
        public string shortBlurb;
        public Sprite actionIcon;
        public string actionText;


#if UNITY_EDITOR
        public IEnumerable<ValueDropdownItem<int>> GetAllRewiredActions()
        {
            return AllRewiredActions.GetAllRewiredActions();
        }

#endif

#if UNITY_EDITOR
        void OnValidate()
        {
            if (uniqueId != name)
            {
                uniqueId = name;
                EditorUtility.SetDirty(this);
            }
        }
#endif
    }
}
