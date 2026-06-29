namespace TDMPW_2P_EJ02;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void onSldChange(object sender, EventArgs e)
	{
		txtSld.Text = sldPrincipal.Value.ToString("N0");
	}

	private void onSldRotate(object sender, EventArgs e)
	{
		txtRotate.Rotation = sldRotate.Value;
	}

	private void onSldChangeF(object sender, EventArgs e)
	{
		txtSldF.Text = sldF.Value.ToString("N0");
		txtSldFP.FontSize =  sldF.Value;
	}

	private void onStp(object sender, EventArgs e)
	{
		txtStp.Text = stpCantidad.Value.ToString("N0");
		
	}
	
}

