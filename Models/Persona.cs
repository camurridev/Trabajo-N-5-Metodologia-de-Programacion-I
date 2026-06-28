using System;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Models
{
	
	abstract public class Persona : IPersona
	{
		private string nombre;
		private int dni;
		
		public Persona(string n,int d)
		{
			this.nombre= n;
			this.dni= d;
		}
		
        public string getNombre() => nombre;

        public int getDni() => dni;

        public virtual bool sosIgual(Comparable c) => dni == ((Persona)c).getDni();

        public virtual bool sosMenor(Comparable c) => dni < ((Persona)c).getDni();

        public virtual bool sosMayor(Comparable c) => dni > ((Persona)c).getDni();

        public override string ToString() => string.Format("[Persona: Nombre={0}, Dni={1}]", nombre, dni);
	}
}
