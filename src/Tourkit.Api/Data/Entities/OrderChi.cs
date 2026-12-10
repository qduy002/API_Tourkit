using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class OrderChi
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProviderId { get; set; }

    public int ServiceId { get; set; }

    public decimal? TotalChi { get; set; }

    public decimal? Coc { get; set; }

    public int? Status { get; set; }

    public DateTime? InsDttm { get; set; }

    public int? CheckEmail { get; set; }

    public decimal? ExpectedCost { get; set; }

    public decimal? Surcharge { get; set; }

    public decimal? Vat { get; set; }

    public byte? TypeService { get; set; }

    public int? SortNumber { get; set; }

    public string? ServiceCodeInTour { get; set; }

    public DateTime? TimeSendMailProvider { get; set; }

    public int? IndexDay { get; set; }

    public string? TitleDay { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public DateTime? UpdDttm { get; set; }

    public string? FileUpload { get; set; }

    public DateTime? DateSigned { get; set; }

    public string? NameSigned { get; set; }
}
