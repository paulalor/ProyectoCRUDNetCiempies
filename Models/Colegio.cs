using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Colegio
{
    public long Id { get; set; }

    public string NombreColegio { get; set; } = null!;

    public long FkZona { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<ColegioJornadum> ColegioJornada { get; set; } = new List<ColegioJornadum>();

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual Zona? FkZonaNavigation { get; set; } = null!;
}
