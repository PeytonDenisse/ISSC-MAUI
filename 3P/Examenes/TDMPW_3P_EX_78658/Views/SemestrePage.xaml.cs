using Microsoft.Maui.Controls;
using TDMPW_3P_EX_78658.Models;
using TDMPW_3P_EX_78658.ViewModels;

namespace TDMPW_3P_EX_78658.Views
{
    public partial class SemestrePage : ContentPage
    {
        public SemestrePage()
        {
            InitializeComponent();
            BindingContext = new SemestreViewModel(); 
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            var viewModel = BindingContext as SemestreViewModel;
            if (viewModel != null)
            {
                viewModel.CargarMaterias(); 
            }
        }

        private void OnMateriaTapped(object sender, ItemTappedEventArgs e)
        {
            var materia = e.Item as Materia;
            if (materia != null)
            {
                var viewModel = BindingContext as SemestreViewModel;
                if (viewModel != null)
                {
                    viewModel.CalcularCalificacionPorMateria(materia);
                }
            }
        }
    }
}
