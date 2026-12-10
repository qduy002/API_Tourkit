using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class Tour
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? TourCode { get; set; }

    public DateTime? BookingDate { get; set; }

    public DateTime? DepartureDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Services { get; set; }

    public byte TourType { get; set; }

    public short Status { get; set; }

    public int? ChangeTour { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public string? PhanThu { get; set; }

    public DateTime? PaidDate { get; set; }

    public string? MaYeuCau { get; set; }

    public decimal? SoLuong { get; set; }

    public string? LoaiHinh { get; set; }

    public string? GoiDichVu { get; set; }

    public int? AmountAdults { get; set; }

    public int? AmountChildren { get; set; }

    public decimal? TienChuaPhuThu { get; set; }

    public int? NguoiPhuTrach { get; set; }

    public DateTime? NgayDenHanTt { get; set; }

    public int? IsGhiNhanDongTien { get; set; }

    public int? KichBanId { get; set; }

    public int? ChiTietKichBanId { get; set; }

    public string IdsNguoiTheoDoi { get; set; } = null!;

    public string? FileUpload { get; set; }

    public int? StatusComission { get; set; }

    public int? BookingTicketId { get; set; }

    public string? TermsNote { get; set; }

    public int? MarketId { get; set; }

    public string? FileAnhLogo { get; set; }

    public int? StatusCloseTour { get; set; }

    public int? ParentId { get; set; }

    public string? TypeOf { get; set; }

    public int? ExchangeRateId { get; set; }

    public string? QuoteSample { get; set; }

    public DateTime? DateImportant { get; set; }

    public string? CheckList { get; set; }

    public DateTime? DateClosedComission { get; set; }

    public string? TermsNoteEnglish { get; set; }

    public string? ManagerIds { get; set; }

    public int? TypeAirLineTicket { get; set; }

    public TimeOnly? DepartureTime { get; set; }

    public TimeOnly? EndTime { get; set; }
}
