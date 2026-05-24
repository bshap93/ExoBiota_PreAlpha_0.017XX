using System.Collections.Generic;
using Animancer;
using FirstPersonPlayer.InputHandling;
using FirstPersonPlayer.Interface;
using Helpers.Events;
using Helpers.Events.Machine;
using Manager;
using Manager.SceneManagers;
using SharedUI.Interface;
using Sirenix.OdinInspector;
using UnityEngine;

namespace FirstPersonPlayer.Interactable.Doors
{
    public class GenericLockedDoorPanel : MonoBehaviour, IInteractable, IBillboardable, IHoverable
    {
        [SerializeField] bool requireKey;

        [ShowIf("requireKey")] [SerializeField]
        string keyId;

        [SerializeField] DoorEventType panelEffect;
        [SerializeField] GenericLockedDoor linkedDoor;
        bool _isDoorOpen = false;
        bool _isDoorLocked = false;

        public UnityEvent onInteract;

        SceneObjectData _sceneObjectData;
#if UNITY_EDITOR
        [ValueDropdown(nameof(GetAllRewiredActions))]
#endif
        public int actionId;

        [SerializeField] float interactionDistance = 4f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _isDoorOpen = linkedDoor.IsDoorOpen;
            _isDoorLocked = linkedDoor.IsLocked;
        }

        public void Interact()
        {
            onInteract.Invoke();
            DoorEvent.Trigger(linkedDoor.UniqueID, panelEffect);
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
            if (!requireKey) return true;

            // elaborate once we actually need key
            return false;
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
            return interactionDistance;
        }
        public string GetName()
        {
            return "Door Panel";
        }
        public Sprite GetIcon()
        {
            return ExaminationManager.Instance.iconRepository.doorIcon;
        }
        public string ShortBlurb()
        {
            return "N/A";
        }
        public Sprite GetActionIcon()
        {
            return ExaminationManager.Instance.iconRepository.interactIcon;
        }
        public string GetActionText()
        {
            return "Use";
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

#if UNITY_EDITOR
        public IEnumerable<ValueDropdownItem<int>> GetAllRewiredActions()
        {
            return AllRewiredActions.GetAllRewiredActions();
        }

#endif
    }
}
