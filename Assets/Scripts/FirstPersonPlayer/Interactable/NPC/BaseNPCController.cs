using FirstPersonPlayer.Combat.AINPC;
using Helpers.Events.NPCs;
using Manager.StateManager;
using Sirenix.OdinInspector;
using UnityEngine;

namespace FirstPersonPlayer.Interactable.NPC
{
    public abstract class BaseNPCController : MonoBehaviour
    {
        public CreatureStateManager.CreatureInitializationState initialCreatureInitializationState;

        public string uniqueID;

        protected bool TriggeredFirstMeeting;
        
        public bool hasEnergyShield;
        [ShowIf("hasEnergyShield")] public EnergyShieldCollider energyShieldCollider;



        public abstract void Initialize();

        public virtual void OnDespawn()
        {
            CreatureInitializationStateEvent.Trigger(
                CreatureStateEventType.SetNewCreatureState, uniqueID,
                CreatureStateManager.CreatureInitializationState.ShouldBeDestroyed);

            Destroy(gameObject);
        }
    }
}
