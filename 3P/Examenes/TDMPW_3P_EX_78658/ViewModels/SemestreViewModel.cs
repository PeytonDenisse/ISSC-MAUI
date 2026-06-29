using System.Collections.ObjectModel;
using System.Windows.Input;
using TDMPW_3P_EX_78658.Models;
using TDMPW_3P_EX_78658.Services;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using TDMPW_3P_EX_76578.ViewModels;

namespace TDMPW_3P_EX_78658.ViewModels
{
    public class SemestreViewModel : DataViewModels
    {
        private readonly DataServices _databaseService;
        private ObservableCollection<Materia> _materias;

        public ObservableCollection<Materia> Materias
        {
            get => _materias;
            set => SetProperty(ref _materias, value);
        }

        public ICommand CalcularCalificacionCommand { get; }

        public SemestreViewModel()
        {
            _databaseService = new DataServices("path_to_database");
            CalcularCalificacionCommand = new Command(async () => await CalcularCalificacion());
            Materias = new ObservableCollection<Materia>();
        }

        // Método para cargar las materias desde la base de datos
        public async void CargarMaterias()
        {
            var materiasGuardadas = await _databaseService.GetDataBaseConnection().Table<Materia>().ToListAsync();
            Materias.Clear();
            foreach (var materia in materiasGuardadas)
            {
                Materias.Add(materia);
            }
        }

        // Método para calcular la calificación por materia
        public async void CalcularCalificacionPorMateria(Materia materia)
        {
            var calificacionNecesaria = materia.CalcularNecesaria(); // Asumiendo que CalcularNecesaria devuelve un valor que te interesa
            await Application.Current.MainPage.DisplayAlert("Calificación Necesaria",
                $"Para la materia {materia.Nombre}, necesitas {calificacionNecesaria.calificacionNecesaria6} en el final para un 6, o {calificacionNecesaria.calificacionNecesaria10} para un 10.",
                "OK");
        }

        // Método que calcula la calificación total de todas las materias
        private async Task CalcularCalificacion()
        {
            foreach (var materia in Materias)
            {
                var calificacionNecesaria = materia.CalcularNecesaria();
                await Application.Current.MainPage.DisplayAlert("Calificación Necesaria",
                    $"Para {materia.Nombre}, necesitas {calificacionNecesaria.calificacionNecesaria6} en el final para un 6, o {calificacionNecesaria.calificacionNecesaria10} para un 10.",
                    "OK");
            }
        }
    }
}
