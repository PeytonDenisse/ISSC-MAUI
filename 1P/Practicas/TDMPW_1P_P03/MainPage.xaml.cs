namespace TDMPW_1P_P03;

public partial class MainPage : TabbedPage
{

	public MainPage()
	{
		InitializeComponent();
	}
 private void ConvertirADolar(object sender, EventArgs e)
        {
            decimal monto = decimal.Parse(Monto1.Text);
            decimal tasaDolar = 20.00m; 
            decimal resultado = monto / tasaDolar; 
            ResultadoDolar.Text = $"Total en dólares: {resultado:F2}";
        }

        private void ConvertirAEuro(object sender, EventArgs e)
        {
            decimal monto = decimal.Parse(Monto2.Text);
            decimal tasaEuro = 22.50m;
            decimal resultado = monto / tasaEuro; 
            ResultadoEuro.Text = $"Total en euros: {resultado:F2}";
        }

        private void ConvertirALibra(object sender, EventArgs e)
        {
            decimal monto = decimal.Parse(Monto3.Text);
            decimal tasaLibra = 25.50m; 
            decimal resultado = monto / tasaLibra; 
            ResultadoLibra.Text = $"Total en libras: {resultado:F2}";
        }
    }

	

