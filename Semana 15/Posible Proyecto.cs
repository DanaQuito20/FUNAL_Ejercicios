using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_15
{
    internal class Posible_Proyecto
    {
        static void Main(string[] args)
        {
            //Programa que nos permita:
            //1. Registrar producto
            //2. Modificar producto
            //3. Eliminar producto
            //4. Listar producto
            //5. Salir

            int opcion = 0;

            //Configuramos la ER
            do
            {
                opcion = Utilitario.MenuOpcion();
            } while (opcion != 4);
            Funcional.FuncionMenu(opcion);
        }
    }
}