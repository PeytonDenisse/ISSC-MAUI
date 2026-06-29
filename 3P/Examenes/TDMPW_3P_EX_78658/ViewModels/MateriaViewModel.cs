using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using TDMPW_3P_EX_76578.ViewModels;
using TDMPW_3P_EX_78658.Models;
using TDMPW_3P_EX_78658.Services;

namespace TDMPW_3P_EX_78658.ViewModels
{
    public class MateriaViewModel : DataViewModels
    {
        private readonly DataServices _databaseService;

        private string _nombreMateria;
        private string _primerParcial;
        private string _segundoParcial;

        public string NombreMateria
        {
            get => _nombreMateria;
            set => SetProperty(ref _nombreMateria, value);
        }

        public string PrimerParcial
        {
            get => _primerParcial;
            set => SetProperty(ref _primerParcial, value);
        }

        public string SegundoParcial
        {
            get => _segundoParcial;
            set => SetProperty(ref _segundoParcial, value);
        }

        public ICommand GuardarMateriaCommand { get; }

        public MateriaViewModel()
        {
            _databaseService = new DataServices("path_to_database");
            GuardarMateriaCommand = new Command(GuardarMateria);
        }

        private async void GuardarMateria()
        {
            if (string.IsNullOrWhiteSpace(NombreMateria) || 
                string.IsNullOrWhiteSpace(PrimerParcial) || 
                string.IsNullOrWhiteSpace(SegundoParcial))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Todos los campos son obligatorios", "OK");
                return;
            }

            var materia = new Materia
            {
                Nombre = NombreMateria,
                Calificacion1 = float.Parse(PrimerParcial),
                Calificacion2 = float.Parse(SegundoParcial)
            };

            await _databaseService.GetDataBaseConnection().InsertAsync(materia);
            await Application.Current.MainPage.DisplayAlert("Exito","Materia guardada correctamente","Ok");

            NombreMateria = string.Empty;
            PrimerParcial = string.Empty;
            SegundoParcial = string.Empty;
        }
    }
}
