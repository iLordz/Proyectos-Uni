using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Tienda.Modelo
{
  internal class Ventas
  {
    public string _Producto { get; set; }
    public string _Cantidad { get; set; }
    public bool _Mayoreo { get; set; }
    public bool _Menudeo { get; set; }
    public bool _Descuento { get; set; } 
    public string _Total { get; set; }
    public string _Error { get; set; }

    List<Producto> listProd = new List<Producto>();

    private int _SeleccionProducto; 

    public int SeleccionProducto
    {
      set
      {
        _SeleccionProducto = value;
        if (_SeleccionProducto == -1) throw new Exception();
      }
      get { return _SeleccionProducto;}
    }
    public void LlenaLista()
    {
      listProd.Add(new Producto { Descripcion = "Coca Cola 2Lt", PrecMayoreo = 21.5, PrecMenudeo = 23 });
      listProd.Add(new Producto { Descripcion = "Detergente", PrecMayoreo = 12.5, PrecMenudeo = 16.8 });
      listProd.Add(new Producto { Descripcion = "Choco Milk", PrecMayoreo = 35.7, PrecMenudeo = 40 });
    }
    private bool ValidaCantidad()
    {
      bool resultado;
      if (string.IsNullOrWhiteSpace(_Cantidad))
      {
        _Error = "Valor nulo o vacio, en cantidad";
        _Total = "";
        return false;
      }
      else
      {
        string digitos = @"^\d+$";
        resultado=Regex.IsMatch(_Cantidad, digitos);
        if (!resultado)
        {
          _Error = "Solo se aceptan digitos";
          _Total = "";
          return false;
        }
      }
      return resultado;
    }
    public double CalculaTotal()
    {
      double prec_may, prec_men, total = 0;

      _Error = "";
      if (ValidaCantidad()) //Si la cantidad es correcta, solo digitos, realizamos los calculos
      {
        LlenaLista(); //Se crea la lista con los productos
        for (int i = 0; i<= listProd.Count - 1; ++i)
        {
          if (listProd[i].Descripcion == _Producto) //Se ubica 
          {
            prec_may = listProd[i].PrecMayoreo;//Obtenemos su precio de Mayoreo y Menudeo
            prec_men = listProd[i].PrecMenudeo;
            if (((_Mayoreo) || (_Menudeo)) == true)//Si se selecciono precio de Mayoreo o Menudeo
            {
              if (_Mayoreo) //Se calcula total para precio de Mayoreo
              {
                total = prec_may * Convert.ToDouble(_Cantidad);//Se calcula el total a pagar
                if (_Descuento)//Si selecciono descuento
                {
                  total = total - (total * 0.20);//Se calcula el total a pagar, aplicando descuento
                }
              }
              if (_Menudeo) //Se calcula el total para precio de Menudeo
              {
                total = prec_men * Convert.ToDouble(_Cantidad);
                if (_Descuento)
                {
                  total = total - (total * 0.20);//Se calcula el total a pagar 
                }
              }
            }
            else
            {
              _Error = "Seleccione Mayoreo o Menudeo";
            }
          }//if descripcion
        }//For
      }
      return total;
    }
  }
}
