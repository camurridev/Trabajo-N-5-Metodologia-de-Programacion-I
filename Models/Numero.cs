using System;
using Metodologias_de_Programacion.Clase_5_Proxy__Command.Interfaces;

namespace Metodologias_de_Programacion.Clase_5_Proxy__Command.Models
{

	public class Numero : Comparable
	{
		private int valor;
		
		public Numero(int v){
			this.valor = v;
		}
		
		public int getValor(){
		return this.valor;
		}
		
		public bool sosIgual(Comparable valor) {
			return ((Numero)valor).getValor() == this.valor;
    	}

    	public bool sosMenor(Comparable valor) {
			return ((Numero)valor).getValor() > this.valor;
		}

    	public bool sosMayor(Comparable valor) {
			return ((Numero)valor).getValor() < this.valor;
    	}
		
		public override string ToString()
		{
			return string.Format("{0}", valor);
		}

			
	}
}
