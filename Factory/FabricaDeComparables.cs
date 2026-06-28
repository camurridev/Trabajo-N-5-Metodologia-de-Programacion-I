using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;


namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Factory
{
    public class FabricaDeComparables
    {
        public static Comparable CrearAleatorio(string opcion)
        {
            if (opcion == "Alumno")
            {
                FabricaDeAlumnos fabrica = new FabricaDeAlumnos();
                fabrica.setAleatorioON(); // Activamos el flag para que entre al IF corregido
                return fabrica.crearComparable();
            }
            if (opcion == "AlumnoEstudioso")
            {
                FabricaDeAlumnosEstudiosos fabrica = new FabricaDeAlumnosEstudiosos();
                fabrica.setAleatorioON(); // Activamos el flag para que entre al IF corregido nuevamente
                return fabrica.crearComparable();
            }
            
            throw new ArgumentException("Opción de fábrica no válida");
        }

        // Métodos virtuales requeridos por la herencia de tus clases concretas
        public virtual Comparable crearComparable() => null!;
        public virtual void setAleatorioON() { }
        public virtual void setAleatorioOFF() { }
    }
}