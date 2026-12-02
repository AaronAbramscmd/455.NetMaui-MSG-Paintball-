namespace msg_MAUI2;

public partial class GelPartyPage : ContentPage
{
    public GelPartyPage()
    {
        InitializeComponent();
    }

    private async void OnBookClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MSG_Booking");
    }
}
