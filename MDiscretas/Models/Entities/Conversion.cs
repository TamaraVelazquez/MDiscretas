using System;
using System.Collections.Generic;

namespace MDiscretas.Models.Entities;

public partial class Conversion
{
    public int Id { get; set; }

    public int Ndecimal { get; set; }

    public string Nconvertido { get; set; } = null!;

    public string Tipoconversion { get; set; } = null!;
}
