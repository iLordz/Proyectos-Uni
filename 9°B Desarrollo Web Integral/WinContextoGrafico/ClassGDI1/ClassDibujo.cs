using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Windows.Forms;
using System.Configuration;
using System.Threading;

namespace ClassGDI1
{
    public class ClassDibujo
    {
        private Graphics papel;
        private int xc = 0, yc = 0;

        public ClassDibujo(Control contrl)
        {
            //se define el contexto gráfico
            papel= contrl.CreateGraphics();
            xc=contrl.Width/2;
            yc=contrl.Height/2;
        }

        public void dibujito()
        {
            Pen lapiz = new Pen(Color.Gray, 2);
            Point pun1 = new Point(100,20);
            Point pun2 = new Point(400,112);
           // papel.DrawLine(lapiz, pun1, pun2);
            //papel.DrawLine(new Pen(Color.DarkGreen), 
            //    50,200,300,100);
            papel.DrawRectangle(lapiz,
               new Rectangle(80, 90, 80, 50));

            papel.DrawEllipse(new Pen(Color.DarkRed, 2),
                new Rectangle(xc-65, yc-65, 130, 130));

            //papel.DrawEllipse(new Pen(Color.CornflowerBlue),
            //    new Rectangle(200, 40, 150, 150));

            //papel.DrawEllipse(lapiz,
            //    new Rectangle(340, 80, 100, 143));
            

            //SolidBrush br1 = new
            //    SolidBrush(Color.DarkRed);
            //papel.FillEllipse(br1,
            //    new Rectangle(200, 40, 150, 150));

            //papel.FillPie(new SolidBrush(Color.DarkKhaki) ,
            //    new Rectangle(200, 40, 150, 150), 180, 90);
            //papel.DrawPie(new Pen(Color.BlueViolet),
            //    new Rectangle(200, 45, 145, 145), 180, 90);


        }

        public void animacionChafa()
        {
            int esqx = 0, esqy = 0,
                dx=0,dy=0, i = 0;

            SolidBrush br2 = new SolidBrush(Color.Brown);
            SolidBrush br3 = new SolidBrush(Color.White);
            esqx = 40;  esqy = 180; 
            dx = 40;dy=40 ;
            for (i = 1; i <=45; i++)
            {
                papel.FillEllipse(br2,
                    new Rectangle(esqx, esqy, dx, dy));

                //Pierdetiempo();
                Thread.Sleep(70);
                papel.FillEllipse(br3,
                    new Rectangle(esqx, esqy, dx, dy));
                esqx += 8;
            }
            papel.FillEllipse(br2,
                   new Rectangle(esqx, esqy, dx, dy));
        }

        //delay
        private void Pierdetiempo()
        {
            int r = 0, w = 0;
            for(r=0; r<=10000; r++)
            {
                for(w=0;w<=2000;w++)
                {

                }
            }
        }



    }
}
