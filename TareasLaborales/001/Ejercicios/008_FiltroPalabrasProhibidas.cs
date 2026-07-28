using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _001.Ejercicios
{
    internal class FiltroPalabrasProhibidas
    {
        // Creá un programa que reciba una oración y reemplace los insultos prohibidos por asteriscos.
        // Por ejemplo: maricon, puto, imbécil, idiota, tonto, estúpido, subnormal, retrasado.
        public static void Ejecutar()
        {
            string texto = "Ayer recibí un mensaje donde una persona escribió tonto idiota imbécil estúpido " +
                "subnormal retrasado puto y maricon pero el resto del texto decía que todo era solamente una " +
                "prueba del filtro de palabras prohibidas, y por ultimo decia, subnormal";
            string resultado = texto;//NombreMetodo(texto)

            Console.WriteLine("Texto original: " + texto);
            Console.WriteLine("Texto comprimido: " + resultado);
        }

        public static string FiltroPalabra(string texto, string[] palabrasProhibidas)
        {


            return "";
        }

    }
}
