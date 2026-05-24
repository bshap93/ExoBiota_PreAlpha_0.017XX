using System;
using System.Collections.Generic;
using System.Linq;
using FirstPersonPlayer.ScriptableObjects.Scenario;
using Helpers.Events.Progression;
using Helpers.Events.Progression.Scenario;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EditorScripts
{


    [Serializable]
    public struct AffectingScenarioEditor
    {
        [ValueDropdown(nameof(GetScenarioIds))]
        [OnValueChanged(nameof(ClearDataFields))]
        public string scenarioUniqueId;

        public bool affectsScenarioLifeCycle;
        [ShowIf("affectsScenarioLifeCycle")]
        public ScenarioLifeCycleEventType scenarioLifeCycleEventType;
        
        public bool affectsBoolValue;
        [ShowIf("affectsBoolValue")] 
        [ValueDropdown(nameof(GetBooleanFlagIds))]
        public string booleanFlagID;
        [ShowIf("affectsBoolValue")]
        public bool boolValue;
        
        public bool affectsIntValue;
        [ShowIf("affectsIntValue")]
        [ValueDropdown(nameof(GetIntCounterIds))]
        public string intCounterID;
        [ShowIf("affectsIntValue")]
        public ScenarioIntValueEvent.ScenarioDataEventType scenarioDataEventType;
        [ShowIf("affectsIntValue")] 
        public int valueParameter;
        
        public void Execute()
        {
            if (affectsScenarioLifeCycle)
                ScenarioLifeCycleEvent.Trigger(scenarioLifeCycleEventType, scenarioUniqueId);

            if (affectsBoolValue)
                ScenarioBoolValueEvent.Trigger(scenarioUniqueId, booleanFlagID, boolValue);

            if (affectsIntValue)
                ScenarioIntValueEvent.Trigger(scenarioDataEventType, scenarioUniqueId, intCounterID, valueParameter);
        }
        
        private void ClearDataFields()
        {
            booleanFlagID = string.Empty;
            intCounterID = string.Empty;
        }

        private static IEnumerable<ValueDropdownItem<string>> GetScenarioIds()
        {
#if UNITY_EDITOR
            var scenarios = Resources.LoadAll<ScenarioDefinition>("Scenarios");
            return scenarios.Select(s => new ValueDropdownItem<string>(s.scenarioName, s.scenarioUniqueID));
#else
    return Enumerable.Empty<ValueDropdownItem<string>>();
#endif
        }
        
        private IEnumerable<string> GetBooleanFlagIds()
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(scenarioUniqueId)) return Enumerable.Empty<string>();

            var id = scenarioUniqueId; // local copy avoids 'this' capture
            var scenario = Resources.LoadAll<ScenarioDefinition>("Scenarios")
                .FirstOrDefault(s => s.scenarioUniqueID == id);

            if (scenario == null) return Enumerable.Empty<string>();

            return scenario.booleanFlags.Select(f => f.flagID);
#else
    return Enumerable.Empty<string>();
#endif
        }    
        
        private IEnumerable<string> GetIntCounterIds()
        {
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(scenarioUniqueId)) return Enumerable.Empty<string>();

            var id = scenarioUniqueId;
            var scenario = Resources.LoadAll<ScenarioDefinition>("Scenarios")
                .FirstOrDefault(s => s.scenarioUniqueID == id);

            if (scenario == null) return Enumerable.Empty<string>();

            return scenario.intCounters.Select(c => c.counterID);
#else
    return Enumerable.Empty<string>();
#endif
        }
    }
}
