namespace ListaLigada
{
    public partial class Form1 : Form
    {
        ListaLigada listaDePasteles = new ListaLigada();
        public Form1()
        {
            InitializeComponent();
        }
        private void MostrarEnListBox(string texto)
        {
            listBox1.Items.Add(texto);
        }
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

        private void button1_Click(object sender, EventArgs e)
        {
            string sabor = textBox1.Text;
            string tamaño = textBox2.Text;
            string color = textBox3.Text;
            decimal precioVenta = decimal.Parse(textBox4.Text);
            int numPersonas = int.Parse(textBox5.Text);
            double peso = double.Parse(textBox6.Text);
            string distribuidor = textBox7.Text;

            listaDePasteles.InsertarAlFinal(sabor, tamaño, color, precioVenta, numPersonas, peso, distribuidor);

            LimpiarCampos();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string sabor = textBox1.Text;
            string tamaño = textBox2.Text;
            string color = textBox3.Text;
            decimal precioVenta = decimal.Parse(textBox4.Text);
            int numPersonas = int.Parse(textBox5.Text);
            double peso = double.Parse(textBox6.Text);
            string distribuidor = textBox7.Text;
            listaDePasteles.Insertar(sabor, tamaño, color, precioVenta, numPersonas, peso, distribuidor);
            LimpiarCampos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            string resultado = listaDePasteles.MostrarNormal();
            string[] pasteles = resultado.Split('\n');
            foreach (string pastel in pasteles)
            {
                MostrarEnListBox(pastel);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            string resultado = listaDePasteles.MostrarInverso();
            string[] pasteles = resultado.Split('\n');
            foreach (string pastel in pasteles)
            {
                MostrarEnListBox(pastel);
            }
        }
    }
}