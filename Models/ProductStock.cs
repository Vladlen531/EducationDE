using System;
using System.Collections.Generic;

namespace EducationDE.Models;

public partial class ProductStock
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public virtual Product Product { get; set; } = null!;
}
