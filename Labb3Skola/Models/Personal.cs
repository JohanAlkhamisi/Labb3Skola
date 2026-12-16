using System;
using System.Collections.Generic;

namespace Labb3Skola.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Befattning { get; set; } = null!;

    public virtual ICollection<ElevBetyg> ElevBetygs { get; set; } = new List<ElevBetyg>();

    public virtual ICollection<Klasser> Klassers { get; set; } = new List<Klasser>();
}
