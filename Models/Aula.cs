using System.Diagnostics.Contracts;
using System.Runtime;
using Metodologias_de_Programacion.Clase_5_Proxy__Command;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Adapter;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Models
{
    public class Aula
    {
        // Se agrega el '?' porque el profesor no se crea al instanciar el Aula, sino en comenzar()
        private Teacher? teacher;

        public void comenzar()
        {
            Console.WriteLine("Comienza la clase");
            this.teacher = new Teacher();
        }

        public void nuevoAlumno(IAlumno alumno)
        {
            // Usamos 'teacher!' para asegurarle al compilador que asumimos el riesgo 
            // y que el objeto ya fue inicializado previamente en comenzar()
            Student alumnoAdaptado = new AlumnoAdapter(alumno);
            this.teacher!.goToClass(alumnoAdaptado);
        }

        public void claseLista()
        {
            this.teacher!.teachingAClass();
        }
    }
}