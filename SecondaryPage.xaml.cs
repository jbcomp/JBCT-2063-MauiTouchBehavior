namespace MauiTouchBehavior;

public partial class SecondaryPage : ContentPage
{
    public SecondaryPage() => InitializeComponent();

    private async void Button_Clicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
