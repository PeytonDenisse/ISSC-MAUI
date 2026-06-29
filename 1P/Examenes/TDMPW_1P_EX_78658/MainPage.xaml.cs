namespace TDMPW_1P_EX_78658;

public partial class MainPage : TabbedPage
{

	public MainPage()
	{
		InitializeComponent();

	}

	 private void CalcularWatts(object sender, EventArgs e)
        {
            double amperios = Convert.ToDouble(Amperios1.Text);
            double voltios = Convert.ToDouble(voltios1.Text);

            double potencia = amperios * voltios;

            ResultadoWatts.Text = "Total en watts: " + potencia.ToString("F2");
        }

		private void CalcularPotencia(object sender, EventArgs e)
{
    double joulesVar = double.Parse(jouls.Text);
    double tiempoVar = double.Parse(tiempo.Text);

    // Calculamos los watts
    double watts = joulesVar / tiempoVar;

    Resultado.Text = "Total en watts: " + watts.ToString("F2") + " W";
}

}

