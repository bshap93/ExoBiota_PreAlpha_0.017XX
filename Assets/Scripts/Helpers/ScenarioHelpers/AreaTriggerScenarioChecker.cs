using System;
using Animancer;
using Helpers.Events;
using Helpers.ScenarioHelpers.Info;
using Manager.StateManager;
using MoreMountains.Tools;
using UnityEngine;

namespace Helpers.ScenarioHelpers
{
    /// <summary>
    /// Currently checks only Bool values from inside scenarios.
    /// Add int counters and other types as neeeded.
    /// </summary>
    public class AreaTriggerScenarioChecker : MonoBehaviour, MMEventListener<LoadedManagerEvent>
    {
        bool _triggered;
        bool _managerLoaded;
        ScenarioBoolInfo _info;

        public ScenarioBoolInfoEditor scenarioBoolInfoEditor;

        public UnityEvent onEnterIfTrue;
        public UnityEvent onEnterIfFalse;

        ScenarioManager _scenarioManager;
        
        

        void Awake()
        {
            _info = scenarioBoolInfoEditor.GetScenarioBoolInfo();
        }

        void OnTriggerEnter(UnityEngine.Collider other)
        {
            if (other.CompareTag("FirstPersonPlayer"))
            {
                _triggered = true;
                if (_scenarioManager != null && _managerLoaded) InvokeTriggers();
            }
        }
        void InvokeTriggers()
        {
            if (_scenarioManager == null) return;
            var flagVal = _scenarioManager.GetBooleanFlagValue(_info.scenarioId, _info.flagId);
            if (flagVal) onEnterIfTrue.Invoke();
            else onEnterIfFalse.Invoke();
        }
        void OnEnable()
        {
            this.MMEventStartListening();
        }

        void OnDisable()
        {
            this.MMEventStopListening();
        }
        public void OnMMEvent(LoadedManagerEvent eventType)
        {
            if (eventType.ManagerType == ManagerType.All)
            {
                _scenarioManager = ScenarioManager.Instance;
                _managerLoaded = true;
                if (_triggered) InvokeTriggers();
            }
        }
    }
}
