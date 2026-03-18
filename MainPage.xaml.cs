namespace RandomFoodPicker
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private readonly RandomFoodPicker.PickerLogic.FoodPicker _foodPicker;

        public MainPage(RandomFoodPicker.PickerLogic.FoodPicker foodPicker)
        {
            InitializeComponent();
            _foodPicker = foodPicker;
        }

        private void OnPickBtnClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                PickButton.Text = $"Clicked {count} time";
            else
                PickButton.Text = $"Clicked {count} times";

            // Get a random food from the food picker
            string randomFood = _foodPicker.PickRandomFood();

            SemanticScreenReader.Announce(PickButton.Text);
        }
    }
}
