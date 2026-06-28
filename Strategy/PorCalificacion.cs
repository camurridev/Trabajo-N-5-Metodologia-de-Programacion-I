using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Strategy
{
    public class PorCalificacion : IEstrategia
    {
        public bool comparar(Comparable c1, Comparable c2)
        {
            // Casteamos de forma segura a IAlumno para comparar las notas del examen
            IAlumno alumnoA = (IAlumno)c1;
            IAlumno alumnoB = (IAlumno)c2;

            // Retorna true si la nota del primero es estrictamente mayor que la del segundo
            return alumnoA.getNota() > alumnoB.getNota();
        }
    }
}