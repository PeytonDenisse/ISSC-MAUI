using TDMPW_3P_P01.Views;

namespace TDMPW_3P_P01;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new MoviePage();
	}
}
