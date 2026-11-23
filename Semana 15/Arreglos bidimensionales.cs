using System;
using System.Diagnostics.Eventing.Reader;

namespace Semana_15
{
    internal class Arreglos_bidimensionales
    {
        static void Main(string[] args)
        {
            //Para declarar un arreglo -> tipoDato[,] nombreArreglo = new tipoDato[#filas, #columnas]

            //Declaramos un arreglo bidimensional
            string[,] Estudiantes = new string[10, 4];

            int recuperacion = 0;

            //Cómo saber el tamaño del arreglo
            Console.WriteLine($"El tamaño del arreglo es: {Estudiantes.Length}");

            //Mostrar la cantidad de filas del arreglo
            Console.WriteLine($"La cantidad de filas es: {Estudiantes.GetLength(0)}");

            //Mostrar la cantidad de columnas del arreglo
            Console.WriteLine($"La cantidad de columnas es: {Estudiantes.GetLength(1)}");

            //Ingresamos datos del estudiante: Código - Nombre - Carrera - Mensualidad
            Estudiantes[0, 0] = "N00436532";
            Estudiantes[0, 1] = "Pedro Clavito";
            Estudiantes[0, 2] = "Ing. en Sistemas Computacionales";
            Estudiantes[0, 3] = "S/.854.75";
            Estudiantes[1, 0] = "N00654378";
            Estudiantes[1, 1] = "María Marita";
            Estudiantes[1, 2] = "Nutrición";
            Estudiantes[1, 3] = "S/.700.00";

            //Mostramos los datos del arreglo (Fila 0)
            Console.WriteLine($"\n{Estudiantes[0,0]} | {Estudiantes[0, 1]} | {Estudiantes[0, 2]} | {Estudiantes[0, 3]}");
            Console.WriteLine($"{Estudiantes[1,0]} | {Estudiantes[1, 1]} | {Estudiantes[1, 2]} | {Estudiantes[1, 3]}");

            //Recuperando la siguiente fila vacía
            for (int i = 0; i < Estudiantes.GetLength(0); i++)
            {
                //Condicional para evaluar que la fila esté vacía
                if (Estudiantes[i, 0] == null)
                {
                    recuperacion = i;
                    break;
                }
            }

            Console.WriteLine($"\nEl índice {recuperacion} está vacío.");
        }
    }
}