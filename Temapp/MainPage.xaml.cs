using System.Net.Http.Json;

namespace Temapp
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _httpClient;

        public MainPage()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        private async void SendBtn_Clicked(object sender, EventArgs e)
        {
            try
            {
                // Tomar los valores de la UI
                var device = DevicesPicker.SelectedItem?.ToString();
                var temp = TempEntry.Text;
                var hum = HumEntry.Text;

                if (string.IsNullOrWhiteSpace(device) || string.IsNullOrWhiteSpace(temp) || string.IsNullOrWhiteSpace(hum))
                {
                    StatusLabel.Text = "⚠️ Completa todos los campos";
                    return;
                }

                var data = new
                {
                    dispositivo = device,
                    temperatura = temp,
                    humedad = hum
                };

                // Llamada a tu API en Render
                var url = "https://qrwsjnqjrlxbowlozusl.supabase.co"; 
                var response = await _httpClient.PostAsJsonAsync(url, data);

                if (response.IsSuccessStatusCode)
                {
                    StatusLabel.Text = "Datos enviados con éxito";
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    StatusLabel.Text = $"Error: {response.StatusCode} - {error}";
                }
            }
            catch (Exception ex)
            {
                StatusLabel.Text = $"Excepción: {ex.Message}";
            }
        }
    }
}
