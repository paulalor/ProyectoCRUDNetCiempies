using System;
using System.Collections.Generic;

namespace EjemploBD.Models;

public partial class Asistencia
{
    public long Id { get; set; }

    public long FkEstudiante { get; set; }

    public long FkColegio { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraRegistro { get; set; }

    /// <summary>
    /// IDA, REGRESO
    /// </summary>
    public string TipoRecorrido { get; set; } = null!;

    /// <summary>
    /// PRESENTE, AUSENTE, JUSTIFICADO
    /// </summary>
    public string? EstadoAsistencia { get; set; } = null!;

    public string? Observaciones { get; set; }

    public long FkMonitor { get; set; }

    public virtual Colegio? FkColegioNavigation { get; set; } = null!;

    public virtual Estudiante? FkEstudianteNavigation { get; set; } = null!;

    public virtual Monitore? FkMonitorNavigation { get; set; } = null!;
}
