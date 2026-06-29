
namespace TDMPW_1P_P01
{
    public partial class ResultadoPage : ContentPage
    {
        public ResultadoPage(double convertValor, string valor)
        {
            InitializeComponent();
           ResultadoLabel.Text = $"El valor convertido es {convertValor:0.0} °{valor}";
        }
    }
}

