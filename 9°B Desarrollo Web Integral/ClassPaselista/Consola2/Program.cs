using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassEquipo_Desarrollo_;
using ClassPaselista;

namespace Consola2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Probando estructura dinamica");
            ElementoDinamico primero = new ElementoDinamico();
            primero.datos.Matricula="1ro";
            primero.next = new ElementoDinamico();  //enlazado directo
            primero.next.datos.Matricula = "2do";
            //enlazado indirecto
            ElementoDinamico tempo = new ElementoDinamico();
            tempo.datos.Matricula = "3ro";

            primero.next.next = tempo; //aqui ya esta amarrado

            //comprobamos a mano que estan amarrados
            Console.WriteLine("1.-" + primero.datos.MostrarDatos());
            Console.WriteLine("2.-" + primero.next.datos.MostrarDatos());
            Console.WriteLine("3.-" + primero.next.next.datos.MostrarDatos());

            //mostrarlos con ciclo implica una referencia para ir brincando
            //entre cada objeto
            Console.WriteLine("\n \n impresion con ciclo \n \n");
            ElementoDinamico t = null;
            t = primero;
            while (t != null)
            {
                Console.WriteLine(t.datos.MostrarDatos());
                t = t.next;
            }


            Console.ReadLine();
        }
    }
}
