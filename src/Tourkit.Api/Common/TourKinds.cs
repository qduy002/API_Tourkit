namespace Tourkit.Api.Common;

/// <summary>
/// Luật "polymorphic association" của DemoStaging222:
/// cột tour_id trong tour_customers / Orders / tour_itineraries trỏ tới bảng nào phụ thuộc cột loại đi kèm
/// (booking_type / Booking_type / tourType):
///   - loại 2 (tour mẫu / tour FIT, mã TOURFIT__…) → bảng tour_samples
///   - loại khác → bảng tours
/// Id của hai bảng trùng dải nhau, nên nối mà quên điều kiện loại vẫn ra kết quả — nhưng SAI tour.
/// </summary>
public static class TourKinds
{
    public const byte FitBookingType = 2;

    public const string Fit = "fit";
    public const string Group = "group";

    public static string FromBookingType(int? bookingType) => bookingType == FitBookingType ? Fit : Group;
}
