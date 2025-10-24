using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaPOOII_Notificaciones
{
    internal class NotificadorCorreo : Notificador
    {
        public override void Enviar(string mensaje)
        {
            Console.WriteLine($"Enviando notificación por correo: {mensaje}");
        }
    }
}
