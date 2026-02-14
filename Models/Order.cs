using System;
using System.Collections.Generic;

namespace EducationDE.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public int StatusId { get; set; }

    public int AddressId { get; set; }

    public string? OrderCode { get; set; }

    public DateTime? OrderDate { get; set; }

    public DateTime? IssueDate { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
