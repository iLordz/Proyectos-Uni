using System;
using System.Collections.Generic;
using System.Text;

namespace HpSelector.Modelo
{
    class Hpl
    {
        private double Monto;
        private int SinSeleccion;
        public string Seleccion { set; get; }

        public Hpl()
        {

        }

        public double P_Monto
        {
            set
            {
                Monto = value;
                if (Monto < 0) throw new ArithmeticException();
                if (Monto == 0) throw new Exception();
            }
            get { return (Monto); }
        }

        public int P_SinSeleccion
        {
            set
            {
                SinSeleccion = value;
                if (SinSeleccion == -1) throw new Exception();
            }
            get { return (SinSeleccion); }
        }

        public double Calcular_Montos()
        {
            double total = 0;

            if (Seleccion == "Pediatria") total = Monto * 0.3;
            if (Seleccion == "Ginecologia") total = Monto * 0.2;
            if (Seleccion == "Traumatologia") total = Monto * 0.5;

            return (total);
        }
    }
}
