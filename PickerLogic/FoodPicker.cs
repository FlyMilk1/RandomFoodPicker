using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RandomFoodPicker.PickerLogic
{
    public class FoodPicker
    {
        private readonly List<string> _foodOptions = 
        [
            "spaghetti",
            "pizza",
            "sushi",
            "tacos",
            "burger",
            "pasta",
            "ramen",
            "steak",
            "chicken parmesan",
            "pad thai",
            "curry",
            "falafel",
            "pho",
            "gyro",
            "hot dog",
            "sandwich",
            "burrito",
            "quesadilla",
            "dim sum",
            "bibimbap",
            "risotto",
            "paella",
            "schnitzel",
            "fish and chips",
            "crepes",
            "bánh mì",
            "shawarma",
            "enchiladas",
            "ceviche",
            "empanada",
            "goulash",
            "moussaka"
        ];

        private readonly Random _random = new Random();

        public string PickRandomFood()
        {
            int index = _random.Next(_foodOptions.Count);
            return _foodOptions[index];
        }

        public List<string> PickRandomFoods(int count)
        {
            if (count <= 0)
                return new List<string>();

            count = Math.Min(count, _foodOptions.Count);

            return _foodOptions
                .OrderBy(_ => _random.Next())
                .Take(count)
                .ToList();
        }

        public List<string> GetAllFoods()
        {
            return [.. _foodOptions];
        }
    }
}
