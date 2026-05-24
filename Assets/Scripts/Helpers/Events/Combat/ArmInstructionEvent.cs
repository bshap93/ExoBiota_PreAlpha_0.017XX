using MoreMountains.Tools;

namespace Helpers.Events.Combat
{
    public struct ArmInstructionEvent
    {
        public enum ArmObj
        {
            LeftArm,
            RightArm
        }

        public enum ArmInstruction
        {
            LowerArm,
            RaiseArm
        }

        static ArmInstructionEvent _e;

        public ArmObj Arm;
        public ArmInstruction Instruction;
        public bool ShouldAnimate;

        public static void Trigger(ArmObj armObj, ArmInstruction instruction, bool shouldAnimate)
        {
            _e.Arm = armObj;
            _e.Instruction = instruction;
            _e.ShouldAnimate = shouldAnimate;
            MMEventManager.TriggerEvent(_e);
        }
    }
}
