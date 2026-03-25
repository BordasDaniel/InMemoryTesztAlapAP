using System;
using System.Collections.Generic;

namespace InMemoryTesztAlapAPI.Models;

public partial class Talalkozo
{
    public int Id { get; set; }

    public string Megnevezes { get; set; } = null!;

    public DateTime Kezdes { get; set; }

    public int Hossz { get; set; }

    public string Helyszin { get; set; } = null!;
}
