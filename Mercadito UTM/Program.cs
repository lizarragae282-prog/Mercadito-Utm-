using System;
using System.Collections.Generic;
using System.Threading;
using MercaditoUTM.Src.core.entities;
using MercaditoUTM.Src.core.interfaces;
using MercaditoUTM.Src.application;
using Microsoft.Extensions.DependencyInjection;

namespace MercaditoUTM
{
    class Program
    {
        static void Main(string[] args)
        {
            // Setup Dependency Injection
            var serviceProvider = new ServiceCollection()
                .AddSingleton<IConsultarProductos, ProductService>()
                .BuildServiceProvider();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Cargando base de datos...");
            Thread.Sleep(1500); // Simulate loading delay
            Console.ResetColor();

            // Resolve the service
            var productService = serviceProvider.GetService<IConsultarProductos>();

            if (productService == null)
            {
                Console.WriteLine("Error: No se pudo resolver el servicio IConsultarProductos.");
                return;
            }

            List<Articulo> articulos = productService.ObtenerTodos();

            Console.WriteLine("╔═════════════════════╦════════════════════════════════╦═══════════════╦═════════════════╦══════════════════╦════════════╗");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("║       Nombre        ║          Descripción           ║     Marca     ║      Modelo     ║       SKU        ║   Precio   ║");
            Console.ResetColor();
            Console.WriteLine("╠═════════════════════╬════════════════════════════════╬═══════════════╬═════════════════╬══════════════════╬════════════╣");

            foreach (var articulo in articulos)
            {
                Console.Write("║ ");
                Console.Write(String.Format("{0,-19}", articulo.Nombre));
                Console.Write(" ║ ");
                Console.Write(String.Format("{0,-30}", articulo.Descripcion));
                Console.Write(" ║ ");
                Console.Write(String.Format("{0,-13}", articulo.Marca));
                Console.Write(" ║ ");
                Console.Write(String.Format("{0,-15}", articulo.Modelo));
                Console.Write(" ║ ");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write(String.Format("{0,-16}", articulo.SKU));
                Console.ResetColor();
                Console.Write(" ║ ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(String.Format("{0,10:C}", articulo.Precio) + " ║");
                Console.ResetColor();
            }

            Console.WriteLine("╚═════════════════════╩════════════════════════════════╩═══════════════╩═════════════════╩══════════════════╩════════════╝");
        }
    }
}
