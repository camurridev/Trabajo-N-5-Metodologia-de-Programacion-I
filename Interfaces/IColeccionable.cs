using System;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces
{

	public interface IColeccionable
	{
		int cuantos();
		Comparable minimo();
		Comparable maximo();
		void agregar(Comparable comparable);
		bool contiene(Comparable comparable);
	}
}
