using SQLite;

namespace TDMPW_3P_EX_78658.Models
{
    public class Materia
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public float Calificacion1 { get; set; }
        public float Calificacion2 { get; set; }

        
        public (float calificacionNecesaria6, float calificacionNecesaria10) CalcularNecesaria()
        {
            float sumaParcial = (Calificacion1 * 0.2f) + (Calificacion2 * 0.2f);
            float calificacionNecesaria6 = (6 - sumaParcial) / 0.6f;
            float calificacionNecesaria10 = (10 - sumaParcial) / 0.6f;


            calificacionNecesaria6 = (float)Math.Round(calificacionNecesaria6, 2);
            calificacionNecesaria10 = (float)Math.Round(calificacionNecesaria10, 2);

            return (calificacionNecesaria6, calificacionNecesaria10);
        }

    }
}
