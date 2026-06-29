using Microsoft.Maui.Controls;

namespace TDMPW_3P_EX_78658.Views
{
    public partial class InicioPage : ContentPage
    {
        public InicioPage()
        {
            InitializeComponent();
        }

        private async void OnMateriaButtonClicked(object sender, EventArgs e)
        {
            var materiaPage = new MateriaPage();
            await Navigation.PushAsync(materiaPage);
        }

        private async void OnSemestreButtonClicked(object sender, EventArgs e)
        {
            var semestrePage = new SemestrePage();
            await Navigation.PushAsync(semestrePage);
        }
    }
}
