using System;
using System.Collections.Generic;

namespace Labb3Skola.Models;

public partial class Kurser
{
    public int KursId { get; set; }

    public string Kursnamn { get; set; } = null!;

    public virtual ICollection<ElevBetyg> ElevBetygs { get; set; } = new List<ElevBetyg>();
}
