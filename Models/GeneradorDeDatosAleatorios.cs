using System;
using System.Linq;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Models
{
    public class GeneradorDeDatosAleatorios
    {
        private static readonly Random random = new Random();

        // Arrays de nombres y apellidos reales para simular un aula realista
        private static readonly string[] nombres = { 
            "Daniel", "Ana", "Lucas", "Marina", "Jorge", "Lucía", "Roberto", "Elena",
            "Carlos", "Sofia", "Mateo", "Valentina", "Diego", "Martina", "Alejandro", "Camila" 
        };

        private static readonly string[] apellidos = { 
            "Galeano", "Perez", "Kafka", "Lopez", "Cortazar", "Borges", "Sanchez", "Arlt",
            "Rodriguez", "Fernandez", "Gomez", "Diaz", "Alvarez", "Romero", "Sosa", "Ruiz" 
        };

        public int numeroAleatorio(int max)
        {
            return random.Next(0, max + 1); 
        }

        // Genera nombres legibles
        public string nombreAleatorio()
        {
            string nombre = nombres[random.Next(nombres.Length)];
            string apellido = apellidos[random.Next(apellidos.Length)];
            return $"{nombre} {apellido}";
        }

        // Dejamos este método por si otras clases del proyecto lo usan para IDs o códigos
        public string stringAleatorio(int cant)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, cant)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}