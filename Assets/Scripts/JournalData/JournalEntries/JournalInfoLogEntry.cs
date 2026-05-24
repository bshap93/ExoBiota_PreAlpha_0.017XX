using Helpers.ScriptableObjects;
using UnityEngine;

namespace JournalData.JournalEntries
{
    [CreateAssetMenu(fileName = "JournalInfoLogEntry", menuName = "Scriptable Objects/Journal/JournalInfoLogEntry")]
    public class JournalInfoLogEntry : JournalEntry
    {
        public InfoLogContent infoLogContent;
    }
}
