namespace MezcladorDeColores
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            int red = (int)RedSlider.Value;
            int green = (int)GreenSlider.Value;
            int blue = (int)BlueSlider.Value;

            Color colorResultante = Color.FromRgb(red, green, blue);
            ColorDisplayFrame.BackgroundColor = colorResultante;

            ColorValueLabel.Text = $"RGB({red}, {green}, {blue})  |  #{red:X2}{green:X2}{blue:X2}";
        }

        private void OnRandomClicked(object sender, EventArgs e)
        {
            Random rnd = new Random();
            RedSlider.Value = rnd.Next(0, 256);
            GreenSlider.Value = rnd.Next(0, 256);
            BlueSlider.Value = rnd.Next(0, 256);
        }
    }
}