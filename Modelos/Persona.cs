using System;
using System.Collections.Generic;

namespace Modelos;

public partial class Persona
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public int PuestoId { get; set; }

    public virtual Puesto Puesto { get; set; } = null!;
}
