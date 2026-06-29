using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using TDMPW_3P_EJ01.Models;
using System.Windows.Input;
using System.Data;

namespace TDMPW_3P_EJ01.ViewModels{
    
        public class TareasViewModel : INotifyPropertyChanged{
        public ObservableCollection<Tarea> Tareas {get; set;} = new ObservableCollection<Tarea>();

        public string NuevaTarea { get; set; }

        public Command AgregarTareaCommand {get;}
        public Command<Tarea> MarcarCompletadaCommand {get;}



        public TareasViewModel(){
            AgregarTareaCommand = new Command(AgregarTare);
            MarcarCompletadaCommand = new Command<Tarea>(MarcarCompletada);
        }

        
        private void AgregarTare(){
                if(!string.IsNullOrEmpty(NuevaTarea)){
                    Tareas.Add(new Tarea{Descripcion = NuevaTarea, Completada = false});
                    OnPropertyChanged(nameof(NuevaTarea));
                }
            }

            private void MarcarCompletada(Tarea tarea){
                if(tarea !=null){
                    tarea.Completada = !tarea.Completada;
                }
                OnPropertyChanged(nameof(Tareas));
            }

            public event PropertyChangedEventHandler? PropertyChanged;
            protected void OnPropertyChanged([CallerMemberName]
            string propertyName = null){
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }


         }
    
}