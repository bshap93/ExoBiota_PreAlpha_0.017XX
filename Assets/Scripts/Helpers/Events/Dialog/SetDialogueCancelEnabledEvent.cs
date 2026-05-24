using MoreMountains.Tools;

namespace Helpers.Events.Dialog
{
    public struct SetDialogueCancelEnabledEvent
    {
        static SetDialogueCancelEnabledEvent _e;

        public bool Enabled;

        public static void Trigger(bool enabled)
        {
            _e.Enabled = enabled;
            MMEventManager.TriggerEvent(_e);
        }
    }
}
