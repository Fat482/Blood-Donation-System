using DuyBranch.Models;
using DuyBranch.Services.Interfaces;
using System.Net.Http.Headers;

namespace DuyBranch.Services.Implementations
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        public GeocodingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(double? lat, double? lng)> GetCoordinatesAsync(string address)
        {
            var url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.Add(new ProductInfoHeaderValue("DuyBranchApp", "1.0"));
            var response = await _httpClient.SendAsync(request);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadFromJsonAsync<List<NominatimResponse>>();
                if(json?.Any() == true)
                {
                    var result = json.First();
                    return (double.Parse(result.Lat), double.Parse(result.Lon));
                }
            }
            return (null, null);
        }
    }
}
