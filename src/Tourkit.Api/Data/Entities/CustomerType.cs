using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class CustomerType
{
    public int Id { get; set; }

    public string? CtName { get; set; }

    public int? Status { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public int? NumberSort { get; set; }

    public bool? AllowUpdate { get; set; }

    public bool? AllowDelete { get; set; }

    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
