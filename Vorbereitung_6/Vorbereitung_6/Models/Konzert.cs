using System;
using System.Collections.Generic;

namespace Vorbereitung_6.Models;

public partial class Konzert
{
    public int KonzertId { get; set; }

    public string Kuenstler { get; set; } = null!;

    public string Ort { get; set; } = null!;

    public DateOnly Datum { get; set; }

    public decimal TicketPreisChf { get; set; }

    public bool Ausverkauft { get; set; }
}
