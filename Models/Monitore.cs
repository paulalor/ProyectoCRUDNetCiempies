using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Monitore
{
    public long Id { get; set; }

    public long FkUsuario { get; set; }

    public long FkZona { get; set; }

    public long FkJornada { get; set; }

    public DateOnly FechaAsignacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual Jornada FkJornadaNavigation { get; set; } = null!;

    public virtual Usuario FkUsuarioNavigation { get; set; } = null!;

    public virtual Zona FkZonaNavigation { get; set; } = null!;
}
