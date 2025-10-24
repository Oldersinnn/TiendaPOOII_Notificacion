using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace TiendaPOOII_Notificaciones
{
    internal class NotificadorLog : Notificador
    {
        public override void Enviar(string mensaje)
        {
            try
            {
                var path = "C:\\Users\\juan_\\Downloads\\notificacion.txt";
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensaje}{Environment.NewLine}";
                File.AppendAllText(path, line, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                // If logging fails, write the error to the error stream to avoid silent failures.
                Console.Error.WriteLine($"Hubo un error al guardar: {ex.Message}");
            }
        }
    }
}
