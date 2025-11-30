using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Jornada
{
    public long Id { get; set; }

    public string CodJornada { get; set; } = null!;

    public string NombreJornada { get; set; } = null!;

    public long FkZona { get; set; }

    public bool? Activa { get; set; }

    public virtual ICollection<ColegioJornadum> ColegioJornada { get; set; } = new List<ColegioJornadum>();

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual Zona FkZonaNavigation { get; set; } = null!;

    public virtual ICollection<Monitore> Monitores { get; set; } = new List<Monitore>();
}
