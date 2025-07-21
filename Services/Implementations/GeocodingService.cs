using BloodDonationSupportSystem.Models;
using BloodDonationSupportSystem.Services.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BloodDonationSupportSystem.Services.Implementations
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "fa74ff159bb9491d89a0c2828ffc3336";
        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(double? lat, double? lng)> GetCoordinatesAsync(string address)
        {
            var url = $"https://api.opencagedata.com/geocode/v1/json?q={Uri.EscapeDataString(address)}&key={_apiKey}&language=vi&pretty=1&limit=1";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.Add(new ProductInfoHeaderValue("DuyBranchApp", "1.0"));
            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                using var json = await JsonDocument.ParseAsync(stream);
                var results = json.RootElement.GetProperty("results");
                if (results.GetArrayLength() > 0)
                {
                    var geometry = results[0].GetProperty("geometry");
                    double lat = geometry.GetProperty("lat").GetDouble();
                    double lng = geometry.GetProperty("lng").GetDouble();
                    return (lat, lng);
                }
            }
            return (null, null);
        }
    }
}
