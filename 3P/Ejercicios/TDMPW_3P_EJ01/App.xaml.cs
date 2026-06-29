namespace TDMPW_3P_EJ01;

using TDMPW_3P_EJ01.Views;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new TareaView();
	}
}
