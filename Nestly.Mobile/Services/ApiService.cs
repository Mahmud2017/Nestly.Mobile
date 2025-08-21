using Nestly.Mobile.Models;
using System.Net.Http.Json;

namespace Nestly.Mobile.Services
{
    public class ApiService
    {
        public HttpClient Http { get; }
        public ApiService(HttpClient http) => Http = http;

        // Auth
        public async Task<string?> LoginAsync(string username, string password)
        {
            var res = await Http.PostAsJsonAsync("/login", new { username, password });
            if (!res.IsSuccessStatusCode) return null;
            var data = await res.Content.ReadFromJsonAsync<LoginResponse>();
            return data?.Token;
        }

        // Items
        public Task<List<Item>?> GetItemsAsync() => Http.GetFromJsonAsync<List<Item>>("/items");

        public async Task<Item?> CreateItemAsync(Item item)
        {
            var res = await Http.PostAsJsonAsync("/items", item);
            if (!res.IsSuccessStatusCode) return null;
            return await res.Content.ReadFromJsonAsync<Item>();
        }

        public async Task<bool> UpdateItemAsync(Item item)
        {
            if (item.Id is null) return false;
            var res = await Http.PutAsJsonAsync($"/items/{item.Id}", item);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            var res = await Http.DeleteAsync($"/items/{id}");
            return res.IsSuccessStatusCode;
        }

        // Shopping list
        public Task<List<ShoppingListEntry>?> GetShoppingListAsync() =>
            Http.GetFromJsonAsync<List<ShoppingListEntry>>("/shoppinglist");

        public async Task<bool> AddToShoppingListAsync(int itemId)
        {
            var res = await Http.PostAsJsonAsync("/shoppinglist", new { itemId });
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteShoppingEntryAsync(int id)
        {
            var res = await Http.DeleteAsync($"/shoppinglist/{id}");
            return res.IsSuccessStatusCode;
        }
    }
}
