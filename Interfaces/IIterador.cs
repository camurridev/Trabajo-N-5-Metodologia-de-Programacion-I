using System;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces
{
	
	public interface IIterador
	{
		void primero();
		void siguiente();
		bool fin();
		Comparable actual();
	}
}
