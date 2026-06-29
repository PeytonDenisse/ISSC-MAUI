using TDMPW_3P_P01.ViewModels;

namespace TDMPW_3P_P01.Views;

public partial class MoviePage : ContentPage
{
    public MoviePage()
    {
        InitializeComponent();
        BindingContext = new MoviesViewModel(); 
    }
}
