using System;
using System.Collections.Generic;
using System.Linq;
using FirstPersonPlayer.ScriptableObjects.Scenario;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace Helpers.ScenarioHelpers.Info
{
    [Serializable]
    public class ScenarioBoolInfoEditor
    {
        [FormerlySerializedAs("ScenarioUniqueId")] [Header("Scenario Binding")] [ValueDropdown(nameof(GetScenarioIds))]
        public string scenarioUniqueIdEd;

        [FormerlySerializedAs("flagId_ed")] [FormerlySerializedAs("flagId")] [ValueDropdown(nameof(GetBooleanFlagIds))]
        public string flagIdEd;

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
            if (string.IsNullOrEmpty(scenarioUniqueIdEd))
                return Enumerable.Empty<string>();

            var scenario = Resources.LoadAll<ScenarioDefinition>("Scenarios")
                .FirstOrDefault(s => s.scenarioUniqueID == scenarioUniqueIdEd);

            return scenario == null
                ? Enumerable.Empty<string>()
                : scenario.booleanFlags.Select(f => f.flagID);
#else
        return Enumerable.Empty<string>();
#endif
        }
        public ScenarioBoolInfo GetScenarioBoolInfo()
        {
            return new ScenarioBoolInfo
            {
                scenarioId = scenarioUniqueIdEd,
                flagId = flagIdEd
            };
        }
    }
}
