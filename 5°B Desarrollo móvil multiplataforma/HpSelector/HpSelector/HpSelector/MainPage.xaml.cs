using HpSelector.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace HpSelector
{
    public partial class MainPage : ContentPage
    {
        public MainPage() //Método Constructor
        {                 //Analogo al Evento Load de asp
            InitializeComponent();
            Area.Items.Add("Pediatria");
            Area.Items.Add("Ginecologia");
            Area.Items.Add("Traumatologia");
        }

        Hpl Hp = new Hpl();
        private void Calcular_Clik(object sender, EventArgs e)
        {
            try
            {
                Hp.P_Monto = Convert.ToDouble(MontoH.Text);
                Hp.P_SinSeleccion = Area.SelectedIndex;
                Total.Text = "Total Asignado: " + Hp.Calcular_Montos().ToString(); 

            }
            catch(FormatException)
            {
                DisplayAlert("Error", "Cantidad no válida","Ok");
            }
            catch(ArithmeticException)
            {
                DisplayAlert("Error", "Capture valores numéricos positivos", "Ok");
            }
            catch(Exception)
            {
                if (Hp.P_SinSeleccion == -1) DisplayAlert("Error", "Seleccione un Área", "Ok");
                if (Hp.P_Monto == 0) DisplayAlert("Error", "Capture valores numéricos", "Ok");
            }
           
        }

        private void Area_SelectedIndexChanged(object sender, EventArgs e)
        {
            Hp.Seleccion = Area.SelectedItem.ToString();
        }
    }
}
