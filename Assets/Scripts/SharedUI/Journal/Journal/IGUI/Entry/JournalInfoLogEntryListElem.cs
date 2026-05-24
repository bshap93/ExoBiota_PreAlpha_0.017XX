using System;
using JournalData.JournalEntries;
using LevelConstruct.Interactable.ItemInteractables;
using Michsky.MUIP;
using SharedUI.BaseElement;
using TMPro;
using UnityEngine;

namespace SharedUI.Journal.Journal.IGUI.Entry
{
    public class JournalInfoLogEntryListElem : SelectionListElementNavigable<JournalInfoLogEntry>
    {
        public TMP_Text entryNameText;
        public TMP_Text authorNameText;
        public ButtonManager openLogButton;
        public override void Select()
        {
            // N/A for now
        }
        public override void Deselect()
        {
            // N/A
        }
        public override void Initialize(JournalInfoLogEntry data)
        {
            ObjectData = data;
            entryNameText.text = data.infoLogContent.title;
            authorNameText.text = $"By {data.infoLogContent.author}";
            openLogButton.onClick.AddListener(() => { InfoLogTablet.Trigger(data.infoLogContent); });
        }
    }
}
