using System;
using System.Collections.Generic;
using System.Text;

namespace RandomFoodPicker.PickerLogic
{
    public class FoodPicker
    {
        private readonly List<string> _foodOptions = 
            ["spaghetti",
             "pizza",
             "sushi",
             "tacos",
        ];

        public string PickRandomFood()
        {
            var random = new Random();
            int index = random.Next(_foodOptions.Count);
            return _foodOptions[index];
        }

    }
}
