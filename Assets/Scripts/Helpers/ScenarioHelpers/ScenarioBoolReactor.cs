using System.Collections.Generic;
using System.Linq;
using FirstPersonPlayer.ScriptableObjects.Scenario;
using Helpers.Events.Progression.Scenario;
using Manager.StateManager;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace Helpers.ScenarioHelpers
{
    public class ScenarioBoolReactor : MonoBehaviour,
        MMEventListener<ScenarioBoolValueEvent>,
        MMEventListener<ScenarioLifeCycleEvent>
    {
        [Header("Scenario Binding")] [ValueDropdown(nameof(GetScenarioIds))]
        public string scenarioUniqueId;

        [ValueDropdown(nameof(GetBooleanFlagIds))]
        public string flagId;

        [Header("Reactions")] public UnityEvent onBecameTrue;
        public UnityEvent onBecameFalse;

        [Header("Options")] [Tooltip("If true, fires the matching event on Start based on current saved state.")]
        public bool initializeOnStart = true;


        [Button("Force Start Scenario & Initialize")]
        [PropertyOrder(100)]
        void DebugForceInitialize()
        {
            var mgr = ScenarioManager.Instance;
            if (mgr == null)
            {
                Debug.LogWarning("ScenarioManager not found.");
                return;
            }

            if (!mgr.IsScenarioActive(scenarioUniqueId))
                mgr.StartScenario(scenarioUniqueId);

            TryInitializeFromSavedState();
        }

        bool _lastKnownValue;
        bool _initialized;


        void OnEnable()
        {
            this.MMEventStartListening<ScenarioBoolValueEvent>();
            this.MMEventStartListening<ScenarioLifeCycleEvent>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<ScenarioBoolValueEvent>();
            this.MMEventStopListening<ScenarioLifeCycleEvent>();
        }


        // Called every time any scenario bool flag changes
        public void OnMMEvent(ScenarioBoolValueEvent eventType)
        {
            if (eventType.ScenarioUniqueID != scenarioUniqueId) return;
            if (eventType.KeyId != flagId) return;

            ApplyValue(eventType.Value);
        }

        void TryInitializeFromSavedState()
        {
            var mgr = ScenarioManager.Instance;
            if (mgr == null) return;

            // // If scenario isn't started, start it
            // if (!mgr.IsScenarioActive(scenarioUniqueId))
            // {
            //     mgr.StartScenario(scenarioUniqueId);
            // }
            try
            {
                var value = mgr.GetBooleanFlagValue(scenarioUniqueId, flagId);
                ApplyValue(value);
            }
            catch
            {
                // Scenario or flag doesn't exist yet — nothing to initialize
            }
        }

        public void SetBooleanFlagValue(bool value)
        {
            ScenarioBoolValueEvent.Trigger(scenarioUniqueId, flagId, value);
        }

        void ApplyValue(bool value)
        {
            // Optional: skip if value hasn't changed (avoids duplicate fires)
            if (_initialized && value == _lastKnownValue) return;

            _lastKnownValue = value;
            _initialized = true;

            if (value)
                onBecameTrue?.Invoke();
            else
                onBecameFalse?.Invoke();
        }

        // --- Odin dropdowns (same pattern as AffectingScenarioEditor) ---

        static IEnumerable<ValueDropdownItem<string>> GetScenarioIds()
        {
#if UNITY_EDITOR
            var scenarios = Resources.LoadAll<ScenarioDefinition>("Scenarios");
            return scenarios.Select(s =>
                new ValueDropdownItem<string>(s.scenarioName, s.scenarioUniqueID));
#else
        return Enumerable.Empty<ValueDropdownItem<string>>();
#endif
        }

        IEnumerable<string> GetBooleanFlagIds()
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(scenarioUniqueId))
                return Enumerable.Empty<string>();

            var scenario = Resources.LoadAll<ScenarioDefinition>("Scenarios")
                .FirstOrDefault(s => s.scenarioUniqueID == scenarioUniqueId);

            return scenario == null
                ? Enumerable.Empty<string>()
                : scenario.booleanFlags.Select(f => f.flagID);
#else
        return Enumerable.Empty<string>();
#endif
        }
        public void OnMMEvent(ScenarioLifeCycleEvent eventType)
        {
            if (!initializeOnStart) return;

            TryInitializeFromSavedState();
        }
    }
}
