using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class TourSeller
{
    public int Id { get; set; }

    public int TourId { get; set; }

    public int UserId { get; set; }

    /// <summary>
    /// 1 active, 4: xoa
    /// </summary>
    public short Status { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }
}
