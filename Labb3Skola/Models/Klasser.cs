#nullable disable
using System;
using System.Collections.Generic;

namespace Labb3Skola.Models;

public partial class Klasser
{
    public int KlassId { get; set; }

    public string Klassnamn { get; set; }

    public int AnsvarigLarareId { get; set; }

    public virtual Personal AnsvarigLarare { get; set; }

    public virtual ICollection<Elever> Elevers { get; set; } = new List<Elever>();
}