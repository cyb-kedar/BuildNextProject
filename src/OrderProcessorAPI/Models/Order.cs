using Newtonsoft.Json;

namespace OrderProcessorAPI.Models
{
    /// <summary>
    /// Transient order record DTO. Serialized contract is exactly
    /// orderId, OrderDate, Location, Amount.
    /// </summary>
    public class Order
    {
        [JsonProperty("orderId")]
        public string OrderId { get; set; } = string.Empty;

        [JsonProperty("OrderDate")]
        public string OrderDate { get; set; } = string.Empty;

        [JsonProperty("Location")]
        public string Location { get; set; } = string.Empty;

        [JsonProperty("Amount")]
        public int Amount { get; set; }
    }
}
