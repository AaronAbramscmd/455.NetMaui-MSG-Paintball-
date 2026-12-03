
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text.Json;

namespace MSG_Paintball;

public partial class MSG_Prices : ContentPage
{
    private static readonly HttpClient client = new HttpClient();

    private const string ApiUrl =
        "http://10.0.2.2/MSGPaintball/MSG/api/prices.php";

    private ObservableCollection<PriceItem> prices =
        new ObservableCollection<PriceItem>();

    public MSG_Prices()
    {
        InitializeComponent();

        PricesCollection.ItemsSource = prices;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadPrices();
    }

    private async Task LoadPrices()
    {
        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        MessageLabel.Text = "";

        try
        {
            HttpResponseMessage response =
                await client.GetAsync(ApiUrl);

            response.EnsureSuccessStatusCode();

            string result =
                await response.Content.ReadAsStringAsync();

            using JsonDocument document =
                JsonDocument.Parse(result);

            JsonElement root = document.RootElement;

            bool success =
                root.GetProperty("success").GetBoolean();

            if (success)
            {
                prices.Clear();

                JsonElement priceList =
                    root.GetProperty("prices");

                foreach (JsonElement item in priceList.EnumerateArray())
                {
                    prices.Add(new PriceItem
                    {
                        Category = item.GetProperty("category").GetString() ?? "",
                        Name = item.GetProperty("name").GetString() ?? "",
                        Description = item.GetProperty("description").GetString() ?? "",
                        Price = item.GetProperty("price").GetString() ?? ""
                    });
                }

                if (prices.Count == 0)
                {
                    MessageLabel.Text = "No prices are currently available.";
                }
            }
            else
            {
                MessageLabel.Text = "Unable to load prices.";
            }
        }
        catch (HttpRequestException)
        {
            MessageLabel.Text =
                "Cannot connect to the PHP server. Check XAMPP.";
        }
        catch (JsonException)
        {
            MessageLabel.Text =
                "The PHP server returned invalid price information.";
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

    private async void RefreshPrices_Clicked(
        object sender, EventArgs e)
    {
        await LoadPrices();
    }

    private async void Back_Clicked(
        object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

public class PriceItem
{
    public string Category { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Price { get; set; } = "";
}
