using System;
using DG.Tweening;
using FirstPersonPlayer;
using Helpers.Events;
using Helpers.Events.Terminals;
using Helpers.Events.Triggering;
using Manager.SceneManagers;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;
using Utilities.Interface;

namespace LevelConstruct.Elevator
{
    public class ElevatorRootSystem : MonoBehaviour, IRequiresUniqueID,
        MMEventListener<ElevatorRootSystemEvent>,
        MMEventListener<LoadedManagerEvent>
    {
        public string uniqueID;

        string _pendingDestinationId;

        Rigidbody _cabinRigidbody;
        bool _tweenActive;
        Vector3 _moveStart;
        Vector3 _moveEnd;
        float _moveDuration;
        float _moveElapsed;
        float _halfDuration;

        [Header("Elevator References")]
        [Tooltip("The cabin Transform that physically moves between floors.")]
        [SerializeField]
        Transform elevatorCabin;

        bool _initialized;

        public GameObject lockinColliders;

        [Header("Destinations")] public ElevatorDestination[] elevatorDestinations;

        [Header("Movement — Speed & Easing")] [Tooltip("Travel speed in world-units per second.")] [SerializeField]
        float moveSpeed = 4f;

        [Tooltip("Ease applied to the first half of the journey (acceleration).")] [SerializeField]
        Ease easeIn = Ease.InSine;

        [Tooltip("Ease applied to the second half of the journey (deceleration).")] [SerializeField]
        Ease easeOut = Ease.OutSine;

        [Header("Feedbacks")] [Tooltip("Played the moment the elevator begins moving.")] [SerializeField]
        MMFeedbacks departureFeedbacks;

        [Tooltip("Played when the elevator reaches its destination.")] [SerializeField]
        MMFeedbacks arrivalFeedbacks;

        [SerializeField] MMFeedbacks travelFeedbacks;

        [SerializeField] TeleportPlayer teleportPlayer;
        Sequence _activeTween;

        // ── Runtime state ──────────────────────────────────────────────────────

        string _currentDestinationId;
        bool _isMoving;

        ElevatorDestination _lastDestination;

        void Awake()
        {
            // Ensure the cabin has a kinematic Rigidbody so CharacterActor
            // can detect it as dynamic ground and track its velocity.
            if (elevatorCabin != null)
            {
                _cabinRigidbody = elevatorCabin.GetComponent<Rigidbody>();
                if (_cabinRigidbody == null)
                    _cabinRigidbody = elevatorCabin.gameObject.AddComponent<Rigidbody>();

                _cabinRigidbody.isKinematic = true;
                _cabinRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            }
        }
        void FixedUpdate()
        {
            if (!_tweenActive) return;

            _moveElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_moveElapsed / _moveDuration);

            // Two-phase ease: accelerate first half, decelerate second half
            float eased = EvaluateTwoPhaseEase(t);
            Vector3 target = Vector3.Lerp(_moveStart, _moveEnd, eased);

            _cabinRigidbody.MovePosition(target);

            if (t >= 1f)
            {
                _tweenActive = false;
                OnMoveComplete();
            }
        }
        
        void OnMoveComplete()
        {
            _isMoving = false;
            _currentDestinationId = _pendingDestinationId;

            ElevatorManager.Instance?.SetDestination(uniqueID, _currentDestinationId);
            arrivalFeedbacks?.PlayFeedbacks();
            travelFeedbacks?.StopFeedbacks();
            lockinColliders.SetActive(false);
            TriggerSceneUnload(_lastDestination.sceneName);
        }
        
        /// <summary>
        /// Maps [0..1] through an acceleration then deceleration curve.
        /// SmoothStep gives a nice S-curve without needing DOTween.
        /// </summary>
        float EvaluateTwoPhaseEase(float t)
        {
            // Mathf.SmoothStep already does ease-in-out (hermite)
            return Mathf.SmoothStep(0f, 1f, t);
        }

        // ── Unity lifecycle ────────────────────────────────────────────────────

        void OnEnable()
        {
            this.MMEventStartListening<ElevatorRootSystemEvent>();
            this.MMEventStartListening<LoadedManagerEvent>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<ElevatorRootSystemEvent>();
            this.MMEventStopListening<LoadedManagerEvent>();
            _activeTween?.Kill();
        }

        // ── IRequiresUniqueID ──────────────────────────────────────────────────

        public string UniqueID => uniqueID;
        public void SetUniqueID()
        {
            uniqueID = Guid.NewGuid().ToString();
        }
        public bool IsUniqueIDEmpty()
        {
            return string.IsNullOrEmpty(uniqueID);
        }

        // ── Event listeners ────────────────────────────────────────────────────

        public void OnMMEvent(ElevatorRootSystemEvent eventType)
        {
            if (eventType.ElevatorSystemId != uniqueID) return;
            MoveToDestination(eventType.DestinationId);
        }

        void Start()
        {
            if (!_initialized)
                Initialize();
        }

        public void OnMMEvent(LoadedManagerEvent eventType)
        {
            if (!_initialized)
                if (eventType.ManagerType == ManagerType.All)
                    Initialize();
        }

        // ── Initialization ─────────────────────────────────────────────────────

        void Initialize()
        {
            _initialized = true;
            if (elevatorCabin == null)
            {
                Debug.LogWarning($"[ElevatorRootSystem] '{name}' has no elevator cabin Transform assigned.");
                return;
            }

            // Try to restore the persisted destination first
            var savedId = ElevatorManager.Instance?.GetDestination(uniqueID);
            if (!string.IsNullOrEmpty(savedId))
            {
                var saved = GetDestinationById(savedId);
                if (saved != null)
                {
                    SnapToDestination(saved, savedId);
                    _lastDestination = saved;
                    return;
                }
            }

            lockinColliders.SetActive(false);

            // Fall back to first destination in the array
            if (elevatorDestinations != null && elevatorDestinations.Length > 0)
            {
                var first = elevatorDestinations[0];
                if (first.destinationTransform != null)
                {
                    SnapToDestination(first, first.destinationID);
                    _lastDestination = first;
                }
            }
        }

        // ── Public API ─────────────────────────────────────────────────────────

        /// <summary>
        ///     Moves the elevator cabin to <paramref name="destinationId" />.
        ///     Ignored while already moving or if the cabin is already there.
        /// </summary>
        public void MoveToDestination(string destinationId)
        {
            if (_isMoving)
            {
                Debug.Log($"[ElevatorRootSystem] '{name}' is already moving — ignoring new request.");
                return;
            }

            if (destinationId == _currentDestinationId)
            {
                Debug.Log($"[ElevatorRootSystem] '{name}' is already at destination '{destinationId}'.");
                return;
            }

            var dest = GetDestinationById(destinationId);
            if (dest == null)
            {
                Debug.LogWarning($"[ElevatorRootSystem] Destination '{destinationId}' not found on '{name}'.");
                return;
            }

            if (elevatorCabin == null)
            {
                Debug.LogWarning($"[ElevatorRootSystem] No elevator cabin assigned on '{name}'.");
                return;
            }

            _lastDestination = GetDestinationById(_currentDestinationId);

            ExecuteMove(dest, destinationId);
        }

        // Transform player;


        // ── Private helpers ────────────────────────────────────────────────────

        void ExecuteMove(ElevatorDestination dest, string destinationId)
        {
            _activeTween?.Kill();        // kill any legacy tween just in case
            lockinColliders.SetActive(true);
            
            _pendingDestinationId = destinationId;

            _moveStart    = elevatorCabin.position;
            _moveEnd      = dest.destinationTransform.position;
            _moveDuration = Vector3.Distance(_moveStart, _moveEnd)
                            / Mathf.Max(moveSpeed, 0.01f);
            _moveElapsed  = 0f;
            _halfDuration = _moveDuration * 0.5f;
            _tweenActive  = true;
            _isMoving     = true;

            departureFeedbacks?.PlayFeedbacks();
            travelFeedbacks?.PlayFeedbacks();
        }

        /// <summary>Instantly places the cabin at a destination, no tween.</summary>
        void SnapToDestination(ElevatorDestination dest, string destinationId)
        {
            elevatorCabin.position = dest.destinationTransform.position;
            _currentDestinationId = destinationId;
        }

        void TriggerSceneUnload(string sceneName)
        {
            MySceneTransitionAdditiveEvent.Trigger(
                MySceneTransitionAdditiveEvent.MySceneTransEventType.Unload, sceneName);
        }

        ElevatorDestination GetDestinationById(string id)
        {
            if (elevatorDestinations == null) return null;
            foreach (var d in elevatorDestinations)
                if (d.destinationID == id)
                    return d;

            return null;
        }

        // ── Nested types ───────────────────────────────────────────────────────

        [Serializable]
        public class ElevatorDestination
        {
            public string destinationID;
            public string destinationName;
            public Transform destinationTransform;
            public string sceneName;
        }
    }
}
