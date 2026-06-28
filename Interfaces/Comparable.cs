using System;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces
{
	
	public interface Comparable
	{
		bool sosIgual(Comparable valor);
		bool sosMenor(Comparable valor);
		bool sosMayor(Comparable valor);
		
	}
}
