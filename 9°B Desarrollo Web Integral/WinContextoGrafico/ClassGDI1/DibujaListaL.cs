using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Windows.Forms;
using System.Resources;

namespace ClassGDI1
{
    public class DibujaListaL
    {
        private Graphics papel;

        public DibujaListaL(Control contrl)
        {
            //se define el contexto gráfico
            papel = contrl.CreateGraphics();
        }

        public void puroNodo(int esqX,  int esqY, int dx, int dy, 
            SolidBrush b1, SolidBrush b2)
        {
            //rectangulo grande 
            papel.FillRectangle(b1,
                new Rectangle(esqX, esqY, dx-30, dy));
            //rectangulo del enlace
            papel.FillRectangle(b2,
                new Rectangle(esqX+dx-30, esqY,30, dy));

            //efecto 3d del rectángulo grande
            Point[] efecto1 = new Point[]
            { new Point(esqX,esqY),
              new Point(esqX+6,esqY-10),
              new Point(esqX+dx-24,esqY-10),
              new Point(esqX+dx-30,esqY),
            };
            papel.FillPolygon(b1, efecto1);
            papel.DrawPolygon(new Pen(Color.WhiteSmoke, 1),
                efecto1);

            //efecto 3d del enlace
            Point[] efecto2 = new Point[]
           { new Point(esqX+dx-30,esqY),
              new Point(esqX+dx-24,esqY-10),
              new Point(esqX+dx+6,esqY-10),
              new Point(esqX+dx,esqY),
           };
            papel.FillPolygon(b2, efecto2);
            papel.DrawPolygon(new Pen(Color.WhiteSmoke, 1),
                efecto2);

            //parte vertical derecha
            efecto2 = new Point[]
           { new Point(esqX+dx,esqY),
              new Point(esqX+dx+6,esqY-10),
              new Point(esqX+dx+6,esqY+dy-10),
              new Point(esqX+dx,esqY+dy)
           };
            papel.FillPolygon(b2, efecto2);
            papel.DrawPolygon(new Pen(Color.WhiteSmoke, 1),
                efecto2);

            //dibujar enlace

            //circulo del centro

            int xcc = 0, ycc = 0;
            xcc  = esqX + dx - 15;
            ycc = esqY + (dy/2);

            papel.FillEllipse(new SolidBrush(Color.Black),
                new Rectangle(xcc - 8, ycc - 8, 16, 16));

        }

        public void DibujaLista(int IniX, int IniY, 
            int dxNodo, int dyNodo, SolidBrush b1,
            SolidBrush b2, int totalNodo)
        {
            int a = 0, ex= 0, ey = 0;
            ex = IniX; ey = IniY;
            int xcc = 0, ycc = 0, xt = 0, yt = 0;
            Pen lap2 = new Pen (Color.Black, 3);
            for(a = 1; a<=totalNodo; a++)
            {
                puroNodo(ex, ey, dxNodo, dyNodo, b1, b2);
                xcc = ex + dxNodo - 15;
                ycc = ey + (dyNodo / 2);
                ex = ex + 150;

                
                if(a % 6 == 0)
                {
                    //cuando sea multiple de 6 {6.12,18,24,30,36,....}

                    papel.DrawLine(lap2, xcc, ycc, ex - 35, ycc);
                    xt = ex - 35;
                    yt = ycc + 40;
                    papel.DrawLine(lap2, ex - 35, ycc, xt, yt);

                    //reinicio de variables para el siguiente renglon 
                    //de nodo
                    ex = IniX;
                    ey = ey + 100;


                    //linea grande del ultimo nodo del renglon anterior
                    //al nuevo nodo del siguiente renglon

                    papel.DrawLine(lap2, xt, yt, ex - 15, yt);

                    papel.DrawLine(lap2, ex - 15, yt, ex - 15, ey + 25);
                    papel.DrawLine(lap2, ex - 15, ey + 25, ex, ey+25);


                }
                else
                {
                    //linea del enlace
                    papel.DrawLine(lap2, xcc, ycc, ex, ycc);
                }
            }
        }

    }
}
