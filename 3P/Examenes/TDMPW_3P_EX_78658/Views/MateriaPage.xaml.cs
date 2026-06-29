using Microsoft.Maui.Controls;
using TDMPW_3P_EX_78658.Models;
using TDMPW_3P_EX_78658.Services;
using System.Linq;
using SQLite;

namespace TDMPW_3P_EX_78658.Views
{
    public partial class MateriaPage : ContentPage
    {
        private readonly DataServices _databaseService;
        private Materia _materiaSeleccionada;

        public MateriaPage()
        {
            InitializeComponent();
            _databaseService = new DataServices("path_to_database");

            CargarMaterias();
        }

        private async void CargarMaterias()
        {
            var materias = await _databaseService.GetDataBaseConnection().Table<Materia>().ToListAsync();
            MateriasListView.ItemsSource = materias;
        }

        private async void OnGuardarMateriaButtonClicked(object sender, EventArgs e)
        {
            var materia = new Materia
            {
                Nombre = MateriaEntry.Text,
                Calificacion1 = float.Parse(PrimerParcialEntry.Text),
                Calificacion2 = float.Parse(SegundoParcialEntry.Text)
            };

            await _databaseService.GetDataBaseConnection().InsertAsync(materia);

            // Eliminar el DisplayAlert
            LimpiarCampos();
            CargarMaterias();
        }

        private void OnMateriaSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Materia materia)
            {
                _materiaSeleccionada = materia;
                MateriaEntry.Text = materia.Nombre;
                PrimerParcialEntry.Text = materia.Calificacion1.ToString();
                SegundoParcialEntry.Text = materia.Calificacion2.ToString();

                ActualizarButton.IsEnabled = true;
                EliminarButton.IsEnabled = true;
            }
        }

        private async void OnActualizarMateriaButtonClicked(object sender, EventArgs e)
        {
            if (_materiaSeleccionada == null)
            {
                return;  // Ya no se muestra alerta si no hay materia seleccionada
            }

            _materiaSeleccionada.Nombre = MateriaEntry.Text;
            _materiaSeleccionada.Calificacion1 = float.Parse(PrimerParcialEntry.Text);
            _materiaSeleccionada.Calificacion2 = float.Parse(SegundoParcialEntry.Text);

            await _databaseService.GetDataBaseConnection().UpdateAsync(_materiaSeleccionada);

            // Eliminar el DisplayAlert
            LimpiarCampos();
            CargarMaterias();
        }

        private async void OnEliminarMateriaButtonClicked(object sender, EventArgs e)
        {
            if (_materiaSeleccionada == null)
            {
                return;  // No se hace nada si no hay materia seleccionada
            }

            await _databaseService.GetDataBaseConnection().DeleteAsync(_materiaSeleccionada);

            // Eliminar el DisplayAlert
            LimpiarCampos();
            CargarMaterias();
        }

        private void LimpiarCampos()
        {
            MateriaEntry.Text = string.Empty;
            PrimerParcialEntry.Text = string.Empty;
            SegundoParcialEntry.Text = string.Empty;

            MateriasListView.SelectedItem = null;
            _materiaSeleccionada = null;

            ActualizarButton.IsEnabled = false;
            EliminarButton.IsEnabled = false;
        }
    }
}
