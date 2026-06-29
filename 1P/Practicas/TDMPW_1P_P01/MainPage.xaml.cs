namespace TDMPW_1P_P01;

public partial class MainPage : ContentPage
{
	//int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	
	//funcion para convertir a kelvin 
	private async void convertirK(object sender, EventArgs e){
		try{
			double celsius = double.Parse(temperaturaC.Text);
			double kelvin = celsius + 273.15;

			await Navigation.PushAsync(new ResultadoPage(kelvin, "K"));
		}
		catch (Exception ex){
			await DisplayAlert("Error", ex.Message, "Ok");
		}
		
	}

	// Función para convertir a Fahrenheit
        private async void convertirF(object sender, EventArgs e)
        {
            if (double.TryParse(temperaturaC.Text, out double celsius))
            {
                double fahrenheit = (celsius * 9 / 5) + 32;
                // Navegar a la página de resultados
                await Navigation.PushAsync(new ResultadoPage(fahrenheit, "F"));
            }
            else
            {
				await DisplayAlert("Error", "Ingrese un valor numérico", "Ok");
            }
        }

}

