using System;
using System.Collections.Generic;
using FirstPersonPlayer.InputHandling;
using FirstPersonPlayer.Interface;
using Helpers.Events;
using Helpers.Events.Dialog;
using Helpers.Events.Spawn;
using Helpers.ScriptableObjects.Interactable;
using Lightbug.Utilities;
using Manager.DialogueScene;
using MoreMountains.Feedbacks;
using SharedUI.Interface;
using Sirenix.OdinInspector;
using UnityEngine;
using Utilities.Interface;

namespace FirstPersonPlayer.Interactable.Crafting
{
    public enum CraftingStationType
    {
        WeaponsUpgrade
    }

    public class CraftingStationInteractable : MonoBehaviour, IRequiresUniqueID, IBillboardable, IHoverable,
        IInteractable
    {
        public string nodeToUse;

        [ValueDropdown("GetNpcIdOptions")] public
            string npcId;

        public string defaultStartNode = "CraftingStation00";


        public InteractableDefaultData defaultData;
        public string uniqueId;

        public CraftingStationType craftingStationType;

        public MMFeedbacks startDialogueFeedback;


        public string UniqueID => uniqueId;
        protected SceneObjectData _sceneObjectData;

#if UNITY_EDITOR
        [ValueDropdown(nameof(GetAllRewiredActions))]
#endif
        public int actionId;

#if UNITY_EDITOR
        public IEnumerable<ValueDropdownItem<int>> GetAllRewiredActions()
        {
            return AllRewiredActions.GetAllRewiredActions();
        }

#endif

        static string[] GetNpcIdOptions()
        {
            return DialogueManager.GetAllNpcIdOptions();
        }

        public void SetUniqueID()
        {
            uniqueId = Guid.NewGuid().ToString();
        }
        public bool IsUniqueIDEmpty()
        {
            return string.IsNullOrEmpty(uniqueId);
        }
        public string GetName()
        {
            return defaultData.interactableName;
        }
        public Sprite GetIcon()
        {
            return defaultData.interactableIcon;
        }
        public string ShortBlurb()
        {
            return defaultData.shortBlurb;
        }
        public Sprite GetActionIcon()
        {
            return defaultData.actionIcon;
        }
        public string GetActionText()
        {
            return defaultData.actionText;
        }
        public bool OnHoverStart(GameObject go)
        {
            _sceneObjectData = SceneObjectData.Empty();

            _sceneObjectData.ActionIcon = GetActionIcon();
            _sceneObjectData.ActionText = GetActionText();
            _sceneObjectData.Name = GetName();
            _sceneObjectData.ShortBlurb = ShortBlurb();
            _sceneObjectData.Icon = GetIcon();

            BillboardEvent.Trigger(_sceneObjectData, BillboardEventType.Show);

            if (actionId != 0) ControlsHelpEvent.Trigger(ControlHelpEventType.Show, actionId);

            return true;
        }
        public bool OnHoverStay(GameObject go)
        {
            return true;
        }
        public bool OnHoverEnd(GameObject go)
        {
            if (_sceneObjectData == null) _sceneObjectData = SceneObjectData.Empty();

            BillboardEvent.Trigger(_sceneObjectData, BillboardEventType.Hide);
            if (actionId != 0) ControlsHelpEvent.Trigger(ControlHelpEventType.Hide, actionId);

            return true;
        }
        public void Interact()
        {
            if (!CanInteract()) return;

            if (nodeToUse.IsNullOrWhiteSpace())
                FirstPersonDialogueEvent.Trigger(FirstPersonDialogueEventType.StartDialogue, npcId, defaultStartNode);
            else
                FirstPersonDialogueEvent.Trigger(FirstPersonDialogueEventType.StartDialogue, npcId, nodeToUse);

            startDialogueFeedback?.PlayFeedbacks();


            MyUIEvent.Trigger(UIType.Any, UIActionType.Open);
        }
        public void Interact(string param)
        {
            Interact();
        }
        public void OnInteractionStart()
        {
        }
        public void OnInteractionEnd(string param)
        {
        }
        public bool CanInteract()
        {
            return true;
        }
        public bool IsInteractable()
        {
            return true;
        }
        public void OnFocus()
        {
        }
        public void OnUnfocus()
        {
        }
        public float GetInteractionDistance()
        {
            return defaultData.interactionDistance;
        }
    }
}
