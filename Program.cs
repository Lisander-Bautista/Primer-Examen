using System;
using System.Collections.Generic;

namespace Bella_Napoli
{
    class Program
    {
        static void Main(string[] args)
        {


            //--------------------> Declaracion de listas:
            List<string> tipos_pizzas = new List<string> { "Vegetariana", "No vegetariana" };
            List<List<String>> ingredientes = new List<List<string>>
            {
                new List<string>{"🫑  Pimiento", "🧊 Tofu"},
                new List<string>{"🍕 Peperoni", "🍖 Jamón", "🐟 Salmón"}
            };


            //--------------------> Bienvenida:
            Console.WriteLine("\n-----------------------> Bienvenido a la pizzeria Bella Napoli <-----------------------");


            //--------------------> Tipo de pizza:
            Console.WriteLine("Favor ingresar el numero de la pizza que desea elegir: \n");

            for (int id = 0; id < tipos_pizzas.Count; id++)
            {
                Console.WriteLine($"{id + 1}. {tipos_pizzas[id]}");
            }

            int eleccion_tipos_pizzas = int.Parse(Console.ReadLine()!) - 1;
            Console.WriteLine($"\nGracias por seleccionar el tipo de su pizza la cual es: {tipos_pizzas[eleccion_tipos_pizzas]}. \n");


            //--------------------> Ingredientes:
            Console.WriteLine("Favor ingresar el numero del ingrediente que desea elegir: \n");

            for (int id = 0; id < ingredientes[eleccion_tipos_pizzas].Count; id++)
            {
                Console.WriteLine($"{id + 1}. {ingredientes[eleccion_tipos_pizzas][id]}.");
            }
            int eleccion_ingredientes = int.Parse(Console.ReadLine()!) - 1;


            //--------------------> Factura:
            Console.WriteLine($"\nFACTURA:\n{new string('-', 60)}\nLa pizza que usted selecciono es de tipo: {tipos_pizzas[eleccion_tipos_pizzas]}. \nY los ingredientes de esta son: 🧀 Mozzarella, 🍅 Tomate y {ingredientes[eleccion_tipos_pizzas][eleccion_ingredientes]}. \n");

        }
    }
}