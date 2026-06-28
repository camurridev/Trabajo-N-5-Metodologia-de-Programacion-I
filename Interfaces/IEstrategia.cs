using System;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Models;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces
{
	
	public interface IEstrategia
	{
		bool comparar(Comparable c1, Comparable c2);
	}
}
