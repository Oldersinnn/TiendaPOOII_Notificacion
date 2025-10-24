using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaPOOII_Notificaciones
{
    internal interface IAcciones
    {
        bool Agregar(ProductoElectronico producto);
        List<ProductoElectronico> Mostrar();
        bool Eliminar(string nombre);
        bool MostrarProductos();

    }
}
