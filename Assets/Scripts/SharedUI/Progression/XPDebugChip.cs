using System.Collections;
using DG.Tweening;
using Helpers.Events.Combat;
using Helpers.Events.Progression;
using Inventory;
using Manager.ProgressionMangers;
using MoreMountains.InventoryEngine;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;

namespace SharedUI.Progression
{
    public class XPDebugChip : MonoBehaviour, MMEventListener<MMInventoryEvent>,
        MMEventListener<ProgressionUpdateListenerNotifier>
    {
        [Header("Main Canvas Group")] [SerializeField]
        CanvasGroup debugCanvasGroup;
        [Header("Debug")] [SerializeField] CanvasGroup debugChipsCanvasGroup;
        [SerializeField] TMP_Text totalXPText;
        [SerializeField] TMP_Text currentLevelText;
        [SerializeField] TMP_Text unusedAttributePointsText;
        [SerializeField] TMP_Text coresNumberText;

        public float showDuration = 4f;
        public float fadeInDuration = 0.5f;
        public float fadeOutDuration = 0.5f;
        
        [Header("References")] [SerializeField]
        LevelingManager levelingManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            debugChipsCanvasGroup.alpha = 0;

            if (levelingManager != null)
            {
                totalXPText.text = levelingManager.CurrentTotalXP.ToString();
                currentLevelText.text = levelingManager.CurrentLevel.ToString();
                // unusedUpgradesText.text = levelingManager.UnspentStatUpgrades.ToString();
                unusedAttributePointsText.text = levelingManager.UnspentAttributePoints.ToString();
                coresNumberText.text = levelingManager.CurentNumberOfCores().ToString();
                StartCoroutine(ShowForDuration());
            }
        }

        void OnEnable()
        {
            this.MMEventStartListening<MMInventoryEvent>();
            this.MMEventStartListening<ProgressionUpdateListenerNotifier>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<MMInventoryEvent>();
            this.MMEventStopListening<ProgressionUpdateListenerNotifier>();
        }


        public void OnMMEvent(MMInventoryEvent eventType)
        {
            if (eventType.TargetInventoryName != GlobalInventoryManager.OuterCoresInventoryName) return;
            if (eventType.InventoryEventType == MMInventoryEventType.ContentChanged)
            {
                coresNumberText.text = levelingManager.CurentNumberOfCores().ToString();
                StartCoroutine(ShowForDuration());
            }
        }
        public void OnMMEvent(ProgressionUpdateListenerNotifier eventType)
        {
            // for debug
            totalXPText.text = eventType.CurrentTotalXP.ToString();
            currentLevelText.text = eventType.CurrentLevel.ToString();
            // unusedUpgradesText.text = eventType.CurrentUpgradesUnused.ToString();
            unusedAttributePointsText.text = eventType.CurrentAttributePointsUnused.ToString();
            StartCoroutine(ShowForDuration());
        }

        IEnumerator ShowForDuration()
        {
            debugChipsCanvasGroup.DOFade(1f,  fadeInDuration);
            yield return new WaitForSeconds(showDuration);
            
            debugChipsCanvasGroup.DOFade(0f, fadeOutDuration);
            
            
        }

    }
}
