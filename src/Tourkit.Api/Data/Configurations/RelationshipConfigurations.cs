using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tourkit.Api.Data.Entities;

namespace Tourkit.Api.Data.Configurations;

// Các quan hệ dưới đây không có FOREIGN KEY trong DB, nên scaffold không sinh ra — khai báo bằng tay.
// EF chỉ dùng chúng để dịch Include/navigation thành JOIN; không có migration nào tạo FK thật.
// Cột FK đều nullable → quan hệ optional → EF dịch thành LEFT JOIN (giữ lại dòng mồ côi).

public sealed class TourCustomerConfiguration : IEntityTypeConfiguration<TourCustomer>
{
    public void Configure(EntityTypeBuilder<TourCustomer> builder)
    {
        builder.HasOne(tc => tc.Customer)
               .WithMany(c => c.TourCustomers)
               .HasForeignKey(tc => tc.CustomerId);
    }
}

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasOne(o => o.Customer)
               .WithMany(c => c.Orders)
               .HasForeignKey(o => o.CustomerId);
    }
}

public sealed class TourSellerConfiguration : IEntityTypeConfiguration<TourSeller>
{
    public void Configure(EntityTypeBuilder<TourSeller> builder)
    {
        // tour_sellers không có PRIMARY KEY nên scaffold sinh HasNoKey(). Cột id là IDENTITY và duy nhất
        // (121.798 giá trị khác nhau) → dùng làm khóa để entity tham gia được quan hệ.
        builder.HasKey(ts => ts.Id);

        builder.HasOne(ts => ts.TourSample)
               .WithMany(s => s.TourSellers)
               .HasForeignKey(ts => ts.TourId);

        builder.HasOne(ts => ts.User)
               .WithMany()
               .HasForeignKey(ts => ts.UserId);
    }
}
