using RestaurantApp.Domain.Dtos;
using RestaurantApp.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static RestaurantApp.Service.Implementation.NutritionApiService;

namespace RestaurantApp.Service.Implementation
{
    public class NutritionApiService : INutritionApiService
    {
        private readonly HttpClient _httpClient;

        public NutritionApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<double?> GetCaloriesForItemAsync(string itemName)
        {
            try
            {
                var apiKey = "DEMO_KEY";
                var request = new HttpRequestMessage(HttpMethod.Get,
                    $"https://api.nal.usda.gov/fdc/v1/foods/search?api_key={apiKey}&query={System.Net.WebUtility.UrlEncode(itemName)}&pageSize=1");

                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode) return 0;

                var json = await response.Content.ReadAsStringAsync();

                // Едноставно парсирање со JsonDocument (НЕМА ПОТРЕБА ОД DTOs!)
                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("foods", out var foods) &&
                    foods.GetArrayLength() > 0 &&
                    foods[0].TryGetProperty("foodNutrients", out var nutrients))
                {
                    foreach (var nutrient in nutrients.EnumerateArray())
                    {
                        if (nutrient.TryGetProperty("nutrientNumber", out var number) &&
                            number.GetString() == "208" && // 208 = калории
                            nutrient.TryGetProperty("value", out var value) &&
                            value.ValueKind == JsonValueKind.Number)
                        {
                            return value.GetDouble();
                        }
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 0;
            }
        }
    }
    }
