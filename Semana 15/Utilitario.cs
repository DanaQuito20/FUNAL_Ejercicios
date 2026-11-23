using System;

namespace Semana_15
{
    public class Utilitario
    {
        public static void MenuEncabezado()
        {
            Console.WriteLine("======================================================");
            Console.WriteLine("|          Programa para gestionar productos          |");
            Console.WriteLine("|-----------------------------------------------------|");
        }

        public static int MenuOpcion()
        {
            //Creo un arreglo unidimensional para retornar el índice de menú elegido
            string[] Opciones = {"|               1. Registrar producto                 |", "|               2. Modificar producto                 |", "|               3. Eliminar producto                  |", "|                4. Listar producto                   |", "|                     5. Salir                        |"};

            //Creamos una variable que nos recupere el índice seleccionado
            int indiceActual = 0;

            //Creamos una variable que nos permita recuperar la tecla presionada
            ConsoleKey tecla;

            //Construimos la ER Do-While porque queremos que se repita la presentación del menú hasta presionar la tecla Enter
            do
            {
                Console.Clear(); //Limpiamos pantalla
                MenuEncabezado();

                //ER que nos permite imprimir el menú en pantalla
                for (int i = 0; i < Opciones.Length; i++)
                {
                    if (i == indiceActual)
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine($"{Opciones[i]}");
                        Console.ResetColor();
                    } else Console.WriteLine($"{Opciones[i]}");
                }

                //Nos permite recuperar la tecla que se ha presionado en la computadora
                ConsoleKeyInfo infoTecla = Console.ReadKey();
                tecla = infoTecla.Key;

                //Evaluamos si se presionó la tecla "Flecha hacia arriba" o "Flecha hacia abajo"
                if (tecla == ConsoleKey.UpArrow)
                {
                    indiceActual--;
                    if (indiceActual < 0) indiceActual = Opciones.Length - 1;
                }
                else if (tecla == ConsoleKey.DownArrow)
                {
                    indiceActual++;
                    if (indiceActual >= Opciones.Length) indiceActual = 0;
                }
            } while (tecla != ConsoleKey.Enter);

            return indiceActual;
        }
    }
}