using System;
using System.Windows.Input;
using TDMPW_3P_EX_76578.ViewModels;

namespace TDMPW_3P_EX_78658.ViewModels{

public class InicioViewModel : DataViewModels
{
    public ICommand IrMateriasCommand { get; }
    public ICommand IrSemestreCommand { get; }

    public InicioViewModel()
    {
        IrMateriasCommand = new Command(IrAMateriaPage);
        IrSemestreCommand = new Command(IrASemestrePage);
    }

    private async void IrAMateriaPage()
    {
        await Shell.Current.GoToAsync("//MateriaPage");
    }
    private async void IrASemestrePage()
    {
        await Shell.Current.GoToAsync("//SemestrePage");
    }


}
}