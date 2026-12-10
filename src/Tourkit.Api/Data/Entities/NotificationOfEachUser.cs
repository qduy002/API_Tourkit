using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class NotificationOfEachUser
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string? Content { get; set; }

    public int? InsUid { get; set; }

    public int? TypeOfNotification { get; set; }

    public string? ReferenceCode { get; set; }

    public int? ReferenceId { get; set; }

    public int? IsRead { get; set; }

    public DateTime? InsDttm { get; set; }

    public int? TourType { get; set; }

    public int? TourStatus { get; set; }

    public int? CheckApproval { get; set; }

    public int? UpdUid { get; set; }

    public DateTime? UpdDttm { get; set; }

    public string? PushBody { get; set; }
}
