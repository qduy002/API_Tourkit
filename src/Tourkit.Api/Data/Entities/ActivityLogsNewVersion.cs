using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class ActivityLogsNewVersion
{
    public long Id { get; set; }

    public string? LogName { get; set; }

    public string? Description { get; set; }

    public string? SubjectType { get; set; }

    public string? Event { get; set; }

    public long? SubjectId { get; set; }

    public string? CauserType { get; set; }

    public long? CauserId { get; set; }

    public string? Properties { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public DateTime? UpdDttm { get; set; }

    public string? OldData { get; set; }

    public string? NewData { get; set; }
}
