using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Modelo
{
    class Hpl
    {
        private double Monto;
        public double P_Monto
        {
            set
            {
                Monto = value;
                if (Monto < 0) throw new ArithmeticException();
                if (Monto == 0) throw new Exception();
            }
            get
            {
                return (Monto);
            }
        }

        public double CalculaPediatria()
        {
            return (Monto * 0.40);
        }

        public double CalculaGinecologia()
        {
            return (Monto * 0.10);
        }

        public double CalculaTraumatologia()
        {
            return (Monto * 0.50);
        }

    }//fin clase
}//fin
