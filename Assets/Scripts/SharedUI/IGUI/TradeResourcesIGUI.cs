using System.Globalization;
using Helpers.Events;
using Manager;
using Manager.Global;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SharedUI.IGUI
{
    public class TradeResourcesIGUI : MonoBehaviour, MMEventListener<MyUIEvent>
    {
        
        
        [Header("References")] [SerializeField]
        PlayerCurrencyManager playerCurrencyManager;


        [Header("UI elements")] [SerializeField]
        TMP_Text primaryCurrencyAmountText;
        [SerializeField] TMP_Text resourceAmtText;
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        void OnEnable()
        {
            this.MMEventStartListening();
            SetValues();
        }

        void OnDisable()
        {
            this.MMEventStopListening();
        }

        void SetValues()
        {
            if (playerCurrencyManager == null) return;

            primaryCurrencyAmountText.text =
                playerCurrencyManager.PlayerPrimaryCurrencyAmount.ToString(CultureInfo.InvariantCulture);


            resourceAmtText.text =
                playerCurrencyManager.PlayerSecondaryCurrencyAmount.ToString(CultureInfo.InvariantCulture);

        }
        public void OnMMEvent(MyUIEvent eventType)
        {
            if (eventType.uiType == UIType.InGameUI || eventType.uiType == UIType.ModalBoxChoice) 
                SetValues();
        }
    }
}
