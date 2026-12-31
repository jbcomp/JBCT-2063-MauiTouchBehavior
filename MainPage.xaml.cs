using CommunityToolkit.Maui.Core;

namespace MauiTouchBehavior;

public partial class MainPage : MyTabbedPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void TouchBehavior_TouchGestureCompleted(object sender, TouchGestureCompletedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SecondaryPage));
    }
}
