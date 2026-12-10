using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class Provider
{
    public int Id { get; set; }

    public string ProviderName { get; set; } = null!;

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Note { get; set; }

    public string? Logo { get; set; }

    public int? Rate { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public short? Status { get; set; }

    public string? Country { get; set; }

    public string? City { get; set; }

    public string? Website { get; set; }

    public int? ClassHotelId { get; set; }

    public int? HtTypeId { get; set; }

    public string? ContactPersonInformation { get; set; }

    public string? PhoneContact { get; set; }

    public string? EmailContact { get; set; }

    public string? ProviderCode { get; set; }

    public string? BankUserName { get; set; }

    public string? BankUserAccount { get; set; }

    public string? BankName { get; set; }

    public string? FileUpload { get; set; }

    public string? DataServices { get; set; }

    public string? TaxCode { get; set; }

    public string? MarketId { get; set; }

    public int? CarType { get; set; }

    public string? BuildYear { get; set; }

    public string? Linkpolicy { get; set; }

    public DateOnly? Birthday { get; set; }

    public int? Gender { get; set; }

    public int? Frequency { get; set; }

    public string? Skill { get; set; }

    public string? Languages { get; set; }

    public string? Avatar { get; set; }
}
