using System;

namespace TareaLibros
{
    class PruebaLibrosRD
    {
        static void Main(string[] args)
        {
            Libros[] catalogo = new Libros[5];
for (int i = 0; i < catalogo.Length; i++)
{
    Console.WriteLine("\n===== LIBRO " + (i + 1) + " =====");

    Console.Write("Código: ");
    string codigo = Console.ReadLine() ?? "";

    Console.Write("Título: ");
    string titulo = Console.ReadLine() ?? "";

    Console.Write("Autor: ");
    string autor = Console.ReadLine() ?? "";

    Console.Write("Año: ");
    int anio = int.Parse(Console.ReadLine() ?? "0");

    Console.Write("Editorial: ");
    string editorial = Console.ReadLine() ?? "";

    Console.Write("Número de páginas: ");
    int paginas = int.Parse(Console.ReadLine() ?? "0");

    catalogo[i] = new Libros(
        codigo, titulo, autor, anio, editorial, paginas
    );
}

            catalogo[0] = new Libros(
                "RD-001",
                "Las calles de La Romana",
                "Alfonso Trinidad",
                2008,
                "Ayuntamiento Municipal de La Romana",
                180
            );

            catalogo[1] = new Libros(
                "RD-002",
                "Historia Constitucional Dominicana",
                "Wenceslao Vega B.",
                2022,
                "Tribunal Constitucional / Editora Búho",
                450
            );

            catalogo[2] = new Libros(
                "RD-003",
                "Historia del pueblo dominicano",
                "Franklin Franco",
                2009,
                "Ediciones Taller",
                512
            );

            catalogo[3] = new Libros(
                "RD-004",
                "Derecho constitucional dominicano",
                "Jorge Prats",
                2016,
                "Editora Corripio",
                390
            );

            catalogo[4] = new Libros(
                "RD-005",
                "Historia del derecho dominicano",
                "Wenceslao Vega",
                2012,
                "Amigo del Hogar",
                340
            );

            for (int i = 0; i < catalogo.Length; i++)
            {
                Console.WriteLine(catalogo[i].Formatear(i + 1));
            }
        }
    }
}
