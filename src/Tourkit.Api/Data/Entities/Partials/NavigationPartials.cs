namespace Tourkit.Api.Data.Entities;

// Navigation property tự thêm cho các quan hệ mà DB KHÔNG khai báo foreign key (nên scaffold không sinh ra).
// Cấu hình quan hệ tương ứng nằm trong Data/Configurations.
//
// Cố ý KHÔNG có navigation TourCustomer.Tour / Order.Tour: tour_id trỏ tới tours HOẶC tour_samples tùy booking_type
// (xem Common/TourKinds). EF chỉ biết "một FK → một bảng", nên mọi chỗ cần tour phải tự viết phép nối có điều kiện loại.

public partial class Customer
{
    public virtual ICollection<TourCustomer> TourCustomers { get; set; } = new List<TourCustomer>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

public partial class TourCustomer
{
    public virtual Customer? Customer { get; set; }
}

public partial class Order
{
    public virtual Customer? Customer { get; set; }
}

public partial class TourSample
{
    /// <summary>tour_sellers chỉ gắn với tour mẫu/FIT (stored procedure thật nối tour_sellers → tour_samples).</summary>
    public virtual ICollection<TourSeller> TourSellers { get; set; } = new List<TourSeller>();
}

public partial class TourSeller
{
    public virtual TourSample? TourSample { get; set; }

    public virtual User? User { get; set; }
}
