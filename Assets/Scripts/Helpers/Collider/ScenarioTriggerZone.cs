using EditorScripts;
using UnityEngine;

namespace Helpers.Collider
{
    public class ScenarioTriggerZone : MonoBehaviour
    {
        [SerializeField] AffectingScenarioEditor scenarioEffect;
        [SerializeField] bool oneShot = true;

        bool _triggered = false;
        void OnTriggerEnter(UnityEngine.Collider other)
        {
            if (_triggered && oneShot) return;
            if (!other.CompareTag("FirstPersonPlayer")) return;

            _triggered = true;
            scenarioEffect.Execute();
        }
    }
}
