using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Usuario
{
    public long Id { get; set; }

    public string? TipoId { get; set; }

    public string NumId { get; set; } = null!;

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public string Email { get; set; } = null!;

    /// <summary>
    /// Encriptada con BCrypt
    /// </summary>
    public string Contrasena { get; set; } = null!;

    /// <summary>
    /// ADMINISTRADOR, ENCARGADO, MONITOR
    /// </summary>
    public string Rol { get; set; } = null!;

    public bool? Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Monitore? Monitore { get; set; }
}
