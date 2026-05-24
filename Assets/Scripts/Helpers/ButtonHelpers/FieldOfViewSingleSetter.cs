using System.Globalization;
using Manager.Settings;
using TMPro;
using UnityEngine;

namespace Helpers.ButtonHelpers
{
    public class FieldOfViewSingleSetter : MonoBehaviour
    {
        public TMP_Text textToSet;
        [SerializeField] GlobalSettingsManager globalSettings;

        void Start()
        {
            textToSet = textToSet.GetComponent<TMP_Text>();

            textToSet.text = globalSettings.FieldOfView.ToString(CultureInfo.CurrentCulture);
        }


        public void SetText(float value)
        {
            textToSet.text = value.ToString(CultureInfo.CurrentCulture);
        }
    }
}
