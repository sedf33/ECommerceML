namespace ECommerceML.API.Models
{
    public class Prediction
    {
        public int Id { get; set; }

        public int SessionId { get; set; }

        public bool PredictionResult { get; set; }

        public double Probability { get; set; }

        public string ModelName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public OnlineShopperSession? Session { get; set; }
    }
}