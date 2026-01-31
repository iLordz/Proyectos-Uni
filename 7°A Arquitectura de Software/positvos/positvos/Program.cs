/*
 * Creado por SharpDevelop.
 * Usuario: AthlonDev2023
 * Fecha: 16/11/2023
 * Hora: 07:28 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;

namespace positvos
{
	class Program
	{
		public static void Main(string[] args)
		{
		
			int numero;
			
			Console.WriteLine("Ingresa número entero ");
			numero = Convert.ToInt32(Console.ReadLine());
			
			if(numero > 0)
			{
			   Console.WriteLine(numero + " es positivo");
			}
			else if(numero < 0)
			{
			   Console.WriteLine(numero + " es negativo");
			
			}
			else 
			{
			    Console.WriteLine(numero + " ES CERO");
			}
		
			
			Console.Write("Press any key to continue . . . ");
			Console.ReadKey(true);
		}
	}
}