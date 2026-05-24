using FirstPersonPlayer.Tools.ItemObjectTypes.ToolHelper;
using FirstPersonPlayer.Tools.ItemObjectTypes.Tools;
using UnityEngine;

namespace FirstPersonPlayer.Interactable.Crafting
{
    [CreateAssetMenu(
        fileName = "ToolUpgrade",
        menuName = "Scriptable Objects/Crafting/Tool Upgrade",
        order = 0)]
    public class ToolUpgrade : ScriptableObject
    {
        public BaseTool baseToolToUpgrade;
        public float scrapCost;
        public WeaponUpgrade weaponUpgradeItem;
        public BaseTool upgradedToolProduced;
    }
}
