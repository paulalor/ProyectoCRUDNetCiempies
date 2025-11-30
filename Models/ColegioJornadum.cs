using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class ColegioJornadum
{
    public long Id { get; set; }

    public long FkColegio { get; set; }

    public long FkJornada { get; set; }

    public bool? Activa { get; set; }

    public virtual Colegio FkColegioNavigation { get; set; } = null!;

    public virtual Jornada FkJornadaNavigation { get; set; } = null!;
}
