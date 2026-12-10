using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class NReceiptVoucher
{
    public int Id { get; set; }

    public int? OrderChiId { get; set; }

    public string? VoucherCode { get; set; }

    public string? VoucherTitle { get; set; }

    public DateTime? VoucherDttm { get; set; }

    public string? PaymentMethod { get; set; }

    public int? IdPaymentMethod { get; set; }

    public decimal? PaymentMoney { get; set; }

    public string? ReceiverName { get; set; }

    public string? Address { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Note { get; set; }

    public short? Status { get; set; }

    public int? InsUid { get; set; }

    public DateTime? InsDttm { get; set; }

    public int? AudUid { get; set; }

    public DateTime? AudDttm { get; set; }

    public string? Partner { get; set; }

    public int? OrderProviderMoneyId { get; set; }

    public int? LoaiPhieuChi { get; set; }

    public string? BankUserName { get; set; }

    public string? BankUserNumber { get; set; }

    public string? BankName { get; set; }

    public string? FileUpload { get; set; }

    public int? TrangThaiChi { get; set; }

    public int? OrderId { get; set; }

    public string? IdsNguoiTheoDoi { get; set; }

    public decimal? PreReceipt { get; set; }

    public string? Remark { get; set; }

    public string? UserApproveDepartment { get; set; }

    public string? IdUserSign { get; set; }

    public int? StatusClose { get; set; }

    public string? IdsFollower { get; set; }

    public int? TourGuideId { get; set; }

    public int? IsGhiNhanDongTien { get; set; }

    public int? ParentId { get; set; }

    public bool? IsFundDeduction { get; set; }

    public decimal? TotalMoneyByChilds { get; set; }
}
