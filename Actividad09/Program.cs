using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            Dictionary<int, (string categoria, string nombre, string marca, double precio)> productos = new Dictionary<int, (string, string, string, double)>();
            do
            {
                Console.Clear();
                Console.WriteLine("1. Agregar producto");
                Console.WriteLine("2. Eliminar producto");
                Console.WriteLine("3. Desplegar listado de productos");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            Console.Clear();
                            Console.Write("INGRESE EL CÓDIGO DEL PRODUCTO: ");
                            int codigo = int.Parse(Console.ReadLine());
                            Console.Write("INGRESE LA CATEGORÍA DEL PRODUCTO: ");
                            string categoria = Console.ReadLine();
                            Console.Write("INGRESE EL NOMBRE DEL PRODUCTO: ");
                            string nombre = Console.ReadLine();
                            Console.Write("INGRESE LA MARCA DEL PRODUCTO: ");
                            string marca = Console.ReadLine();
                            Console.WriteLine("INGRESE EL PRECIO DEL PRODUCTO: ");
                            double precio = double.Parse(Console.ReadLine());
                            productos.Add(codigo, (categoria, nombre, marca, precio));
                            Console.WriteLine("\nProducto ingresado exitosamente, presione cualquier tecla para continuar");
                            Console.ReadKey();
                            break;
                        case 2:
                            Console.Clear();
                            Console.WriteLine("INGRESE EL CÓDIGO DE PRODUCTO A ELIMINAR: ");
                            int id = int.Parse(Console.ReadLine());
                            productos.Remove(id);
                            Console.WriteLine("\nProducto eliminiado con éxito. Presione cualquier tecla para continuar");
                            Console.ReadKey();
                            break;
                        case 3:
                            Console.Clear();
                            Console.WriteLine("+++ LISTA DE PRODUCTOS +++");
                            foreach (var item in productos)
                            {
                                Console.WriteLine($"Código: {item.Key}  Categoría: {item.Value.categoria}  Nombre: {item.Value.nombre}  Marca: {item.Value.marca},  Precio: {item.Value.precio}");
                            }
                            Console.ReadKey();
                            break;
                        case 4:
                            Console.WriteLine("Gracias por utilizar el programa");
                            break;
                        default:
                            Console.WriteLine("Error debe seleccionar una opcion válida");
                            Console.ReadKey();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Error, debe ingresar un numero entero. Presione cualquier letra para continuar");
                    Console.ReadKey();

                }

            }
            while (opcion != 0);
        }
    }
}
