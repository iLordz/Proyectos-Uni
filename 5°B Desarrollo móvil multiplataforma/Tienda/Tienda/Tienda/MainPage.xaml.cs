using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tienda.Modelo;
using Tienda;
using Xamarin.Forms;

namespace Tienda
{
  
  public partial class MainPage : ContentPage
  {
    Ventas ventas;
    public MainPage()
    {
      InitializeComponent();
      Producto.Items.Add("Coca Cola 2Lt");
      Producto.Items.Add("Detergente");
      Producto.Items.Add("Choco Milk");

      ventas = new Ventas(); //Se crea el objeto ventas
    }

    private void Producto_SelectedIndexChanged(object sender, EventArgs e)
    {
      ventas._Producto = Producto.SelectedItem.ToString(); //Obtenemos el prodcuto seleccionado del Picker
    }

    private void Calcular_Clicked(object sender, EventArgs e)
    {
      ventas._Cantidad = Cantidad.Text;
      ventas._Mayoreo = Mayoreo.IsChecked;
      ventas._Descuento = Descuento.IsChecked;
      ventas._Menudeo = Menudeo.IsChecked;

      try
      {
        ventas.SeleccionProducto = Producto.SelectedIndex;
        Total.Text = "Total: " + ventas.CalculaTotal().ToString();
        Error.Text = ventas._Error; 
      }
      catch (Exception)
      {
        if (ventas.SeleccionProducto == -1) DisplayAlert("Error", "Debe de seleccionar un producto", "Ok");
      }
    }
  }
}
