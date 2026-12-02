namespace msg_MAUI2;

public partial class AirsoftPage : ContentPage
{
    public AirsoftPage()
    {
        InitializeComponent();
    }

    private async void OnBookClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MSG_Booking");
    }
}
