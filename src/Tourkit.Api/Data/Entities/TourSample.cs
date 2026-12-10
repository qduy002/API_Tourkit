using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class TourSample
{
    public int Id { get; set; }

    public string? TourCode { get; set; }

    public string? Title { get; set; }

    public string? FlightItinerary { get; set; }

    public DateTime BookingDate { get; set; }

    public DateTime DepartureDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? Services { get; set; }

    public short Status { get; set; }

    public short NumerOfSlots { get; set; }

    public decimal PricePerSlot { get; set; }

    public int? TypeCommissionAdults { get; set; }

    public decimal? CommissionAdults { get; set; }

    public decimal? PriceChilds { get; set; }

    public int? TypeCommissionChilds { get; set; }

    public decimal? CommissionChilds { get; set; }

    public decimal? PriceBaby { get; set; }

    public int? TypeCommissionBaby { get; set; }

    public decimal? CommissionBaby { get; set; }

    public byte? Transportation { get; set; }

    public DateTime BookingDays { get; set; }

    public string? Notes { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public int? TourType { get; set; }

    public string? PlacePickup { get; set; }

    public string? PlacePickdown { get; set; }

    public string? FileUpload { get; set; }

    public string? TermsNote { get; set; }

    public string? MarketId { get; set; }

    public string? TourGuide { get; set; }

    public int? ReversationTime { get; set; }

    public string? TypeOf { get; set; }

    public int? ExchangeRateId { get; set; }

    public int? PlacePickUpVehicle { get; set; }

    public int? PlacePickDownVehicle { get; set; }

    public string? PlacePickUpVehicleGo { get; set; }

    public string? PlacePickDownVehicleBack { get; set; }

    public string? IdsNguoiTheoDoi { get; set; }

    public string? LinkItinerarys { get; set; }

    public int? StatusCloseTour { get; set; }

    public string? CarSeat { get; set; }

    public int? OversoldSeats { get; set; }

    public decimal? TourPrice { get; set; }

    public decimal? Discount { get; set; }

    public string? TermsNoteEnglish { get; set; }

    public string? AvatarSchedule { get; set; }

    public decimal? PriceChildsSmall { get; set; }

    public int? TypeCommissionChildsSmall { get; set; }

    public decimal? CommissionChildsSmall { get; set; }

    public int? ParentTourIdFromPricing { get; set; }
}
