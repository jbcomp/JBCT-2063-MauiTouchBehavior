namespace MauiTouchBehavior;

[ContentProperty("Content")]
public partial class MyTab : BindableObject
{
    public View? Content { get; set; }

    public DataTemplate GetDataTemplate() => new(() => Content);
}
