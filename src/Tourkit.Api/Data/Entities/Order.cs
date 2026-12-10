using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class Order
{
    public int Id { get; set; }

    public int? TourId { get; set; }

    public int? BookingType { get; set; }

    public int? CustomerId { get; set; }

    public decimal? TotalThuMoney { get; set; }

    public decimal? TotalChiMoney { get; set; }

    public int? Status { get; set; }

    public int? InsUid { get; set; }

    public DateTime? InsDttm { get; set; }

    public int? AudUid { get; set; }

    public DateTime? AudDttm { get; set; }

    public int? IsGhiNhanDongTien { get; set; }

    public decimal? TotalChiMoneySale { get; set; }

    public decimal? TotalChiDkMoneySale { get; set; }

    public int? UpdUid { get; set; }

    public DateTime? UpdDttm { get; set; }

    public decimal? TotalRevenueRoot { get; set; }

    public decimal? TotalRefund { get; set; }

    public decimal? ApprovedRevenue { get; set; }

    public decimal? UnapprovedRevenue { get; set; }

    public decimal? ApprovedSpent { get; set; }

    public decimal? UnapprovedSpent { get; set; }

    public decimal? TotalSpentRoot { get; set; }

    public decimal? ApprovedRevenueSingle { get; set; }

    public decimal? ApprovedSpentSingle { get; set; }
}
