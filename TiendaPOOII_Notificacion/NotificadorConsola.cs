using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaPOOII_Notificaciones
{
    internal class NotificadorConsola : Notificador
    {
        public override void Enviar(string mensaje)
        {
            Console.WriteLine($"Notificación en consola: {mensaje}");
        }
    }
    
    }
