using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class TourCustomer
{
    public int Id { get; set; }

    public int? TourId { get; set; }

    public DateTime? BookingDate { get; set; }

    public int? CustomerId { get; set; }

    /// <summary>
    /// 1: tour le, 2: tour mau
    /// </summary>
    public byte? BookingType { get; set; }

    public decimal? UpfrontAmount { get; set; }

    public decimal? PricePerSlot { get; set; }

    public int? Quantity { get; set; }

    public int? ChildsAge { get; set; }

    public decimal? PriceChilds { get; set; }

    public int? AmountChildren { get; set; }

    public decimal? PriceBaby { get; set; }

    public int? QuantityBaby { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public byte? Status { get; set; }

    public bool? IsMainContact { get; set; }

    public string? Partner { get; set; }

    public string? Note { get; set; }

    public string? PlacePickup { get; set; }

    public string? PlacePickdown { get; set; }

    public string? DataServices { get; set; }

    public string? NoteChilds { get; set; }

    public string? NoteBaby { get; set; }

    public decimal? Surcharge { get; set; }

    public decimal? ChildsSurcharge { get; set; }

    public decimal? BabySurcharge { get; set; }

    public decimal? Discount { get; set; }

    public decimal? DiscountChilds { get; set; }

    public decimal? DiscountBaby { get; set; }

    public decimal? Comission { get; set; }

    public decimal? ComissionChilds { get; set; }

    public decimal? ComissionBaby { get; set; }

    public string? Signature { get; set; }

    public string? ReservationCode { get; set; }

    public DateTime? TimeRemaining { get; set; }

    public DateTime? DateReception { get; set; }

    public DateTime? DateFingerprinting { get; set; }

    public string? SignatureXndv { get; set; }

    public string? SeatSelected { get; set; }

    public int? IdTaagency { get; set; }

    public int? IdPaymentMethod { get; set; }

    public DateTime? DateSignature { get; set; }

    public int? IdBranch { get; set; }

    public int? BookingTicketId { get; set; }

    public DateTime? TimeSendMailCustomer { get; set; }

    public string? CodeTaagency { get; set; }

    public decimal? PriceChildSmall { get; set; }

    public int? AmountChildrenSmall { get; set; }

    public string? NoteChildsSmall { get; set; }

    public decimal? ChildsSurchargeSmall { get; set; }

    public decimal? DiscountChildsSmall { get; set; }

    public decimal? ComissionChildsSmall { get; set; }

    public string? UsersConfirmRate { get; set; }

    public int? QuantityOld { get; set; }

    public int? QuantityBabyOld { get; set; }

    public int? AmountChildrenOld { get; set; }

    public int? AmountChildrenSmallOld { get; set; }
}
