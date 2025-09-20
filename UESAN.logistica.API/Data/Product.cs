using System;
using System.Collections.Generic;

namespace UESAN.logistica.API.Data;

public partial class Product
{
    public int Id { get; set; }

    public string? Description { get; set; }

    public decimal? UnidPrices { get; set; }
}
