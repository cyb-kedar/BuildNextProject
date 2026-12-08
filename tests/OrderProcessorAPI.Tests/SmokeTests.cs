using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using OrderProcessorAPI.Models;

namespace OrderProcessorAPI.Tests
{
    /// <summary>
    /// Scaffolding smoke tests. They prove that the test project can reference the
    /// production assembly and that its test dependencies resolve at run time.
    /// They are not the contract test suite (that is a separate task).
    /// </summary>
    [TestClass]
    public class SmokeTests
    {
        [TestMethod]
        public void Order_Type_Is_Reachable_From_Test_Assembly()
        {
            var propertyNames = typeof(Order)
                .GetProperties()
                .Select(p => p.Name)
                .OrderBy(n => n, System.StringComparer.Ordinal)
                .ToArray();

            CollectionAssert.AreEqual(
                new[] { "Amount", "Location", "OrderDate", "OrderId" },
                propertyNames);
        }

        [TestMethod]
        public void Order_Serializes_With_Stable_Property_Names()
        {
            var json = JsonConvert.SerializeObject(new Order
            {
                OrderId = "ORD-1",
                OrderDate = "2026-01-01",
                Location = "Pune",
                Amount = 42
            });

            StringAssert.Contains(json, "\"orderId\"");
            StringAssert.Contains(json, "\"OrderDate\"");
            StringAssert.Contains(json, "\"Location\"");
            StringAssert.Contains(json, "\"Amount\"");
        }

        [TestMethod]
        public void JsonNetSchema_Package_Validates_Order_Token()
        {
            var schema = JSchema.Parse(
                "{\"type\":\"object\",\"properties\":{\"orderId\":{\"type\":\"string\",\"minLength\":1}},\"required\":[\"orderId\"]}");

            var valid = JToken.FromObject(new Order { OrderId = "ORD-1" });
            var invalid = JToken.FromObject(new Order { OrderId = string.Empty });

            Assert.IsTrue(valid.IsValid(schema), "valid token rejected");
            Assert.IsFalse(invalid.IsValid(schema), "invalid token accepted");
        }
    }
}
