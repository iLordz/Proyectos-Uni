using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ClassPaselista;

namespace ConsolePrueebaRapida
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PaseLista ob1 = new PaseLista();
            ob1.fecha = DateTime.Now;
            ob1.Matricula = "UTP0151585";
            Console.WriteLine(ob1.MostrarDatos());

            //Esti es una referecia 
            PaseLista referencia = null;

            referencia = ob1; //new PaseLista();

            //Arreglo de obj

            PaseLista[] arreglo
                = new PaseLista[] {
                new PaseLista(){

                    fecha = DateTime.Now,
                    Matricula = "UTP0151585",
                    asistencia = true
                },
                new PaseLista(){

                    fecha = DateTime.Now,
                    Matricula = "UTP05",
                    asistencia = false
                },
                new PaseLista(){

                    fecha = DateTime.Now,
                    Matricula = "UTP04",
                    asistencia = false
                },
                new PaseLista(){

                    fecha = DateTime.Now,
                    Matricula = "UTP03",
                    asistencia = false
                },
                new PaseLista(){

                    fecha = DateTime.Now,
                    Matricula = "UTP02",
                    asistencia = false
                },
                new PaseLista(){

                    fecha = DateTime.Now,
                    Matricula = "UTP01",
                    asistencia = false
                },
                    };

            //imprimir arreglo
            Console.WriteLine("\n Arreglo de OBJ \n");
            int h = 0;
            arreglo[3] = arreglo[4];

            for(h=0; h<arreglo.Length-1; h++) 
            {
                Console.WriteLine($"Localidad[{h}] {arreglo[h].MostrarDatos()}");
            }


            arreglo[3].Matricula = "Cambio";
            Console.WriteLine("\n\n");
            for (h = 0; h < arreglo.Length - 1; h++)
            {
                Console.WriteLine($"Localidad[{h}] {arreglo[h].MostrarDatos()}");
            }
            Console.WriteLine("\n Impresion por referencia independiente\n");

            PaseLista refe2 = null;
            for (h = 0; h <= arreglo.Length -1; h++)
            {
                refe2 = arreglo[h];
                Console.WriteLine($" {refe2.MostrarDatos()}");
            }

            Console.WriteLine("\n \n Probando clase con referencias \n");

            ClassPruebaReferencia raro = new ClassPruebaReferencia();

            Console.WriteLine(raro.obj3.MostrarDatos());

            raro.ref3 = new PaseLista();
            raro.ref3.fecha = DateTime.Parse("22/02/2024");
            raro.ref3.Matricula = "UTP0151585";
            raro.ref3.asistencia = true;
            Console.WriteLine(raro.ref3.MostrarDatos());

            //referencia.Matricula = "123";
            Console.ReadLine();
        }
    }
}
