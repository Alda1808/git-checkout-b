public class Usuario
{          // Clave primaria (solo interna)
    public string Nombre { get; set; }
    public string Codigo { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public string Estado { get; set; }

    // Relación con préstamos
    public ICollection<Prestamo> Prestamos { get; set; }
}