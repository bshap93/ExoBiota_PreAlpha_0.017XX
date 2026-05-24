using UnityEngine;
using Yarn.Unity.Attributes;

namespace FirstPersonPlayer.Combat.Player.ScriptableObjects
{
    [CreateAssetMenu(
        fileName = "PlayerToolAttackProfile",
        menuName = "Scriptable Objects/Character/First Person Player/Player Tool Attack Profile",
        order = 0)]
    public class PlayerToolAttackProfile : ScriptableObject
    {
        public PlayerAttack basicAttack;
        public PlayerAttack heavyAttack;
        public bool hasStunAttacks;
        [ShowIf("hasStunAttacks")]
        public PlayerAttack basicStunAttack;
        [ShowIf("hasStunAttacks")]
        public PlayerAttack heavyStunAttack;
        public bool hasPowerMove;
        [ShowIf("hasPowerMove")] public PlayerAttack powerMoveAttack;
        public float dexterityReductionFactor = 0.05f;
        public float agilityReductionFactor = 0.05f;
    }
}
