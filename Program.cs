using System;
using System.Collections;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Collections;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Models;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Factory;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Iterator;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Strategy;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Adapter;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Command;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command
{
    class Program
    {
        public static void Main(string[] args)
        {   
            // =========================================================================
            // CONFIGURACION INICIAL DEL EJERCICIO 10
            // =========================================================================
            Pila pila = new Pila();
            Aula aula = new Aula();

            // 1. Configuración de los comandos en el Invocador (Pila)
            pila.setOrdenInicio(new OrdenInicio(aula));
            pila.setOrdenLlegaAlumno(new OrdenLlegaAlumno(aula));
            pila.setAulaLlena(new OrdenAulaLlena(aula));

            // 2. Encendemos el Aula para inicializar el Teacher en la RAM antes de cargar datos
            aula.comenzar(); 

            Console.WriteLine(">> Cargando alumnos aleatorios en la Pila...");
            // Al llenar la pila, 'OrdenAulaLlena' gatillará automáticamente 'aula.claseLista()'
            llenar(pila, "Alumno");
            llenar(pila, "AlumnoEstudioso");

            // =========================================================================
            // SECCION DE REPORTES: ORDENADO POR CALIFICACION DEL EXAMEN
            // =========================================================================

            Console.WriteLine("\n>> Cambiando estrategias de comparación a [Por Calificación]...");
            IIterador iter = ((IIterable)pila).crearIterador();
            while (!iter.fin())
            {
                if (iter.actual() is IAlumno alumno)
                {
                    // Inyectamos la nueva estrategia que creamos para evaluar las notas
                    alumno.cambiarEstrategia(new PorCalificacion()); 
                }
                iter.siguiente();
            }

            // Aplicamos el algoritmo Bubble Sort polimórfico basado en la estrategia activa
            OrdenarColeccion(pila);

            Console.WriteLine("\n=====================================================================");
            Console.WriteLine("    REPORTE FINAL DE CALIFICACIONES (ORDENADO DE MAYOR A MENOR)");
            Console.WriteLine("=====================================================================");
            
            // Recorremos e imprimimos de forma abstracta usando el Iterator
            ImprimirElementos((IIterable)pila);

            // =========================================================================
            // SECCION DE BUSQUEDA DEL MAXIMO PROMEDIO HISTORICO
            // =========================================================================
            Console.WriteLine("\n>> Restableciendo estrategias a [Por Promedio] para calcular el Máximo...");
            IIterador iterMax = ((IIterable)pila).crearIterador();
            while (!iterMax.fin())
            {
                if (iterMax.actual() is IAlumno alumno)
                {
                    alumno.cambiarEstrategia(new PorPromedio()); 
                }
                iterMax.siguiente();
            }

            Console.WriteLine("\n[INFO] Consultando el Alumno Máximo de la colección (Por Promedio Histórico):");
            // El método maximo() de la pila usará sosMayor() interceptado por el Proxy usando PorPromedio()
            Console.WriteLine($"El máximo es: {pila.maximo()}");

            Console.WriteLine("\nPresione cualquier tecla para finalizar...");
            Console.ReadKey(true);
        }

        // =========================================================================
        // METODOS AUXILIARES Y DE ABSTRACCION
        // =========================================================================

        public static void llenar(IColeccionable coleccionable, string opcion) 
        {
            for (int i = 1; i <= 20; i++)
            {
                Comparable c = FabricaDeComparables.CrearAleatorio(opcion);
                coleccionable.agregar(c);
            }
        }

      public static void OrdenarColeccion(Pila pila)
        {
            System.Collections.Generic.List<Comparable> listaTemporal = new System.Collections.Generic.List<Comparable>();

            // 1. Desapilamos por completo la estructura
            while (pila.cuantos() > 0) 
            {
                listaTemporal.Add(pila.Desapilar());
            }

            // 2. Instanciamos la estrategia de Promedio (que es el campo a ordenar)
            IEstrategia estrategiaPromedio = new PorPromedio();

            // 3. Ordenamiento Burbuja para que queden de MENOR a MAYOR
            for (int i = 0; i < listaTemporal.Count - 1; i++)
            {
                for (int j = 0; j < listaTemporal.Count - i - 1; j++)
                {
                    // Comparamos si el elemento J es mayor que J+1
                    // Al cambiar el orden de los parámetros, invertimos el sentido del ordenamiento.
                    if (estrategiaPromedio.comparar(listaTemporal[j], listaTemporal[j + 1])) 
                    {
                        var temp = listaTemporal[j];
                        listaTemporal[j] = listaTemporal[j + 1];
                        listaTemporal[j + 1] = temp;
                    }
                }
            }

            // 4. Volvemos a apilar los elementos en la Pila original.
            
            for (int i = 0; i < listaTemporal.Count; i++)
            {
                pila.agregar(listaTemporal[i]); 
            }
        }
        // Recorrido desacoplado utilizando la abstracción del patrón Iterator
        public static void ImprimirElementos(IIterable coleccionIterable)
        {
            if (coleccionIterable == null) return;

            IIterador iterador = coleccionIterable.crearIterador();
            int contador = 1;

            while (!iterador.fin())
            {
                object elemento = iterador.actual();
                
                // Invoca de manera transparente el ToString() sobrescrito del AlumnoProxy
                Console.WriteLine($"[{contador:D2}] {elemento}");
                
                contador++;
                iterador.siguiente();
            }
        }
    }
}