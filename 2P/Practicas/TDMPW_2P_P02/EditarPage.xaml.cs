namespace TDMPW_2P_P02;

public partial class EditarPage : ContentPage
{
	public EditarPage()
	{
		InitializeComponent();
	}

        private void HobbieIngresado(object sender, EventArgs e)
        {
            lblHobbie.Text = entradaHobbie.Text;
        }

        private void InterruptorCambiado(object sender, ToggledEventArgs e)
        {
            deslizador.IsEnabled = e.Value;
        }

        private void DeslizadorCambiado(object sender, ValueChangedEventArgs e)
        {
            lblValor.Text = ((int)e.NewValue).ToString();
        }

        private void DecrementarStepper(object sender, EventArgs e)
        {
            if (deslizador.Value > deslizador.Minimum)
                deslizador.Value -= 1;
        }

        private void IncrementarStepper(object sender, EventArgs e)
        {
            if (deslizador.Value < deslizador.Maximum)
                deslizador.Value += 1;
        }
    }
