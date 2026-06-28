using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Models;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Proxy;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Factory
{
    public class FabricaDeAlumnos : FabricaDeComparables
    {
    protected bool aleatorio = false;
   
        public override Comparable crearComparable()
        {
            if (aleatorio)
            {
                GeneradorDeDatosAleatorios generador = new GeneradorDeDatosAleatorios();
        
                // generador.numeroAleatorio(8) nos da un rango de 0 a 8 estrictamente.
                return new AlumnoProxy(
                generador.nombreAleatorio(), 
                generador.numeroAleatorio(100000), 
                generador.numeroAleatorio(10000), 
                generador.numeroAleatorio(8), //Promedio Estandar: max 8
                1
                );
            }
            else
            {
                LectorDeDatos lector = new LectorDeDatos();
                Console.Write("Ingrese el nombre del alumno");
                string nombre = lector.stringPorTeclado();
                Console.Write("Ingrese el dni del alumno: ");
                int dni = lector.numeroPorTeclado();
                Console.Write("Ingrese el legajo: ");
                int legajo = lector.numeroPorTeclado();
                Console.Write("Ingrese el promedio del alumno: ");
                int promedio = lector.numeroPorTeclado();
                return new AlumnoProxy(nombre, dni, legajo, promedio,1);
            }
        }

        public override void setAleatorioON()
        {
            aleatorio = true;
        }

        public override void setAleatorioOFF()
        {
            aleatorio = false;
        }
    }
}