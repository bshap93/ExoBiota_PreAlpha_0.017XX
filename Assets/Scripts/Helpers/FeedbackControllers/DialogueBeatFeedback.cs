using System;
using System.Collections.Generic;
using Helpers.Events.Dialog;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

namespace Helpers.FeedbackControllers
{
    public class DialogueBeatFeedback : MonoBehaviour, MMEventListener<DialogueBeatFeedbackEvent>
    {
        [Serializable]
        public struct FeedbackEntry
        {
            public string key;
            public MMFeedbacks feedback;
        }

        [SerializeField] List<FeedbackEntry> feedbackEntries = new();
        Dictionary<string, MMFeedbacks> _feedbacks;

        void Awake()
        {
            _feedbacks = new Dictionary<string, MMFeedbacks>();
            foreach (var entry in feedbackEntries)
                if (!string.IsNullOrEmpty(entry.key) && entry.feedback != null)
                    _feedbacks[entry.key] = entry.feedback;
        }

        public void OnMMEvent(DialogueBeatFeedbackEvent eventType)
        {
            // Optional: filter by a unique ID on this component if you
            // have multiple DialogueBeatFeedback instances in the scene.
            if (!_feedbacks.TryGetValue(eventType.DialogueBeatUniqueID, out var player))
            {
                Debug.LogWarning($"No feedback registered for key '{eventType.DialogueBeatUniqueID}'");
                return;
            }

            switch (eventType.EventType)
            {
                case DialogueBeatFeedbackEventType.PlayFeedback:
                    player.PlayFeedbacks();
                    break;
                case DialogueBeatFeedbackEventType.StopFeedback:
                    player.StopFeedbacks();
                    break;
            }
        }

        void OnEnable()
        {
            this.MMEventStartListening<DialogueBeatFeedbackEvent>();
        }

        void OnDisable()
        {
            this.MMEventStopListening<DialogueBeatFeedbackEvent>();
        }
    }
}
