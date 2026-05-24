using JournalData.JournalEntries;
using SharedUI.BaseElement;
using UnityEngine.UI;

namespace SharedUI.Journal.Journal.IGUI.Entry
{
    public class JournalMapEntryListElem : SelectionListElementNavigable<JournalMapEntry>
    {
        public Image mapImage;
        public override void Select()
        {
            // N/A for now
        }
        public override void Deselect()
        {
            // N/A
        }
        public override void Initialize(JournalMapEntry data)
        {
            ObjectData = data;
            mapImage.sprite = data.mapSprite;
        }
    }
}
