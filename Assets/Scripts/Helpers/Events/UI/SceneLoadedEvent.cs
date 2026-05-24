namespace Helpers.Events.UI
{
    public struct SceneLoadedEvent
    {
        static SceneLoadedEvent _e;
        public string SceneName;

        public static void Trigger(string sceneName)
        {
            _e.SceneName = sceneName;
            MoreMountains.Tools.MMEventManager.TriggerEvent(_e);
        }
    }
}
