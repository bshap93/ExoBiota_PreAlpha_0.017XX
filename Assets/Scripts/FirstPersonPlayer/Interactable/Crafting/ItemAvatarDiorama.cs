using UnityEngine;

namespace FirstPersonPlayer.Interactable.Crafting
{
    public class ItemAvatarDiorama : MonoBehaviour
    {
        public Transform root;

        public void Initialize(GameObject itemPrefab)
        {
            var itemInstance = Instantiate(itemPrefab, root);
            itemInstance.transform.localPosition = Vector3.zero;
            itemInstance.transform.localRotation = Quaternion.identity;
            itemInstance.transform.localScale = Vector3.one;
        }
    }
}
