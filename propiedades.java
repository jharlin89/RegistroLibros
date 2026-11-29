Java
public class Libros {
    private String codigo;
    private String titulo;
    private String autor;
    private int anio;
    private String editorial;
    private int numeroPaginas;

    public Libros() {
    }

    public Libros(String codigo, String titulo, String autor, int anio, String editorial, int numeroPaginas) {
        this.codigo = codigo;
        this.titulo = titulo;
        this.autor = autor;
        this.anio = anio;
        this.editorial = editorial;
        this.numeroPaginas = numeroPaginas;
    }

    public String getCodigo() {
        return codigo;
    }

    public void setCodigo(String codigo) {
        this.codigo = codigo;
    }

    public String getTitulo() {
        return titulo;
    }

    public void setTitulo(String titulo) {
        this.titulo = titulo;
    }

    public String getAutor() {
        return autor;
    }

    public void setAutor(String autor) {
        this.autor = autor;
    }

    public int getAnio() {
        return anio;
    }

    public void setAnio(int anio) {
        this.anio = anio;
    }

    public String getEditorial() {
        return editorial;
    }

    public void setEditorial(String editorial) {
        this.editorial = editorial;
    }

    public int getNumeroPaginas() {
        return numeroPaginas;
    }

    public void setNumeroPaginas(int numeroPaginas) {
        this.numeroPaginas = numeroPaginas;
    }

    public String formatear(int numero) {
        return "Libro " + numero + "\n"
                + "Codigo: " + codigo + "\n"
                + "Titulo: " + titulo + "\n"
                + "Autor: " + autor + "\n"
                + "Anio: " + anio + "\n"
                + "Editorial: " + editorial + "\n"
                + "Numero de paginas: " + numeroPaginas + "\n";
    }
}
