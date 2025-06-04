using DuyBranch.Models;
using DuyBranch.Services.Interfaces;

namespace DuyBranch.Services.Implementations
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        public GeocodingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleMaps:ApiKey"];
        }

        public async Task<(double? lat, double? lng)> GetCoordinatesAsync(string address)
        {
            var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(address)}&key={_apiKey}";
            var response = await _httpClient.GetFromJsonAsync<GoogleGeocodingResponse>(url);
            if(response?.Results?.Any() == true)
            {
                var location = response.Results.First().Geometry.Location;
                return (location.Lat, location.Lng);
            }
            return (null, null);
        }
    }
}
