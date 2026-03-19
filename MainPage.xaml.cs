namespace RandomFoodPicker
{
    public partial class MainPage : ContentPage
    {
        private readonly RandomFoodPicker.PickerLogic.FoodPicker _foodPicker;
        private RandomFoodPicker.Graphics.FortuneWheel _fortuneWheel;

        public MainPage(RandomFoodPicker.PickerLogic.FoodPicker foodPicker)
        {
            InitializeComponent();
            _foodPicker = foodPicker;

            // Create and setup the fortune wheel
            var foodList = _foodPicker.PickRandomFoods(8);
            _fortuneWheel = new RandomFoodPicker.Graphics.FortuneWheel(foodList, RandomFoodPicker.Graphics.FortuneWheel.GenerateDefaultColors(foodList.Count))
            {
                TextSize = 14f,
                PointerColor = Colors.Red,
                BorderColor = Colors.Black,
                BorderWidth = 2f
            };

            WheelView.Drawable = _fortuneWheel;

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
