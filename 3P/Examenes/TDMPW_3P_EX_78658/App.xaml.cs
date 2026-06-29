using TDMPW_3P_EX_78658.Views;
using Microsoft.Maui.Controls;
using TDMPW_3P_EX_78658.ViewModels;

namespace TDMPW_3P_EX_78658
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
