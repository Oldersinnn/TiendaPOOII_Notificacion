using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaPOOII_Notificaciones
{
    internal class ProductoElectronico : Producto
    {
        public ProductoElectronico(string nombre, double precio, int stock, string categoria, int garantia)
            : base(nombre, precio, stock, categoria)
        {
            Garantia = garantia;
        }
        public int Garantia { get; set; }
    }
}
