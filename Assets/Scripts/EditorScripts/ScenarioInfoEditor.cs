using System;
using System.Collections.Generic;
using System.Linq;
using FirstPersonPlayer.ScriptableObjects.Scenario;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EditorScripts
{
    [Serializable]
    public class ScenarioInfoEditor
    {
        [Header("Scenario Binding")] [ValueDropdown(nameof(GetScenarioIds))]
        public string scenarioUniqueId;

        [ValueDropdown(nameof(GetBooleanFlagIds))]
        public string flagId;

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
