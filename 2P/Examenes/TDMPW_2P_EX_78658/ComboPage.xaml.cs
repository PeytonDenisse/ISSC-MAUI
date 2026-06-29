namespace TDMPW_2P_EX_78658
{
       public partial class ComboPage : ContentPage
    {
        private const decimal PrecioMaxicombo = 500.00m;
        private const decimal PrecioMix = 365.00m;
        private const decimal PrecioHotDog = 250.00m;

        public ComboPage()
        {
            InitializeComponent();
        }

        private void OnMaxicomboClicked(object sender, EventArgs e)
        {
            UpdateUI("Maxicombo", PrecioMaxicombo, "maxicombo.png", "1 Maxicombo (palomitas, refrescos, nachos, hot dog y dulces).");
        }

        private void OnMixClicked(object sender, EventArgs e)
        {
            UpdateUI("Mix", PrecioMix, "mix.webp", "1 palomitas para llevar (285 gr), 2 refrescos jumbo (1.2 ltr), 1 nachos clásicos chicos (120 gr), 1 hot dog tradicional y dulces (100 gr).");
        }

        private void OnHotDogClicked(object sender, EventArgs e)
        {
            UpdateUI("Hot Dog", PrecioHotDog, "hotdog.png", "1 Hot Dog tradicional con aderezos a elección.");
        }

        private void UpdateUI(string titulo, decimal precio, string imagen, string descripcion)
        {
            TituloLabel.Text = titulo;  
            PrecioLabel.Text = $"${precio:F2}"; 
            Imagen.Source = imagen; 
            DescripcionLabel.Text = descripcion; 

            QuantityStepper.Value = 1;  
            CantidadLabel.Text = "1";    
        }

        private void OnStepperValueChanged(object sender, ValueChangedEventArgs e)
        {
            CantidadLabel.Text = ((int)e.NewValue).ToString();
            UpdatePrecio();
        }

        private void UpdatePrecio()
        {
            decimal precioActual = 0;

            if (TituloLabel.Text == "Maxicombo")
                precioActual = PrecioMaxicombo;
            else if (TituloLabel.Text == "Mix")
                precioActual = PrecioMix;
            else if (TituloLabel.Text == "Hot Dog")
                precioActual = PrecioHotDog;

            PrecioLabel.Text = $"${(precioActual * (int)QuantityStepper.Value):F2}";
        }

        private void OnCheckoutClicked(object sender, EventArgs e)
        {
            decimal total = decimal.Parse(PrecioLabel.Text.Replace("$", ""));
            DisplayAlert("Total a Pagar", $"El total es: {total:F2}", "OK");
        }
    }
}
