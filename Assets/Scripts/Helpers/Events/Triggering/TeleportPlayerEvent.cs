using MoreMountains.Tools;
using UnityEngine;

namespace Helpers.Events.Triggering
{
    public struct TeleportPlayerEvent
    {
        static TeleportPlayerEvent _e;
        
        public Transform PlayerTransform;

        public static void Trigger(Transform playerTransform)
        {
            _e.PlayerTransform = playerTransform;
            MMEventManager.TriggerEvent(_e);        
        }
        

    }
}
