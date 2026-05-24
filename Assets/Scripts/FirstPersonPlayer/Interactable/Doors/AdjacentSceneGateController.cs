using System;
using System.Collections;
using System.Collections.Generic;
using EditorScripts;
using FirstPersonPlayer.InputHandling;
using FirstPersonPlayer.Interface;
using Helpers.Events;
using Helpers.Events.Triggering;
using Helpers.Events.UI;
using Helpers.ScriptableObjects.Interactable;
using Manager;
using MoreMountains.Tools;
using SharedUI.Interface;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Utilities.Interface;

namespace FirstPersonPlayer.Interactable.Doors
{
    public class AdjacentSceneGateController : MonoBehaviour, IInteractable, IRequiresUniqueID, IBillboardable,
        IHoverable, MMEventListener<SceneLoadedEvent>
    {
        public string uniqueId;

        [ValueDropdown(nameof(GetSceneNames))] public string originSceneName;

        [FormerlySerializedAs("overrideSpawnInfo")] [SerializeField] [InlineProperty] [HideLabel]
        SpawnInfoEditor spawnPointDestination;


        [SerializeField] bool canInteract;

        public InteractableDefaultData defaultData;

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

        SceneObjectData _sceneObjectData;


        void OnEnable()
        {
            this.MMEventStartListening<SceneLoadedEvent>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<SceneLoadedEvent>();
        }

        public void Interact()
        {
            if (canInteract)
                MySceneTransitionAdditiveEvent.Trigger(
                    MySceneTransitionAdditiveEvent.MySceneTransEventType.Load, spawnPointDestination.SceneName);
            else
                AlertEvent.Trigger(
                    AlertReason.BrokenMachine,
                    "This gate takes you to another area. Not accessible currently for playtest.",
                    "Area not Accessible");
        }

        IEnumerator ContinueInteract()
        {
            yield return new WaitForEndOfFrame();

            var spawnPoint = GameObject.Find(spawnPointDestination.SpawnPointId);

            TeleportPlayerEvent.Trigger(spawnPoint.transform);

            MySceneTransitionAdditiveEvent.Trigger(
                MySceneTransitionAdditiveEvent.MySceneTransEventType.Unload, originSceneName);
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
            return canInteract;
        }
        public bool IsInteractable()
        {
            return true && CanInteract();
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
        public string UniqueID => uniqueId;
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
        static IEnumerable<string> GetSceneNames()
        {
            return PlayerSpawnManager.GetSceneOptions();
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
        public void OnMMEvent(SceneLoadedEvent eventType)
        {
            if (eventType.SceneName == spawnPointDestination.SceneName)
                StartCoroutine(ContinueInteract());
        }
    }
}
