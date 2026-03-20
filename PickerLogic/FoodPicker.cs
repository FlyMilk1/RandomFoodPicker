using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RandomFoodPicker.PickerLogic
{
    public class FoodPicker
    {
        private readonly Dictionary<string, List<string>> _foodByCategory = new()
        {
            {
                "Italian",
                ["spaghetti", "pizza", "pasta", "risotto", "paella"]
            },
            {
                "Asian",
                ["sushi", "ramen", "pad thai", "pho", "dim sum", "bibimbap", "bánh mì"]
            },
            {
                "Mexican",
                ["tacos", "burrito", "quesadilla", "enchiladas", "ceviche", "empanada"]
            },
            {
                "American",
                ["burger", "hot dog", "sandwich", "fish and chips", "steak", "chicken parmesan"]
            },
            {
                "Mediterranean",
                ["falafel", "gyro", "shawarma", "schnitzel", "moussaka"]
            },
            {
                "Indian",
                ["curry"]
            },
            {
                "French",
                ["crepes"]
            },
            {
                "Eastern European",
                ["goulash"]
            }
        };

        private readonly Random _random = new Random();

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
