using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using NativeUI.Internal;

namespace NativeUI
{
    public interface IListItem
    {
        string CurrentItem();
    }

    /// <summary>An item to choose one of several values with left and right.</summary>
    public class UIMenuListItem : UIMenuItem, IListItem
    {
        private List<object> _items;
        private int _index;

        /// <summary>Called when the player changes the value.</summary>
        public event ItemListEvent OnListChanged;

        public UIMenuListItem(string text, List<object> items, int index) : this(text, items, index, "") { }

        public UIMenuListItem(string text, List<object> items, int index, string description) : base(text, description)
        {
            _items = items ?? new List<object>();
            Index = index;
        }

        public UIMenuListItem(string text, IEnumerable<string> items, int index = 0, string description = "")
            : this(text, items?.Cast<object>().ToList(), index, description) { }

        public List<object> Items
        {
            get => _items;
            set
            {
                _items = value ?? new List<object>();
                Index = 0;
            }
        }

        /// <summary>Chosen position. Going past one end continues at the other.</summary>
        public int Index
        {
            get => _items.Count == 0 ? 0 : Math.Min(_index, _items.Count - 1);
            set => _index = _items.Count == 0 ? 0 : (value % _items.Count + _items.Count) % _items.Count;
        }

        /// <summary>The chosen value, or null if the list is empty.</summary>
        public object SelectedValue => _items.Count == 0 ? null : _items[Index];

        public string CurrentItem() => SelectedValue?.ToString() ?? "";
        public virtual int ItemToIndex(object item) => _items.IndexOf(item);
        public virtual object IndexToItem(int index) => _items[index];

        internal override bool HasArrows => _items.Count > 1;

        internal override bool Move(UIMenu menu, int direction)
        {
            if (_items.Count < 2)
                return false;
            Index += direction;
            menu.RaiseListChange(this, Index);
            OnListChanged?.Invoke(this, Index);
            return true;
        }

        internal override float DrawValue(Area a, float right, float left) => DrawArrowText(this, CurrentItem(), a, right, left, CurrentTextColor);

        internal static float DrawArrowText(UIMenuItem item, string value, Area a, float right, float left, Color color)
        {
            if (!item.Selected || !item.HasArrows)
                return item.DrawRightText(value, a, right, left);
            IBackend g = Backend.Current;
            g.Sprite("commonmenu", "arrowright", right - 26f, a.Y + 4f, 30f, 30f, 0f, color);
            float start = item.DrawRightText(value, a, right - 26f, left + 26f);
            g.Sprite("commonmenu", "arrowleft", start - 30f, a.Y + 4f, 30f, 30f, 0f, color);
            return start - 26f;
        }
    }

    /// <summary>A list whose values are calculated by the mod while the player moves.</summary>
    public class UIMenuDynamicListItem : UIMenuItem, IListItem
    {
        public enum ChangeDirection { Left, Right }

        public delegate string DynamicListItemChangeCallback(UIMenuDynamicListItem sender, ChangeDirection direction);

        public string CurrentListItem { get; set; }
        public DynamicListItemChangeCallback Callback { get; set; }

        public UIMenuDynamicListItem(string text, string startingItem, DynamicListItemChangeCallback changeCallback)
            : this(text, "", startingItem, changeCallback) { }

        public UIMenuDynamicListItem(string text, string description, string startingItem, DynamicListItemChangeCallback changeCallback) : base(text, description)
        {
            CurrentListItem = startingItem;
            Callback = changeCallback;
        }

        public string CurrentItem() => CurrentListItem;
        internal override bool HasArrows => true;

        internal override bool Move(UIMenu menu, int direction)
        {
            if (Callback == null)
                return false;
            CurrentListItem = Callback(this, direction < 0 ? ChangeDirection.Left : ChangeDirection.Right);
            return true;
        }

        internal override float DrawValue(Area a, float right, float left) => UIMenuListItem.DrawArrowText(this, CurrentListItem, a, right, left, CurrentTextColor);
    }
}
