using System;
using System.Collections.Generic;

namespace Modelos;

public partial class Puesto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int SectorId { get; set; }

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();

    public virtual Sector Sector { get; set; } = null!;
}
