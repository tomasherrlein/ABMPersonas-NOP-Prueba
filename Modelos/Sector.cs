using System;
using System.Collections.Generic;

namespace Modelos;

public partial class Sector
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Puesto> Puestos { get; set; } = new List<Puesto>();
}
