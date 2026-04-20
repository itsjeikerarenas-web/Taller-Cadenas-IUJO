using System;
using System.IO; 
using System.Text; 

namespace TallerIUJO_Desafios
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("RESOLUCIÓN DE DESAFÍOS");
            
            // DESAFÍO 1: EL VALIDADOR DE SEGURIDAD
            Console.WriteLine("\nIniciando Desafío 1...");
            
            string entrada = "Jeiker;miclave123"; 
            
            string[] partes = entrada.Split(';');
            string usuario = partes[0];
            string clave = partes[1];

            if (clave.Contains("123")) 
            {
                using (StreamWriter sw = new StreamWriter("seguridad.txt", true))
                {
                    sw.WriteLine("Clave Débil detectada para el usuario: " + usuario);
                }
                Console.WriteLine("Aviso guardado en seguridad.txt porque la clave es débil.");
            }
            else
            {
                Console.WriteLine("La clave parece segura.");
            }

            // DESAFÍO 2: EL CLONADOR DE IMÁGENES
            Console.WriteLine("\nIniciando Desafío 2...");
            
            string origen = "avatar.jpg";
            string destino = "respaldo.jpg";

            // Para que el programa no de error si no existe la imagen original
            if (!File.Exists(origen))
            {
                File.WriteAllText(origen, "datos falsos de una imagen");
            }

            using (FileStream fsOrigen = new FileStream(origen, FileMode.Open, FileAccess.Read))
            {
                using (FileStream fsDestino = new FileStream(destino, FileMode.Create, FileAccess.Write))
                {
                    byte[] buffer = new byte[1024]; 
                    int bytesLeidos;

                    while ((bytesLeidos = fsOrigen.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        fsDestino.Write(buffer, 0, bytesLeidos);
                    }
                }
            }
            Console.WriteLine("Imagen clonada byte a byte con éxito.");

            // DESAFÍO 3: EL BUSCADOR DE ARCHIVOS PESADOS
            Console.WriteLine("\nIniciando Desafío 3...");
            
            string carpetaActual = Directory.GetCurrentDirectory(); 
            string[] archivos = Directory.GetFiles(carpetaActual); 

            foreach (string archivo in archivos)
            {
                FileInfo info = new FileInfo(archivo);

                // info.Length pesa en bytes. 5KB son 5120 bytes.
                if (info.Length > 5120)
                {
                    Console.WriteLine("Borrando archivo pesado: " + info.Name);
                    File.Delete(archivo); 
                }
            }
            Console.WriteLine("Limpieza de archivos terminada.");

            Console.WriteLine("PROCESO FINALIZADO. Presione una tecla para salir.");
            Console.ReadKey();
        }
    }
}