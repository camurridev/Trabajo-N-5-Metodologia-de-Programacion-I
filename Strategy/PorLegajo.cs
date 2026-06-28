using System;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Models;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Strategy
{
	
	public class PorLegajo : IEstrategia
	{
		public bool comparar(Comparable c1, Comparable c2){
			return ((IAlumno)c1).getLegajo() > ((IAlumno)c2).getLegajo();
		}
	}
}
