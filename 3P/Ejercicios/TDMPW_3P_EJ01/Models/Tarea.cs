using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TDMPW_3P_EJ01.Models{


    public class Tarea :INotifyPropertyChanged {

        private bool _completada;
        public string Descripcion { get; set; }
        public bool Completada { 
            get => _completada;
            set {
                if(_completada != value){
                    _completada = value;
                    OnPropertyChanged();
                   
                }
            } 
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName]
        string propertyName = null){
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    
    }
}