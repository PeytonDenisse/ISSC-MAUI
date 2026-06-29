using Microsoft.Maui.Controls;

namespace TDMPW_2P_P03
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            sld1l.Value = 0;
            sld2.Value = 0;
            sld3.Value = 0;

            sld1l.IsEnabled = true;
            sld2.IsEnabled = false;
            sld3.IsEnabled = false;

            victoryLabel.IsVisible = false;
        }

        private void Push(object sender, EventArgs e)
        {
            if (sender == btn1)
            {
                btn1.IsEnabled = false;
                btn2.IsEnabled = true;
            }
            else if (sender == btn2)
            {
                btn2.IsEnabled = false;
                btn1.IsEnabled = true;
            }

            if (sld1l.IsEnabled && sld1l.Value < 10)
            {
                sld1l.Value += 1;
                label1.Text = sld1l.Value.ToString();
                ChangeSliderColor(sld1l);
            }

            if (sld1l.Value == 10)
            {
                sld1l.IsEnabled = false;
                sld2.IsEnabled = true;
                label1.Text = sld1l.Value.ToString();
            }

            if (sld2.IsEnabled && sld2.Value < 30)
            {
                sld2.Value += 1;
                label2.Text = sld2.Value.ToString();
                ChangeSliderColor(sld2);
            }

            if (sld2.Value == 30)
            {
                sld2.IsEnabled = false;
                sld3.IsEnabled = true;
                label2.Text = sld2.Value.ToString();
            }

            if (sld3.IsEnabled && sld3.Value < 50)
            {
                sld3.Value += 1;
                label3.Text = sld3.Value.ToString();
                ChangeSliderColor(sld3);
            }

            if (sld3.Value == 50)
            {
                victoryLabel.IsVisible = true;
            }
        }

        private void ChangeSliderColor(Slider slider)
        {
            Random random = new Random();
            byte r = (byte)random.Next(256);
            byte g = (byte)random.Next(256);
            byte b = (byte)random.Next(256);

            Color randomColor = Color.FromRgb(r, g, b);

            slider.ThumbColor = randomColor;
            slider.MinimumTrackColor = randomColor;
            slider.MaximumTrackColor = randomColor;
        }

        private void Reset(object sender, EventArgs e)
        {
            sld1l.Value = 0;
            sld2.Value = 0;
            sld3.Value = 0;

            sld1l.IsEnabled = true;
            sld2.IsEnabled = false;
            sld3.IsEnabled = false;

            label1.Text = "0";
            label2.Text = "0";
            label3.Text = "0";

            victoryLabel.IsVisible = false;

            btn1.IsEnabled = true;
            btn2.IsEnabled = false;
        }
    }
}
