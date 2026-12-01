using System.Text;
using System.Text.Json;

namespace msg_MAUI2;

public partial class MSG_Login : ContentPage
{
    private readonly HttpClient _httpClient;

    public MSG_Login(HttpClient httpClient)
    {
        InitializeComponent();
        _httpClient = httpClient;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            MessageLabel.Text = "Please fill in all fields.";
            MessageLabel.TextColor = Colors.Red;
            return;
        }

        MessageLabel.Text = "Connecting...";
        MessageLabel.TextColor = Colors.White;

        var loginData = new
        {
            email = UsernameEntry.Text,
            password = PasswordEntry.Text
        };

        var json = JsonSerializer.Serialize(loginData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _httpClient.PostAsync("Login.php", content);
            var responseString = await response.Content.ReadAsStringAsync();
            
            using JsonDocument doc = JsonDocument.Parse(responseString);
            bool success = doc.RootElement.GetProperty("success").GetBoolean();

            if (success)
            {
                JsonElement player = doc.RootElement.GetProperty("player");
                string firstName = player.GetProperty("first_name").GetString() ?? "Player";
                
                MessageLabel.Text = $"Welcome back, {firstName}!";
                MessageLabel.TextColor = Colors.LightGreen;

                await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                string errorMsg = doc.RootElement.GetProperty("message").GetString() ?? "Login failed.";
                MessageLabel.Text = errorMsg;
                MessageLabel.TextColor = Colors.Red;
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Error connecting to server.";
            MessageLabel.TextColor = Colors.Red;
        }
    }
}
