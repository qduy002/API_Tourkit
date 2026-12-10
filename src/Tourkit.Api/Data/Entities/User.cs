using System;
using System.Collections.Generic;

namespace Tourkit.Api.Data.Entities;

public partial class User
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public string? UserName { get; set; }

    public string? Password { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool? IsFullPermission { get; set; }

    public int? Status { get; set; }

    public DateTime? InsDttm { get; set; }

    public DateTime? UpdDttm { get; set; }

    public int? InsUid { get; set; }

    public int? UpdUid { get; set; }

    public int? AudVer { get; set; }

    public DateTime? NgaySinh { get; set; }

    public string? Noisinh { get; set; }

    public string? Cccd { get; set; }

    public DateTime? NgayCap { get; set; }

    public string? NoiCap { get; set; }

    public bool? HonNhan { get; set; }

    public string? QuocTich { get; set; }

    public string? DanToc { get; set; }

    public string? TonGiao { get; set; }

    public string? MaSoThue { get; set; }

    public string? CapBac { get; set; }

    public DateTime? NgayVao { get; set; }

    public DateTime? NgayVaoChinhThuc { get; set; }

    public string? SoTaiKhoan { get; set; }

    public string? TenTaiKhoan { get; set; }

    public string? NganHang { get; set; }

    public string? ChiNhanh { get; set; }

    public DateTime? HocVanTuNgay { get; set; }

    public DateTime? HocVanDenNgay { get; set; }

    public string? TrinhDo { get; set; }

    public string? NoiDung { get; set; }

    public bool? GioiTinh { get; set; }

    public string? Avatar { get; set; }

    public string? SipUser { get; set; }

    public string? PasswordApp { get; set; }

    public string? GroupTypeId { get; set; }

    public string? SipUserCcall { get; set; }

    public string? PasswordAppCcall { get; set; }

    public int? Typeuser { get; set; }

    public string? FileUpload { get; set; }

    public bool? IsConnectHrm { get; set; }

    public bool? IsManagerHrm { get; set; }

    public string? IdsNguoiTheoDoi { get; set; }

    public string? Language { get; set; }

    public string? FcmToken { get; set; }

    public string? Platform { get; set; }

    public int? PositionId { get; set; }

    public int? CountLogin { get; set; }

    public string? DoopageStaffId { get; set; }

    public string? FacebookId { get; set; }
}
