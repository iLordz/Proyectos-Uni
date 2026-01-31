using System.Windows.Forms;

namespace Pasteler
{
    public partial class Form1 : Form
    {
        private Insertar insertar;
        private Eliminar eliminar;
        private Modificar modificar;

        public Form1()
        {
            InitializeComponent();
            insertar = new Insertar();
            eliminar = new Eliminar(insertar.ObtenerPasteles());
            modificar = new Modificar(insertar.ObtenerPasteles());
        }

        List<Pastel> pasteles = new List<Pastel>();

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
        }

        private void lIsta(string propiedad)
        {
            ordenar comparador = new ordenar(propiedad);
            pasteles.Sort(comparador);

            listBox1.Items.Clear();
            foreach (var pastel in pasteles)
            {
                listBox1.Items.Add(
                    pastel.Sabor + " \n " +
                    pastel.Tamaño + " \n " +
                    pastel.Color + " \n" +
                    "$" + pastel.PrecioVenta + " \n " +
                    pastel.NumPersonas + " \n " +
                    pastel.Peso + " Kgs \n " +
                    pastel.Distribuidor + " \n "
                );
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string sabor = textBox1.Text;
            string tamaño = textBox2.Text;
            string color = textBox3.Text;
            decimal precioVenta = decimal.Parse(textBox4.Text);
            int numPersonas = int.Parse(textBox5.Text);
            double peso = double.Parse(textBox6.Text);
            string distribuidor = textBox7.Text;

            insertar.InsertarPastel(sabor, tamaño, color, precioVenta, numPersonas, peso, distribuidor);

            LimpiarCampos();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int h = 0;
            listBox1.Items.Clear();
            pasteles = insertar.ObtenerPasteles(); 
            for (h = 0; h <= pasteles.Count - 1; h++)
            {
                lIsta("");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int indiceSeleccionado = listBox1.SelectedIndex;
            if (indiceSeleccionado >= 0)
            {
                DialogResult resultado = MessageBox.Show("¿Estás seguro de que quieres eliminar este pastel?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes)
                {
                    eliminar.EliminarPastel(indiceSeleccionado);
                    listBox1.Items.RemoveAt(indiceSeleccionado);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un pastel para eliminar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int indiceSeleccionado = listBox1.SelectedIndex;
            if (indiceSeleccionado >= 0)
            {
                string nuevoSabor = textBox1.Text;
                string nuevoTamaño = textBox2.Text;
                string nuevoColor = textBox3.Text;
                decimal nuevoPrecioVenta;
                int nuevoNumPersonas;
                double nuevoPeso;
                string nuevoDistribuidor = textBox7.Text;

                if (!string.IsNullOrWhiteSpace(nuevoSabor) &&
                    !string.IsNullOrWhiteSpace(nuevoTamaño) &&
                    !string.IsNullOrWhiteSpace(nuevoColor) &&
                    decimal.TryParse(textBox4.Text, out nuevoPrecioVenta) &&
                    int.TryParse(textBox5.Text, out nuevoNumPersonas) &&
                    double.TryParse(textBox6.Text, out nuevoPeso) &&
                    !string.IsNullOrWhiteSpace(nuevoDistribuidor))
                {
                    modificar.ModificarPastel(indiceSeleccionado, nuevoSabor, nuevoTamaño, nuevoColor, nuevoPrecioVenta, nuevoNumPersonas, nuevoPeso, nuevoDistribuidor);

                    listBox1.Items[indiceSeleccionado] = $"{nuevoSabor} \n {nuevoTamaño} \n {nuevoColor} \n ${nuevoPrecioVenta} \n {nuevoNumPersonas} \n {nuevoPeso} Kgs \n {nuevoDistribuidor}";
                }
                else
                {
                    MessageBox.Show("Por favor agrega los nuevos datos para modificar el pastel", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona un pastel para modificar.", "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            LimpiarCampos();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            lIsta("Sabor");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            lIsta("Tamaño");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            lIsta("Color");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            lIsta("PrecioVenta");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            lIsta("NumPersonas");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            lIsta("Peso");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            lIsta("Distribuidor");
        }
    }
}