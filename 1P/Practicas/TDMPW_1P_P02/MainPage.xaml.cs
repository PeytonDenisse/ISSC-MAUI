namespace TDMPW_1P_P02;

public partial class MainPage : ContentPage
{
	

	public MainPage()
	{
		InitializeComponent();
	}

	 // Método básico para calcular el IVA
        private void CalcularIVA(object sender, EventArgs e)
        {
            
            double monto = double.Parse(Monto.Text);
            double tasa = double.Parse(Tasa.Text);

            double iva = monto * (tasa / 100);
            double total = monto + iva;

            Resultado.Text = $"Resultado del cálculo: {total:C2} (IVA: {iva:C2})";
        }
    }



