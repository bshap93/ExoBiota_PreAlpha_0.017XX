using FirstPersonPlayer.FPNPCs.AlienNPC;
using Helpers.Events.Combat;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace FirstPersonPlayer.Interactable.BioOrganism.Creatures
{
    public class AdvancedCreatureEnemyController : EnemyController

    {
        [SerializeField] MMFeedbacks walkingLoopFeedbacks;
        [SerializeField] MMFeedbacks runningLoopFeedbacks;

        [SerializeField] AlienNPCState initialState;
        public AlienNPCState CurrentState { get; set; }

        protected override void Start()
        {
            base.Start();

            // If no persisted state (none for now)
            SetState(initialState, isInitiallyHostile);
        }

        protected override void Update()
        {
            if (!IsActivated) return;
            if (isDead) return;
            if (IsAttacking) return; // Only attacks block everything

            if (isStunned)
            {
                navMeshAgent.velocity = Vector3.zero;
                walkingLoopFeedbacks?.StopFeedbacks();
                runningLoopFeedbacks?.StopFeedbacks();

                if (!doNotUseIdleState && IdleState != null && !IdleState.IsPlaying)
                    animancerComponent.Play(IdleState, 0.2f);

                CheckDeath();
                return;
            }


            var speed = navMeshAgent.velocity.magnitude;
            var velocity = navMeshAgent.velocity;

            if (speed < movementSpeedThreshold)
            {
                if (!doNotUseIdleState)
                    // Idle should NOT interrupt custom animations
                    if (!IsPlayingCustomAnimation && !IdleState.IsPlaying)
                        animancerComponent.Play(IdleState, 0.2f);

                walkingLoopFeedbacks?.StopFeedbacks();
                runningLoopFeedbacks?.StopFeedbacks();
            }
            else if (speed < walkRunThreshold)
            {
                PlayMovementAnimation(velocity, speed);
                IsPlayingCustomAnimation = false;

                if (walkingLoopFeedbacks != null && !walkingLoopFeedbacks.IsPlaying)
                    walkingLoopFeedbacks.PlayFeedbacks();
            }
            else
            {
                PlayMovementAnimation(velocity, speed);
                IsPlayingCustomAnimation = false;

                if (runningLoopFeedbacks != null && !runningLoopFeedbacks.IsPlaying)
                    runningLoopFeedbacks.PlayFeedbacks();
            }


            CheckDeath();
        }


        public void SetState(AlienNPCState newState, bool isHostile)
        {
            var stateChanged = newState != CurrentState || isHostile != IsHostile;

            CurrentState = newState;
            IsHostile = isHostile;

            // Working/stationary states are "custom" from EnemyController's perspective —
            // this prevents Update() from stomping them with IdleState.
            IsPlayingCustomAnimation = newState == AlienNPCState.Working
                                       || newState == AlienNPCState.InDialogue
                                       || newState == AlienNPCState.FriendlyAndHailable;


            if (stateChanged)
                AlienNotifyFriendsOfStateEvent.Trigger(uniqueID, isHostile, newState);


            PlayAnimationsForState(newState);
        }

        void PlayAnimationsForState(AlienNPCState state)
        {
        }
    }
}
