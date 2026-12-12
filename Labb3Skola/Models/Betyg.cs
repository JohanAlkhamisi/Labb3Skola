#nullable disable
using System;
using System.Collections.Generic;

namespace Labb3Skola.Models;

public partial class Betyg
{
    public int BetygId { get; set; }

    public int ElevId { get; set; }

    public int KursId { get; set; }

    public int LarareId { get; set; }

    public string Betygsvarde { get; set; }

    public DateTime Betygsdatum { get; set; }

    public virtual Elever Elev { get; set; }

    public virtual Kurser Kurs { get; set; }

    public virtual Personal Larare { get; set; }
}