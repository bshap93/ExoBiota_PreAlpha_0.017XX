using System.Collections.Generic;
using FirstPersonPlayer.FPNPCs.AlienNPC;
using FirstPersonPlayer.Interactable.BioOrganism.Creatures;
using UnityEngine;

namespace NewScript.Triggere
{
    public class CreatureActivationTrigger : MonoBehaviour
    {
        [SerializeField] CreatureController[] creaturesToActivate;
        readonly List<AlienNPCAnimancerController> _alienNPCAnimancerControllers = new();
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            // if gameobject with creature has alienNPCAnimancerController, add
            foreach (var creature in creaturesToActivate)
                if (creature != null)
                {
                    var alienNPCAnimancerController = creature.GetComponent<AlienNPCAnimancerController>();
                    if (alienNPCAnimancerController != null)
                        _alienNPCAnimancerControllers.Add(alienNPCAnimancerController);
                }

            DeactivateKnownCreatures();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("FirstPersonPlayer"))
            {
                // Enable Animator FIRST so Animancer graph init doesn't warn
                foreach (var alienNPCAnimancerController in _alienNPCAnimancerControllers)
                    if (alienNPCAnimancerController != null)
                        alienNPCAnimancerController.ActiveateController();

                foreach (var creature in creaturesToActivate)
                    if (creature != null)
                    {
                        creature.gameObject.SetActive(true);
                        creature.ActivateCreature();
                    }
            }
        }


        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("FirstPersonPlayer")) DeactivateKnownCreatures();
        }
        void DeactivateKnownCreatures()
        {
            foreach (var creature in creaturesToActivate)
                if (creature != null && creature.ShouldDeactivateUponPlayerLeavingArea)
                    creature.DeactivateCreature();

            // creature.gameObject.SetActive(false);
            foreach (var alienNPCAnimancerController in _alienNPCAnimancerControllers)
                if (alienNPCAnimancerController != null)
                    alienNPCAnimancerController.DeactivateController();
        }
    }
}
