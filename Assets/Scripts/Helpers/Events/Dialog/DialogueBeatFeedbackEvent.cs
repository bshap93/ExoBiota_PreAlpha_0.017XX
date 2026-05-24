using Helpers.FeedbackControllers;
using MoreMountains.Tools;

namespace Helpers.Events.Dialog
{

    public enum DialogueBeatFeedbackEventType
    {
        PlayFeedback,
        StopFeedback,
    }
    public struct DialogueBeatFeedbackEvent
    {
        
        static DialogueBeatFeedbackEvent _e;
        
        public string DialogueBeatUniqueID;
        public DialogueBeatFeedbackEventType EventType;

        public static void Trigger(string uniqueId, DialogueBeatFeedbackEventType eventType)
        {
            _e.EventType = eventType;
            _e.DialogueBeatUniqueID = uniqueId;
            
            MMEventManager.TriggerEvent(_e);
            
        }
    }
}
