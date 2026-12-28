using GTA;
using NativeUI.Internal;

namespace NativeUI
{
    /// <summary>One of the hints shown at the bottom right of the screen.</summary>
    public class InstructionalButton
    {
        private readonly string _key;
        private readonly Control _control;

        public string Text { get; set; }
        public UIMenuItem ItemBind { get; private set; }

        /// <summary>Shows the key or gamepad button that the player has for that control.</summary>
        public InstructionalButton(Control control, string text)
        {
            _control = control;
            Text = text;
        }

        /// <summary>Shows a fixed key, such as "I" or "F5".</summary>
        public InstructionalButton(string keystring, string text)
        {
            _key = keystring;
            Text = text;
        }

        /// <summary>Show the hint only while that item is selected.</summary>
        public void BindToItem(UIMenuItem item) => ItemBind = item;

        public string GetButtonId() => _key == null ? Backend.Current.ButtonIcon(_control) : "t_" + _key;
    }
}
