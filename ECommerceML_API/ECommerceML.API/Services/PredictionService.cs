
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace ECommerceML.API.Services
{
    public class PredictionService
    {
        private readonly HttpClient _httpClient;

        public PredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
           
        }

        public async Task<PredictionResponse?> PredictAsync(
            PredictionRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/predict", request);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<PredictionResponse>();
        }
    }

    public class PredictionRequest
    {
        [JsonPropertyName("administrative")]
        public int Administrative { get; set; }

        [JsonPropertyName("administrativeduration")]
        public double AdministrativeDuration { get; set; }

        [JsonPropertyName("informational")]
        public int Informational { get; set; }

        [JsonPropertyName("informationalduration")]
        public double InformationalDuration { get; set; }

        [JsonPropertyName("productrelated")]
        public int ProductRelated { get; set; }

        [JsonPropertyName("productrelatedduration")]
        public double ProductRelatedDuration { get; set; }

        [JsonPropertyName("bouncerates")]
        public double BounceRates { get; set; }

        [JsonPropertyName("exitrates")]
        public double ExitRates { get; set; }

        [JsonPropertyName("pagevalues")]
        public double PageValues { get; set; }

        [JsonPropertyName("specialday")]
        public double SpecialDay { get; set; }

        [JsonPropertyName("month")]
        public string Month { get; set; } = "";

        [JsonPropertyName("operatingsystems")]
        public int OperatingSystems { get; set; }

        [JsonPropertyName("browser")]
        public int Browser { get; set; }

        [JsonPropertyName("region")]
        public int Region { get; set; }

        [JsonPropertyName("traffictype")]
        public int TrafficType { get; set; }

        [JsonPropertyName("visitortype")]
        public string VisitorType { get; set; } = "";

        [JsonPropertyName("weekend")]
        public bool Weekend { get; set; }
    }

    public class PredictionResponse
    {
        [JsonPropertyName("prediction")]
        public bool Prediction { get; set; }

        [JsonPropertyName("result")]
        public string Result { get; set; } = "";

        [JsonPropertyName("purchase_probability")]
        public double PurchaseProbability { get; set; }
    }
}
