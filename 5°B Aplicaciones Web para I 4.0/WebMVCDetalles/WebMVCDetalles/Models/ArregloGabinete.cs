using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ClassEntitiesInventario;

namespace WebMVCDetalles.Models
{
    public class ArregloGabinete
    {
        private Gabinete[] arreglo = new Gabinete[50];
        private int control = 0;

        public string ArregloGabinete (Gabinete nuevo)
        {
            string salida = "";
            if (control<= arreglo.Length-1)
            {
                arreglo[control] = nuevo;
                control++;
                salida = "Insercción correcta";
            }
            else
            {
                salida = "No se insertó porque ya no cabe";
            }
            return salida;
        }

        public Gabinete [] ObtenerArreglo()
        {
            Gabinete[] auxiliar = new Gabinete[control];
            int a = 0;
            for(a=0; a<=control-1; a++)
            {
                auxiliar[a] = new Gabinete()
                {
                    idgabinete = arreglo[a].idgabinete,
                    modelo = arreglo[a].modelo
                    tipoforma = arreglo[a].tipoforma,
                    fmarca = arreglo[a].fmarca,
                };
            }
            return auxiliar;
        }
    }
}