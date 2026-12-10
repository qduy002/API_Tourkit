using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class Customer
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? GenDer { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public byte? IdType { get; set; }

    public string? IdNumber { get; set; }

    public byte? IdStatus { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public byte? Status { get; set; }

    public decimal? TempBalance { get; set; }

    public DateOnly? Birthday { get; set; }

    public string? Note { get; set; }

    public int? CustomerTypeId { get; set; }

    public int? CustomerSourceId { get; set; }

    public string? Ctv { get; set; }

    public string? Image { get; set; }

    public string? ImageV2 { get; set; }

    public string? DataServices { get; set; }

    public string? LinkFb { get; set; }

    public string? MarketId { get; set; }

    public int? City { get; set; }

    public string? CustomerCode { get; set; }

    public DateOnly? LicenseDate { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public string? IdsNguoiTheoDoi { get; set; }

    public string? CustomerTaxCode { get; set; }

    public int? CustomerGroupId { get; set; }

    public string? Signature { get; set; }

    public int? LeadCustomerId { get; set; }

    public int? TrashStatus { get; set; }

    public string? TagCustomer { get; set; }

    public int? IdCreator { get; set; }

    public string? CustomerUnitName { get; set; }

    public int? InitialCustomerTypeId { get; set; }

    public string? PancakeCustomerId { get; set; }

    public string? ResponseDataJson { get; set; }

    public int? Rank { get; set; }

    public virtual CustomerSource? CustomerSource { get; set; }

    public virtual CustomerType? CustomerType { get; set; }
}
