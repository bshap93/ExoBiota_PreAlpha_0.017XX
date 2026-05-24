using FirstPersonPlayer.FPNPCs;
using FirstPersonPlayer.Interactable.BioOrganism.Creatures;
using FirstPersonPlayer.Interactable.NPC;
using FirstPersonPlayer.Interface;
using Helpers.Events;
using Helpers.Events.Dialog;
using Manager.DialogueScene;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace Helpers.Collider.NPC
{
    public class CreatureNPCActivationTrigger : MonoBehaviour, MMEventListener<MakeContactWithNPCEvent>,
        MMEventListener<LoadedManagerEvent>
    {
        [FormerlySerializedAs("deactivateAfterFirstContact")] [SerializeField]
        bool deactivateIfToggledAsContacted;
        [SerializeField] bool deactivateAfterTrigger;
        [ValueDropdown("GetNpcIdOptions")] [SerializeField]
        string npcId;
        [SerializeField] BaseNPCController creatureController;


        bool _shouldActivate;

        void OnEnable()
        {
            this.MMEventStartListening<MakeContactWithNPCEvent>();
            this.MMEventStartListening<LoadedManagerEvent>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<MakeContactWithNPCEvent>();
            this.MMEventStopListening<LoadedManagerEvent>();
        }

        void OnTriggerEnter(UnityEngine.Collider other)
        {
            UpdateShouldActivate();
            if (_shouldActivate)
            {
                if (creatureController is IInteractable interactableCreatureController)
                    interactableCreatureController.Interact();

                if (deactivateAfterTrigger)
                {
                    _shouldActivate = false;
                    gameObject.SetActive(false);
                }
            }
        }
        public void OnMMEvent(LoadedManagerEvent eventType)
        {
            if (eventType.ManagerType == ManagerType.All) UpdateShouldActivate();
        }

        public void OnMMEvent(MakeContactWithNPCEvent eventType)
        {
            if (eventType.NPCId == npcId) UpdateShouldActivate();
        }
        static string[] GetNpcIdOptions()
        {
            return DialogueManager.GetAllNpcIdOptions();
        }


        void UpdateShouldActivate()
        {
            var hasNpcBeenContacted = false;
            if (FriendlyNPCManager.Instance != null)
                hasNpcBeenContacted = FriendlyNPCManager.Instance.HasNPCBeenContactedAtLeastOnce(npcId);

            if (hasNpcBeenContacted && deactivateIfToggledAsContacted)
            {
                gameObject.SetActive(false);
                _shouldActivate = true;
            }
            else if (hasNpcBeenContacted && !deactivateIfToggledAsContacted)
            {
                gameObject.SetActive(true);
                _shouldActivate = false;
            }
            else
            {
                gameObject.SetActive(true);
                _shouldActivate = true;
            }
        }
    }
}
