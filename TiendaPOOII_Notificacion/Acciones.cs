using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaPOOII_Notificaciones
{
    internal class Acciones : IAcciones
    {
        private List<ProductoElectronico> productos;
        public Acciones()
        {
            productos = new List<ProductoElectronico>();
        }
        public bool Agregar(ProductoElectronico producto)
        {
            productos.Add(producto);
            return true;
        }
        public List<ProductoElectronico> Mostrar()
        {
            return productos;
        }
        public bool Eliminar(string nombre)
        {
            var producto = productos.Find(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (producto != null)
            {
                productos.Remove(producto);
                return true;
            }
            return false;
        }
        public bool MostrarProductos()
        {
            foreach (var producto in productos)
            {
                Console.WriteLine($"Nombre: {producto.Nombre}, Precio: {producto.Precio}, Stock: {producto.Stock}, Categoría: {producto.Categoria}, Garantía: {producto.Garantia} meses");
            }
            return true;
        }
    }
}
