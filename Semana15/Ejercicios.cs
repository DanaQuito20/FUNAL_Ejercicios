using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana15
{
    internal class Ejercicios
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                do
                {
                    Console.Clear();
                    Console.WriteLine(" ===== Sistema de registro de productos =====");
                    Console.WriteLine("|                1. Registrar                |");
                    Console.WriteLine("|                 2. Mostrar                 |");
                    Console.WriteLine("|                3. Modificar                |");
                    Console.WriteLine("|                 4. Salir                   |");
                    Console.WriteLine(" ============================================");
                    Console.Write("Seleccione una opción: ");
                    string entrada = Console.ReadLine();

                    if (!int.TryParse(entrada, out opcion) || opcion < 1 || opcion > 4)
                    {
                        Console.Write("\nEntrada inválida. Presione una tecla para intentarlo nuevamente...");
                        Console.ReadKey();
                    }
                } while (opcion < 1 || opcion > 4);

                switch (opcion)
                {
                    case 1: Registrar(); break;
                    case 2: Mostrar(); break;
                    case 3: break;
                    case 4: Console.WriteLine("\n¡Gracias por usar el sistema! Saliendo..."); return;
                }

                if (opcion != 4) Console.Write("Presione una tecla para regresar al menú..."); Console.ReadKey();
            } while (opcion != 4);
        }

        static string[,] Productos = new string[0, 3]; static int cantidad = 0;

        static void Redimensionar(int nt)
        {
            string[,] nuevoArreglo = new string[nt, 3];
            for (int i = 0; i < cantidad; i++) for (int j = 0; j < Productos.GetLength(1); j++) nuevoArreglo[i,j] = Productos[i,j];
            Productos = nuevoArreglo;
        }

        static void Registrar()
        {
            Redimensionar(cantidad + 1);

            Console.Write("\nIngrese el nombre del producto: "); Productos[cantidad, 0] = Console.ReadLine();
            Console.Write("Ingrese el stock del producto: "); Productos[cantidad, 1] = Console.ReadLine();
            Console.Write("Ingrese el precio del producto: S/."); Productos[cantidad, 2] = Console.ReadLine();

            cantidad++;
            Console.WriteLine("\n¡Producto registrado correctamente!\n");
        }

        static void Mostrar()
        {
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"\nProducto {i + 1}  ->");
                Console.WriteLine($"\tNombre: {Productos[i, 0]}");
                Console.WriteLine($"\t\tStock: {Productos[i, 1]}");
                Console.WriteLine($"\t\tPrecio: S/.{Productos[i, 2]}");
            } Console.WriteLine();
        }

        static void Ejercicio2()
        {
            Console.Write("Ingrese la cantidad: ");
            int cantidad = int.Parse(Console.ReadLine());

            int[,] Matriz = new int[cantidad, cantidad]; Random rnd = new Random();

            Console.WriteLine("\nMatriz aleatoria");
            for (int i = 0; i < Matriz.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz.GetLength(1); j++)
                {
                    Matriz[i, j] = rnd.Next(40, 51);
                    Console.Write($"{Matriz[i,j]}\t");
                } Console.WriteLine();
            }

            int[,] MatrizTrans = new int[cantidad, cantidad];

            Console.WriteLine("\nMatriz transpuesta");
            for (int i = 0; i < Matriz.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz.GetLength(1); j++)
                {
                    MatrizTrans[i,j] = Matriz[j,i];
                    Console.Write($"{MatrizTrans[i, j]}\t");
                }
                Console.WriteLine();
            }
            Console.ReadKey();
        }

        static void Ejercicio3()
        {
            Console.Write("Ingrese la cantidad de filas: "); int filas = int.Parse(Console.ReadLine());
            Console.Write("Ingrese la cantidad de columnas: "); int columnas = int.Parse(Console.ReadLine());

            int[,] Matriz = new int[filas, columnas]; Random rnd = new Random();

            Console.WriteLine("\nMatriz");
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Matriz[i, j] = rnd.Next(20, 31);
                    Console.Write($"{Matriz[i, j]}\t");
                } Console.WriteLine();
            }

            int[] Suma = new int[columnas];
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Suma[j] += Matriz[i, j];
                }
            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < Suma.Length; i++) Console.Write($"{Suma[i]}\t");

            Console.ReadKey();
        }
    }
}