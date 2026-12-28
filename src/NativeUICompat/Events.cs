namespace NativeUI
{
    public delegate void IndexChangedEvent(UIMenu sender, int newIndex);
    public delegate void ListChangedEvent(UIMenu sender, UIMenuListItem listItem, int newIndex);
    public delegate void SliderChangedEvent(UIMenu sender, UIMenuSliderItem listItem, int newIndex);
    public delegate void CheckboxChangeEvent(UIMenu sender, UIMenuCheckboxItem checkboxItem, bool Checked);
    public delegate void ItemSelectEvent(UIMenu sender, UIMenuItem selectedItem, int index);
    public delegate void MenuOpenEvent(UIMenu sender);
    public delegate void MenuCloseEvent(UIMenu sender);
    public delegate void MenuChangeEvent(UIMenu oldMenu, UIMenu newMenu, bool forward);

    public delegate void ItemActivatedEvent(UIMenu sender, UIMenuItem selectedItem);
    public delegate void ItemCheckboxEvent(UIMenuCheckboxItem sender, bool Checked);
    public delegate void ItemListEvent(UIMenuListItem sender, int newIndex);
    public delegate void ItemSliderEvent(UIMenuSliderItem sender, int newIndex);
}
