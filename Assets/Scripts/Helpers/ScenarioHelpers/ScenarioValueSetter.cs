using System;
using System.Collections.Generic;
using System.Linq;
using FirstPersonPlayer.ScriptableObjects.Scenario;
using Helpers.Events.Progression.Scenario;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Helpers.ScenarioHelpers
{
    public class ScenarioValueSetter : MonoBehaviour
    {
        [Serializable]
        public enum ScenarioOperationType
        {
            SetFlag,
            SetCounter,
            IncrementCounter,
            DecrementCounter,
            ActivateScenario,
            DeactivateScenario
        }

        public ScenarioOperationType operationType;

        [Header("Scenario Binding")] [ValueDropdown(nameof(GetScenarioIds))]
        public string scenarioUniqueId;

        [ValueDropdown(nameof(GetBooleanFlagIds))]
        public string flagId;
        public bool flagValue;

        public bool setNotTriggerableOnExit = true;
        public bool setNotTriggerableOnEnter;

        bool _wasTriggered;

        public void Execute()
        {
            if (operationType == ScenarioOperationType.SetFlag)
            {
                Debug.Log($"Setting {flagId}" + $" to {flagValue} in scenario {scenarioUniqueId}");
                ScenarioBoolValueEvent.Trigger(scenarioUniqueId, flagId, flagValue);
                _wasTriggered = true;
            }
        }

        public void SetTriggerableOnEnter(bool isTriggerable)
        {
            setNotTriggerableOnEnter = !isTriggerable;
            _wasTriggered = false;
        }

        public void SetTriggerableOnExit(bool isTriggerable)
        {
            setNotTriggerableOnExit = !isTriggerable;
        }

        void OnTriggerEnter(UnityEngine.Collider other)
        {
            // if (triggerType != ColliderObjectiveTrigger.TriggerType.OnEnter &&
            //     triggerType != ColliderObjectiveTrigger.TriggerType.Both) return;


            if (!other.CompareTag("FirstPersonPlayer"))
                return;


            if (setNotTriggerableOnEnter)
                return;

            if (_wasTriggered) return;


            if (!string.IsNullOrEmpty(scenarioUniqueId))
                Execute();
        }

        void OnTriggerExit(UnityEngine.Collider other)
        {
            if (!other.CompareTag("FirstPersonPlayer"))
                return;


            if (setNotTriggerableOnExit)
                return;

            if (_wasTriggered) return;

            if (string.IsNullOrEmpty(scenarioUniqueId))
                Execute();
        }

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
    }
}
