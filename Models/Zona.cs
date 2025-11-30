using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Zona
{
    public long Id { get; set; }

    public string CodZona { get; set; } = null!;

    public string NombreZona { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool? Activa { get; set; }

    public virtual ICollection<Colegio> Colegios { get; set; } = new List<Colegio>();

    public virtual ICollection<Jornada> Jornada { get; set; } = new List<Jornada>();

    public virtual ICollection<Monitore> Monitores { get; set; } = new List<Monitore>();

    public virtual ICollection<Ruta> Ruta { get; set; } = new List<Ruta>();
}
