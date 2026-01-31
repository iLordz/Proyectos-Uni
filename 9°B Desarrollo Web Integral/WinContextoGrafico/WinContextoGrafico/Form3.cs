using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


using ClassGDI1;
namespace WinContextoGrafico
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DibujaListaL obt = new DibujaListaL(panel1);
            int a = 0,ex=0, ey=0;
            ex = 30;ey = 30;
            for(a=1; a<=6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }
            ex = 30; ey = ey + 100;
            for (a = 1; a <= 6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }
            ex = 30; ey = ey + 100;
            for (a = 1; a <= 6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }
            ex = 30; ey = ey + 100;
            for (a = 1; a <= 6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }
            ex = 30; ey = ey + 100;
            for (a = 1; a <= 6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }
            ex = 30; ey = ey + 100;
            for (a = 1; a <= 6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }
            ex = 30; ey = ey + 100;
            for (a = 1; a <= 6; a++)
            {
                obt.puroNodo(ex, ey, 100, 50,
                new SolidBrush(Color.DarkBlue),
                new SolidBrush(Color.Goldenrod));
                ex = ex + 150;
            }


            //obt.puroNodo(180, 30, 100, 50,
            //    new SolidBrush(Color.DarkBlue),
            //    new SolidBrush(Color.Goldenrod));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DibujaListaL obt2 = new DibujaListaL(panel1);
            obt2.DibujaLista(30, 30, 100, 50,
                new SolidBrush(Color.DarkSeaGreen),
                new SolidBrush(Color.DarkOrange), 
                29);
        }
    }
}
