using ApiServices.DTOs.Petstore;
using Core.API;
using Core.Constants;
using Core.Utilities;

namespace ApiServices.Services
{
    public class PetStoreStoreServices : BaseApiService
    {
        public PetStoreStoreServices(string? baseUrl = null) : base(baseUrl)
        {
        }

        public async Task<Dictionary<string, int>> GetInventoryAsync()
        {
            LogRequest("GET", PetstoreEndpoints.Store.Inventory);

            var options = new RequestBuilder().Build();
            var response = await ApiClient.GetAsync(PetstoreEndpoints.Store.Inventory, options);

            var inventory = await DeserializeResponseAsync<Dictionary<string, int>>(response, "GetInventory");
            Logger.Info($"Retrived inventory with {inventory.Count} status types");

            return inventory;
        }

        public async Task<Order> PlaceOrder(Order order)
        {
            LogRequest("POST", PetstoreEndpoints.Store.PlaceOrder, order);

            var options = new RequestBuilder()
                .WithJsonBody(order)
                .Build();

            var response = await ApiClient.PostAsync(PetstoreEndpoints.Store.PlaceOrder, options);
            var placedOrder = await DeserializeResponseAsync<Order>(response, "PlaceOrder");

            Logger.Info($"Order placed successfully (ID: {placedOrder.Id})");

            return placedOrder;
        }

        public async Task<Order> GetOrderByIdAsync(long orderId)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.Store.GetOrderById, orderId);
            LogRequest("GET", endpoint);

            var options = new RequestBuilder().Build();

            var response = await ApiClient.GetAsync(endpoint, options);
            var order = await DeserializeResponseAsync<Order>(response, "GetOrderById");

            Logger.Info($"Order retrieved (ID: {order.Id}, status: {order.Status})");

            return order;
        }

        public async Task DeleteOrder(long orderId)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.Store.DeleteOrder, orderId);
            LogRequest("DELETE", endpoint);

            var options = new RequestBuilder().Build();
            var response = await ApiClient.DeleteAsync(endpoint, options);

            await ValidateAndReturnResponseAsync(response, "DeleteOrder");
            Logger.Info($"Order deleted successfully (ID: {orderId}");
        }
    }
}
