namespace TDMPW_2P_P02;

public partial class HobbiPage : ContentPage
{
	public HobbiPage()
	{
		InitializeComponent();
	}

    private void OnEntryCompleted(object sender, EventArgs e)
    {
        string enteredName = NameEntry.Text;
        NameLabel.Text = enteredName.ToUpper(); 
    }
    private void OnSliderValueChanged1(object sender, ValueChangedEventArgs e)
    {
        double newValue = e.NewValue;
        Slider1Label.Text = newValue.ToString("0");  
    }
    private void OnSliderValueChanged2(object sender, ValueChangedEventArgs e)
    {
        double newValue = e.NewValue;
        Slider2Label.Text = newValue.ToString("0");  
    }
    private void OnSliderValueChanged3(object sender, ValueChangedEventArgs e)
    {
        double newValue = e.NewValue;
        Slider3Label.Text = newValue.ToString("0"); 
    }
}