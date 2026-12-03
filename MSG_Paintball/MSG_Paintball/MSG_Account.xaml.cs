
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MSG_Paintball;

public partial class MSG_Account : ContentPage
{
    private static readonly HttpClient client = new HttpClient();

    private const string ApiUrl =
        "http://10.0.2.2/MSGPaintball/MSG/api/account.php";

    private int playerID;

    private ObservableCollection<GameReservation> games =
        new ObservableCollection<GameReservation>();

    public MSG_Account()
    {
        InitializeComponent();

        GamesCollection.ItemsSource = games;

        playerID = Preferences.Get("Player_ID", 0);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadAccount();
    }

    private async Task LoadAccount()
    {
        if (playerID <= 0)
        {
            MessageLabel.Text = "Please log in to view your account.";
            return;
        }

        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;
        MessageLabel.Text = "";

        try
        {
            string url = ApiUrl + "?player_id=" + playerID;

            HttpResponseMessage response = await client.GetAsync(url);

            string result = await response.Content.ReadAsStringAsync();

            using JsonDocument document = JsonDocument.Parse(result);

            JsonElement root = document.RootElement;

            if (!response.IsSuccessStatusCode ||
                !root.GetProperty("success").GetBoolean())
            {
                MessageLabel.Text =
                    root.TryGetProperty("message", out JsonElement error)
                    ? error.GetString() ?? "Unable to load account."
                    : "Unable to load account.";

                return;
            }

            JsonElement player = root.GetProperty("player");

            string firstName =
                player.GetProperty("First_Name").GetString() ?? "";

            string lastName =
                player.GetProperty("Last_Name").GetString() ?? "";

            string email =
                player.GetProperty("Player_Email").GetString() ?? "";

            PlayerNameLabel.Text = firstName + " " + lastName;
            PlayerEmailLabel.Text = email;

            games.Clear();

            JsonElement gameList = root.GetProperty("games");

            foreach (JsonElement item in gameList.EnumerateArray())
            {
                int gameID = item.GetProperty("Game_ID").ValueKind ==
                             JsonValueKind.Number
                    ? item.GetProperty("Game_ID").GetInt32()
                    : int.Parse(item.GetProperty("Game_ID").GetString() ?? "0");

                games.Add(new GameReservation
                {
                    GameID = gameID,
                    GameType = item.GetProperty("Game_Type").ToString(),
                    Date = item.GetProperty("Date").ToString(),
                    Time = item.GetProperty("Time").ToString(),
                    Location = item.GetProperty("Location").ToString()
                });
            }
        }
        catch (HttpRequestException)
        {
            MessageLabel.Text =
                "Cannot connect to the server. Check that XAMPP is running.";
        }
        catch (JsonException)
        {
            MessageLabel.Text =
                "The server returned invalid account information.";
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Error: " + ex.Message;
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void CancelGame_Clicked(
        object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter == null)
        {
            return;
        }

        int gameID = Convert.ToInt32(button.CommandParameter);

        bool answer = await DisplayAlert(
            "Cancel Reservation",
            "Are you sure you want to cancel this game reservation?",
            "Yes",
            "No");

        if (!answer)
        {
            return;
        }

        try
        {
            var cancelData = new
            {
                player_id = playerID,
                game_id = gameID
            };

            string json = JsonSerializer.Serialize(cancelData);

            StringContent content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response =
                await client.PostAsync(ApiUrl, content);

            string result =
                await response.Content.ReadAsStringAsync();

            using JsonDocument document = JsonDocument.Parse(result);

            JsonElement root = document.RootElement;

            bool success =
                root.GetProperty("success").GetBoolean();

            string message =
                root.GetProperty("message").GetString() ?? "";

            await DisplayAlert(
                success ? "Success" : "Unable to Cancel",
                message,
                "OK");

            if (success)
            {
                await LoadAccount();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void Refresh_Clicked(
        object sender, EventArgs e)
    {
        await LoadAccount();
    }

    private async void Back_Clicked(
        object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

public class GameReservation
{
    public int GameID { get; set; }
    public string GameType { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public string Location { get; set; } = "";
}
