using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pelicula
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            peli spiderman = new peli("El Sorprendente Hombre Araña 2", 2014, "La vida de Peter Parker no es como la de cualquier adolescente. El joven compagina su tiempo luchando contra el mal convertido en Spider-Man y estudiando en el instituto junto con la chica a la que quiere, Gwen.",
                "Andrew Gardfield, Emma Stone, Jamie Fox, Dane DeHaan, Colm Feore y Felicity Jones", 
                "Marc Webb", "spiderman.jpg");

            label1.Text = spiderman.name;
            label2.Text = spiderman.year.ToString();
            label3.Text = spiderman.description;
            label4.Text = spiderman.cast;
            label5.Text = spiderman.director;
            pictureBox1.Image = Image.FromFile(spiderman.picture);

            peli wolfofwallstreet = new peli("El lobo de Wall Street", 2013, "La historia del corredor de bolsa neoyorquino Jordan Belfort, quien, con poco más de veinte años, fue apodado 'el lobo de Wall Street' por su enorme éxito y fortuna como fundador de la agencia bursátil Stratton Oakmont.",
                "Leonardo DiCaprio, Matthew McCounaughey, Jonah Hill, Margot Robie y Ethan Suplee",
                "Martin Scorsese", "wolfofwallstreet.jpg");

            label6.Text = wolfofwallstreet.name;
            label7.Text = wolfofwallstreet.year.ToString();
            label8.Text = wolfofwallstreet.description;
            label9.Text = wolfofwallstreet.cast;
            label10.Text = wolfofwallstreet.director;
            pictureBox2.Image = Image.FromFile(wolfofwallstreet.picture);

            peli interstellar = new peli("Interestelar", 2014, "Un grupo de científicos y exploradores, encabezados por Cooper, se embarcan en un viaje espacial para encontrar un lugar con las condiciones necesarias para reemplazar a la Tierra y comenzar una nueva vida allí.",
                "Matthew McCounaughey, Anne Hathaway, Jessica Chastain, Bill Irwin, Ellen Burstyn y Michael Caine",
                "Christopher Nolan", "interstellar.jpg");

            label11.Text = interstellar.name;
            label12.Text = interstellar.year.ToString();
            label13.Text = interstellar.description;
            label14.Text = interstellar.cast;
            label15.Text = interstellar.director;
            pictureBox3.Image = Image.FromFile(interstellar.picture);

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
            
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
