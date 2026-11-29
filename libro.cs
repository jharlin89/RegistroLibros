namespace TareaLibros
{
    public class Libros
    {
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public int Anio { get; set; }
        public string Editorial { get; set; } = string.Empty;
        public int NumeroPaginas { get; set; }

        public Libros()
        {
        }

        public Libros(string codigo, string titulo, string autor, int anio, string editorial, int numeroPaginas)
        {
            Codigo = codigo;
            Titulo = titulo;
            Autor = autor;
            Anio = anio;
            Editorial = editorial;
            NumeroPaginas = numeroPaginas;
        }

        public string Formatear(int numero)
        {
            return $"Libro {numero}\n" +
                   $"Codigo: {Codigo}\n" +
                   $"Titulo: {Titulo}\n" +
                   $"Autor: {Autor}\n" +
                   $"Anio: {Anio}\n" +
                   $"Editorial: {Editorial}\n" +
                   $"Numero de paginas: {NumeroPaginas}\n";
        }
    }
}
