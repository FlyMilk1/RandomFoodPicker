namespace RandomFoodPicker
{
    public partial class MainPage : ContentPage
    {
        private readonly RandomFoodPicker.PickerLogic.FoodPicker _foodPicker;
        private RandomFoodPicker.Graphics.FortuneWheel _fortuneWheel;
        private string _selectedCategory = "All";

        public MainPage(RandomFoodPicker.PickerLogic.FoodPicker foodPicker)
        {
            InitializeComponent();
            _foodPicker = foodPicker;

            // Setup category picker
            var categories = new List<string> { "All" };
            categories.AddRange(_foodPicker.GetCategories());
            CategoryPicker.ItemsSource = categories;
            CategoryPicker.SelectedIndex = 0;

            // Create and setup the fortune wheel
            RefreshWheel("All");

            // Setup animation loop
            var animationTimer = Dispatcher.CreateTimer();
            animationTimer.Interval = TimeSpan.FromMilliseconds(1000 / 60); // ~60 FPS
            animationTimer.Tick += (s, e) =>
            {
                _fortuneWheel.Update();
                WheelView.Invalidate();
            };
            animationTimer.Start();
        }

        private void RefreshWheel(string category)
        {
            _selectedCategory = category;
            var foodList = _foodPicker.PickRandomFoods(8, category);
            _fortuneWheel = new RandomFoodPicker.Graphics.FortuneWheel(foodList, RandomFoodPicker.Graphics.FortuneWheel.GenerateDefaultColors(foodList.Count))
            {
                TextSize = 14f,
                PointerColor = Colors.Red,
                BorderColor = Colors.Black,
                BorderWidth = 2f
            };

            WheelView.Drawable = _fortuneWheel;
            PickButton.Text = "Get random dish";
        }

        private void OnCategoryChanged(object? sender, EventArgs e)
        {
            if (CategoryPicker.SelectedItem is string selectedCategory)
            {
                RefreshWheel(selectedCategory);
            }
        }

        private void OnRefreshBtnClicked(object? sender, EventArgs e)
        {
            RefreshWheel(_selectedCategory);
        }

        private void OnPickBtnClicked(object? sender, EventArgs e)
        {
            if (_fortuneWheel.IsSpinning)
                return;

            _fortuneWheel.Spin();

            // Update button after wheel stops spinning
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                while (_fortuneWheel.IsSpinning)
                    await Task.Delay(50);

                PickButton.Text = _fortuneWheel.SelectedSegment;

                SemanticScreenReader.Announce(PickButton.Text == null ? "No food" : PickButton.Text);
            });
        }
    }
}
