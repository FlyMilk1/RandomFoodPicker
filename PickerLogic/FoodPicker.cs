using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace RandomFoodPicker.PickerLogic
{
    public class FoodPicker
    {
        private Dictionary<string, List<string>> _foodByCategory = new();
        private readonly Random _random = new Random();

        public FoodPicker()
        {
            LoadFoodsFromJson();
        }

        private void LoadFoodsFromJson()
        {
            try
            {
                var jsonPath = Path.Combine(FileSystem.AppDataDirectory, "..", "Resources", "Raw", "foods.json");

                // For Android/iOS, use the bundled resource
                using var stream = FileSystem.OpenAppPackageFileAsync("foods.json").Result;
                using var reader = new StreamReader(stream);
                var json = reader.ReadToEnd();

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var document = JsonSerializer.Deserialize<JsonDocument>(json, options);

                if (document?.RootElement.TryGetProperty("categories", out var categoriesElement) == true)
                {
                    foreach (var category in categoriesElement.EnumerateArray())
                    {
                        if (category.TryGetProperty("name", out var nameElement) &&
                            category.TryGetProperty("foods", out var foodsElement))
                        {
                            var categoryName = nameElement.GetString();
                            var foods = foodsElement
                                .EnumerateArray()
                                .Select(f => f.GetString())
                                .Where(f => f != null)
                                .ToList();

                            if (categoryName != null)
                            {
                                _foodByCategory[categoryName] = foods;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading foods.json: {ex.Message}");
                // Fallback to empty dictionary if JSON fails
                _foodByCategory = new();
            }
        }

        public List<string> GetCategories()
        {
            return _foodByCategory.Keys.OrderBy(k => k).ToList();
        }

        public string PickRandomFood(string category = null)
        {
            var foodList = GetFoodsByCategory(category);
            if (foodList.Count == 0)
                return "No food";

            int index = _random.Next(foodList.Count);
            return foodList[index];
        }

        public List<string> PickRandomFoods(int count, string category = null)
        {
            var foodList = GetFoodsByCategory(category);

            if (count <= 0)
                return new List<string>();

            count = Math.Min(count, foodList.Count);

            return foodList
                .OrderBy(_ => _random.Next())
                .Take(count)
                .ToList();
        }

        public List<string> GetAllFoods()
        {
            return _foodByCategory.Values.SelectMany(foods => foods).ToList();
        }

        private List<string> GetFoodsByCategory(string category)
        {
            if (string.IsNullOrEmpty(category) || category == "All")
                return GetAllFoods();

            if (_foodByCategory.TryGetValue(category, out var foods))
                return foods;

            return GetAllFoods();
        }

        public List<string> GetFoodsByCategory(string category, int count)
        {
            return PickRandomFoods(count, category);
        }
    }
}
