using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Semana_15
{
    internal class Funcional
    {
        //Arreglo bidimensional para registrar: Código - Producto - Precio - Stock
        public static string[,] Productos = new string[100,4];

        //
        public static void FuncionMenu(int opcion)
        {
            switch (opcion)
            {
                case 0:
                    Console.Clear();
                    Utilitario.MenuEncabezado();
                    Console.WriteLine("|                  Registrar producto                 |");
                    Console.WriteLine("======================================================");
                    MostrarProducto(); RegistrarProducto();
                    break;
                case 1:
                    Console.Clear();
                    Utilitario.MenuEncabezado();
                    Console.WriteLine("|                  Modificar producto                 |");
                    Console.WriteLine("======================================================");
                    break;
                case 2:
                    Console.Clear();
                    Utilitario.MenuEncabezado();
                    Console.WriteLine("|                  Eliminar producto                  |");
                    Console.WriteLine("======================================================");
                    break;
                case 3:
                    Console.Clear();
                    Utilitario.MenuEncabezado();
                    Console.WriteLine("|                   Listar producto                   |");
                    Console.WriteLine("======================================================");
                    break;
                case 4: Console.WriteLine("¡Gracias! Se terminó el programa..."); break;
            }
        }

        //Creamos el método que nos permite ingresar un producto
        public static void MostrarProducto()
        {
            Console.SetCursorPosition(10,5);
            Console.WriteLine("Código: ");
            Console.SetCursorPosition(10, 7);
            Console.WriteLine("Producto: ");
            Console.SetCursorPosition(10, 9);
            Console.WriteLine("Precio: ");
            Console.SetCursorPosition(10, 11);
            Console.WriteLine("Stock: ");
        }

        public static void RegistrarProducto()
        {
            Console.SetCursorPosition(20,5);
            Adorno();
            Productos[0,0] = Console.ReadLine();
            Console.SetCursorPosition(20, 7);
            Console.ResetColor();
            Adorno();
            Productos[0,1] = Console.ReadLine();
            Console.SetCursorPosition(20, 9);
            Console.ResetColor();
            Adorno();
            Productos[0,2] = Console.ReadLine();
            Console.SetCursorPosition(20, 11);
            Console.ResetColor();
            Adorno();
            Productos[0,3] = Console.ReadLine();
        }

        static void Adorno()
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
        }
    }
}