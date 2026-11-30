
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Libros[] libros = new Libros[5];

        Console.WriteLine("================================");
        Console.WriteLine("       REGISTRO DE LIBROS");
        Console.WriteLine("================================");

        for (int i = 0; i < libros.Length; i++)
        {
            Console.WriteLine("\nIngrese los datos del Libro " + (i + 1));

            libros[i] = new Libros();

            Console.Write("Codigo: ");
            libros[i].Codigo = Console.ReadLine() ?? "";

            Console.Write("Titulo: ");
            libros[i].Titulo = Console.ReadLine() ?? "";

            Console.Write("Autor: ");
            libros[i].Autor = Console.ReadLine() ?? "";

            Console.Write("Año: ");
            libros[i].Año = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Editorial: ");
            libros[i].Editorial = Console.ReadLine() ?? "";

            Console.Write("Numero de paginas: ");
            libros[i].NumeroPaginas = int.Parse(Console.ReadLine() ?? "0");
        }

        Console.WriteLine("\n================================");
        Console.WriteLine("       LIBROS REGISTRADOS");
        Console.WriteLine("================================");

        string ruta = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Libros.txt"
        );

        using (StreamWriter archivo = new StreamWriter(ruta))
        {
            for (int i = 0; i < libros.Length; i++)
            {
                Console.WriteLine("\nLibro " + (i + 1));
                Console.WriteLine("Codigo: " + libros[i].Codigo);
                Console.WriteLine("Titulo: " + libros[i].Titulo);
                Console.WriteLine("Autor: " + libros[i].Autor);
                Console.WriteLine("Año: " + libros[i].Año);
                Console.WriteLine("Editorial: " + libros[i].Editorial);
                Console.WriteLine("Numero de paginas: " + libros[i].NumeroPaginas);

                archivo.WriteLine("Libro " + (i + 1));
                archivo.WriteLine("Codigo: " + libros[i].Codigo);
                archivo.WriteLine("Titulo: " + libros[i].Titulo);
                archivo.WriteLine("Autor: " + libros[i].Autor);
                archivo.WriteLine("Año: " + libros[i].Año);
                archivo.WriteLine("Editorial: " + libros[i].Editorial);
                archivo.WriteLine("Numero de paginas: " + libros[i].NumeroPaginas);
                archivo.WriteLine("--------------------------------");
            }
        }

        Console.WriteLine("\nArchivo guardado correctamente.");
        Console.WriteLine("Ruta del archivo:");
        Console.WriteLine(ruta);

        Console.WriteLine("\nPresione una tecla para salir.");
        Console.ReadKey();
    }
}
