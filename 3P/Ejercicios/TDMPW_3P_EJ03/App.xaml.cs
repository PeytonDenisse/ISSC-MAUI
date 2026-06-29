using TDMPW_3P_EJ03.Data;
using TDMPW_3P_EJ03.Helpers;
using TDMPW_3P_EJ03.Views;

namespace TDMPW_3P_EJ03;

public partial class App : Application
{
	public static TodoDataBase DataBase {get; private set;}
	public App()
	{
		InitializeComponent();

		DataBase = new TodoDataBase(DataBaseConstants.DataBasePath);

		MainPage = new PortadaView();
	}
}
