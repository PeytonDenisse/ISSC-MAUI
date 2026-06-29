namespace TDMPW_1P_P01;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		 MainPage = new NavigationPage(new MainPage());
	}
}
