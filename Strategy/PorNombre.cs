using System;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Models;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Strategy
{
	
	public class PorNombre : IEstrategia
	{
		public bool comparar(Comparable c1, Comparable c2){
			return ((IPersona)c1).getNombre().Length > ((IPersona)c2).getNombre().Length;
			}
		}
	}

