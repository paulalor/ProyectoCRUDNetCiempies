using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Ruta
{
    public long Id { get; set; }

    public string NombreRuta { get; set; } = null!;

    /// <summary>
    /// IDA, REGRESO
    /// </summary>
    public string TipoRuta { get; set; } = null!;

    public long FkZona { get; set; }

    public bool? Activa { get; set; }

    public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

    public virtual Zona? FkZonaNavigation { get; set; } = null!;
}
