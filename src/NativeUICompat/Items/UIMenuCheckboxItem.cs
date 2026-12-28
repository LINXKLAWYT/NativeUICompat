using System.Drawing;
using NativeUI.Internal;

namespace NativeUI
{
    /// <summary>An item that can be ticked.</summary>
    public class UIMenuCheckboxItem : UIMenuItem
    {
        /// <summary>Called when the player changes it.</summary>
        public event ItemCheckboxEvent CheckboxEvent;

        public bool Checked { get; set; }

        public UIMenuCheckboxItem(string text, bool check) : this(text, check, "") { }
        public UIMenuCheckboxItem(string text, bool check, string description) : base(text, description) => Checked = check;

        public void CheckboxEventTrigger() => CheckboxEvent?.Invoke(this, Checked);

        internal override float DrawValue(Area a, float right, float left)
        {
            string name = (Checked ? "shop_box_tick" : "shop_box_blank") + (Selected ? "b" : "");
            Backend.Current.Sprite("commonmenu", name, right - 42f, a.Y - 6f, 50f, 50f, 0f, Enabled ? Color.White : DisabledColor);
            return right - 38f;
        }
    }
}
