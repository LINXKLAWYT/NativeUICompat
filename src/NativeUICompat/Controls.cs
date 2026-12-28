using System.Linq;
using GTA;
using GTA.Native;

namespace NativeUI
{
    /// <summary>Tools to handle the game controls.</summary>
    public static class Controls
    {
        private static readonly Control[] Keyboard =
        {
            Control.FrontendAccept, Control.FrontendAxisX, Control.FrontendAxisY, Control.FrontendDown, Control.FrontendUp,
            Control.FrontendLeft, Control.FrontendRight, Control.FrontendCancel, Control.FrontendSelect,
            Control.CursorScrollDown, Control.CursorScrollUp, Control.CursorX, Control.CursorY,
            Control.MoveUpDown, Control.MoveLeftRight, Control.Sprint, Control.Jump, Control.Enter,
            Control.LookUpDown, Control.LookLeftRight,
            Control.VehicleExit, Control.VehicleAccelerate, Control.VehicleBrake, Control.VehicleMoveLeftRight, Control.VehicleHandbrake,
            Control.VehicleFlyThrottleUp, Control.VehicleFlyThrottleDown, Control.VehicleFlyYawLeft, Control.VehicleFlyYawRight,
            Control.VehicleFlyRollLeftRight, Control.VehicleFlyPitchUpDown, Control.FlyLeftRight, Control.FlyUpDown,
        };
        private static readonly Control[] Gamepad = Keyboard.Concat(new[] { Control.Aim, Control.Attack }).ToArray();

        /// <summary>
        /// Call it every frame. False disables every control except moving, driving, looking and the menu ones.
        /// </summary>
        public static void Toggle(bool toggle)
        {
            if (toggle)
            {
                Function.Call(Hash.ENABLE_ALL_CONTROL_ACTIONS, 0);
                return;
            }
            Function.Call(Hash.DISABLE_ALL_CONTROL_ACTIONS, 0);
            foreach (Control control in Internal.Backend.Current.UsingGamepad ? Gamepad : Keyboard)
                Function.Call(Hash.ENABLE_CONTROL_ACTION, 0, (int)control, true);
            BlockPhone();
        }

        /// <summary>
        /// The phone reads its keys from the frontend group (2), not from the player one: without this,
        /// choosing an item during a call would also answer it.
        /// </summary>
        internal static void BlockPhone()
        {
            Function.Call(Hash.DISABLE_CONTROL_ACTION, 0, (int)Control.Phone, true);
            for (int control = (int)Control.Phone; control <= (int)Control.PhoneScrollBackward; control = control == (int)Control.Phone ? (int)Control.PhoneUp : control + 1)
                Function.Call(Hash.DISABLE_CONTROL_ACTION, 2, control, true);
        }
    }
}
