using CommunityToolkit.Maui.Core;

namespace MauiTouchBehavior;

public partial class Item2View : ContentView
{
    public Item2View()
    {
        BindingContext = this;

        InitializeComponent();
    }

    private async void TouchBehavior_TouchGestureCompleted(object sender, TouchGestureCompletedEventArgs e)
        => await Shell.Current.GoToAsync(nameof(SecondaryPage));
}