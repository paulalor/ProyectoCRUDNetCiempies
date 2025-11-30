using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Estudiante
{
    public long Id { get; set; }

    public string? TipoId { get; set; }
 
    public string NumId { get; set; } = null!;

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Sexo { get; set; }

    public string? Direccion { get; set; }

    public string? Curso { get; set; }

    public string? Eps { get; set; }

    public string? Discapacidad { get; set; }

    public string? Etnia { get; set; }

    public string NombreAcudiente { get; set; } = null!;

    public string TelefonoAcudiente { get; set; } = null!;

    public string? DireccionAcudiente { get; set; }

    public string? EmailAcudiente { get; set; }

    public long FkColegio { get; set; }

    public long FkJornada { get; set; }

    public long? FkRuta { get; set; }

    public DateOnly? FechaInscripcion { get; set; }

    /// <summary>
    /// ACTIVA, SUSPENDIDA, FINALIZADA
    /// </summary>
    public string? EstadoInscripcion { get; set; } = null!;

    public string? ObservacionesInscripcion { get; set; }

    public DateOnly? FechaRegistro { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual Colegio? FkColegioNavigation { get; set; } = null!;

    public virtual Jornada? FkJornadaNavigation { get; set; } = null!;

    public virtual Ruta? FkRutaNavigation { get; set; }
}
