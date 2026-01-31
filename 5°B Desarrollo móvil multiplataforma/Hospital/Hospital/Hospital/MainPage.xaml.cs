using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Hospital.Modelo;

namespace Hospital
{
    public partial class MainPage : ContentPage
    {
        Hpl Hp;
        public MainPage()
        {
            InitializeComponent();
            Hp = new Hpl();
        }

        private void Montos_Clicked(object sender, EventArgs e)
        {
            try
            {
                Hp.P_Monto = Convert.ToDouble(MontoH.Text);

                Pediatria.Text = "Pediatria: " + Hp.CalculaPediatria().ToString();
                Ginecologia.Text = "Ginecologia: " + Hp.CalculaGinecologia().ToString();
                Traumatologia.Text = "Traumatologia: " + Hp.CalculaTraumatologia().ToString();
            }
            catch (FormatException)
            {
                DisplayAlert("Error", "Cantidad no válida", "OK");
            }
            catch (ArithmeticException)
            {
                DisplayAlert("Error", "Capture valores positivos", "OK");
            }
            catch (Exception)
            {
                DisplayAlert("Error", "Debe de capturar valores", "OK");
            }
        }
    }
}
