using UnityEngine;

namespace FirstPersonPlayer.ScriptableObjects.Hoverables
{
    [CreateAssetMenu(fileName = "ObservableDefinition", menuName = "Scriptable Objects/Items/ObservableDefinition")]
    public class ObservableDefinition : ScriptableObject
    {
        public Sprite Icon;
        public string Name;
        public string Description;
        public float InteractionDistance;
    }
}
