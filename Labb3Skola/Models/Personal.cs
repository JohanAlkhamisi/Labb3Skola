#nullable disable
using System;
using System.Collections.Generic;

namespace Labb3Skola.Models;

public partial class Personal
{
    public int PersonalId { get; set; }

    public string Fornamn { get; set; }

    public string Efternamn { get; set; }

    public string Befattning { get; set; }

    public virtual ICollection<Betyg> Betygs { get; set; } = new List<Betyg>();

    public virtual ICollection<Klasser> Klassers { get; set; } = new List<Klasser>();
}