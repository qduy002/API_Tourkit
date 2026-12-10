using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Tourkit.Api.Data.Entities;

namespace Tourkit.Api.Data;

public partial class TourkitDbContext : DbContext
{
    public TourkitDbContext(DbContextOptions<TourkitDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActivityLogsNewVersion> ActivityLogsNewVersions { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerSource> CustomerSources { get; set; }

    public virtual DbSet<CustomerType> CustomerTypes { get; set; }

    public virtual DbSet<NPaymentVoucher> NPaymentVouchers { get; set; }

    public virtual DbSet<NReceiptVoucher> NReceiptVouchers { get; set; }

    public virtual DbSet<NotificationOfEachUser> NotificationOfEachUsers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderChi> OrderChis { get; set; }

    public virtual DbSet<Provider> Providers { get; set; }

    public virtual DbSet<Tour> Tours { get; set; }

    public virtual DbSet<TourCustomer> TourCustomers { get; set; }

    public virtual DbSet<TourSample> TourSamples { get; set; }

    public virtual DbSet<TourSeller> TourSellers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<ActivityLogsNewVersion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Activity__3213E83F61E9C733");

            entity.ToTable("ActivityLogsNewVersion");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CauserId).HasColumnName("causer_id");
            entity.Property(e => e.CauserType)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasDefaultValue("user")
                .HasColumnName("causer_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Event)
                .HasMaxLength(255)
                .HasColumnName("event");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.LogName)
                .HasMaxLength(255)
                .HasColumnName("log_name");
            entity.Property(e => e.NewData).HasColumnName("new_data");
            entity.Property(e => e.OldData).HasColumnName("old_data");
            entity.Property(e => e.Properties).HasColumnName("properties");
            entity.Property(e => e.SubjectId).HasColumnName("subject_id");
            entity.Property(e => e.SubjectType)
                .HasMaxLength(255)
                .HasColumnName("subject_type");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__customer__3213E83FAD4A5978")
                .HasFillFactor(80);

            entity.ToTable("customers", tb =>
                {
                    tb.HasTrigger("trg_InsertNotificationAfterInsertCustomer");
                    tb.HasTrigger("trg_customers_Change");
                });

            entity.HasIndex(e => new { e.PhoneNumber, e.IdType, e.IdStatus, e.InsDttm, e.InsUid, e.Status, e.Birthday, e.CustomerTypeId, e.CustomerSourceId, e.CustomerCode, e.MarketId, e.City, e.LeadCustomerId, e.TrashStatus }, "customers_index").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(250)
                .HasColumnName("address");
            entity.Property(e => e.AudVer).HasColumnName("AUD_VER");
            entity.Property(e => e.Birthday).HasColumnName("birthday");
            entity.Property(e => e.City)
                .HasDefaultValue(0)
                .HasColumnName("city");
            entity.Property(e => e.Ctv)
                .HasMaxLength(250)
                .HasColumnName("ctv");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(100)
                .HasColumnName("customer_code");
            entity.Property(e => e.CustomerGroupId).HasColumnName("customer_group_id");
            entity.Property(e => e.CustomerSourceId)
                .HasDefaultValue(1)
                .HasColumnName("customer_source_id");
            entity.Property(e => e.CustomerTaxCode)
                .HasMaxLength(250)
                .HasColumnName("customer_tax_code");
            entity.Property(e => e.CustomerTypeId).HasColumnName("customer_type_id");
            entity.Property(e => e.CustomerUnitName).HasColumnName("customer_unit_name");
            entity.Property(e => e.DataServices).HasColumnName("dataServices");
            entity.Property(e => e.Email)
                .HasMaxLength(225)
                .HasColumnName("email");
            entity.Property(e => e.ExpirationDate).HasColumnName("expiration_date");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.FullName)
                .HasMaxLength(250)
                .HasColumnName("full_name");
            entity.Property(e => e.GenDer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("gen_der");
            entity.Property(e => e.IdNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("id_number");
            entity.Property(e => e.IdStatus).HasColumnName("id_status");
            entity.Property(e => e.IdType).HasColumnName("id_type");
            entity.Property(e => e.IdsNguoiTheoDoi).HasMaxLength(250);
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.ImageV2).HasColumnName("image_v2");
            entity.Property(e => e.InitialCustomerTypeId).HasColumnName("initial_customer_type_id");
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.LicenseDate).HasColumnName("license_date");
            entity.Property(e => e.LinkFb)
                .HasMaxLength(300)
                .HasColumnName("linkFB");
            entity.Property(e => e.MarketId)
                .HasMaxLength(100)
                .HasColumnName("marketId");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.PancakeCustomerId)
                .HasMaxLength(250)
                .HasColumnName("pancake_customer_id");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone_number");
            entity.Property(e => e.Rank).HasColumnName("rank");
            entity.Property(e => e.ResponseDataJson).HasColumnName("response_data_json");
            entity.Property(e => e.Signature).HasColumnName("signature");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("('1')")
                .HasColumnName("status");
            entity.Property(e => e.TagCustomer)
                .HasMaxLength(255)
                .HasColumnName("tagCustomer");
            entity.Property(e => e.TempBalance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("temp_balance");
            entity.Property(e => e.TrashStatus).HasColumnName("trash_status");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");

            entity.HasOne(d => d.CustomerSource).WithMany(p => p.Customers)
                .HasForeignKey(d => d.CustomerSourceId)
                .HasConstraintName("FK_customers_customer_source");

            entity.HasOne(d => d.CustomerType).WithMany(p => p.Customers)
                .HasForeignKey(d => d.CustomerTypeId)
                .HasConstraintName("FK_customers_customer_type");
        });

        modelBuilder.Entity<CustomerSource>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__customer__3213E83F471146CA")
                .HasFillFactor(80);

            entity.ToTable("customer_source", tb => tb.HasTrigger("trg_customer_source_Change"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AllowDelete).HasDefaultValue(true);
            entity.Property(e => e.AllowUpdate).HasDefaultValue(true);
            entity.Property(e => e.AudVer).HasColumnName("AUD_VER");
            entity.Property(e => e.CtSource)
                .HasMaxLength(150)
                .HasColumnName("ct_source");
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.Status)
                .HasDefaultValue(1)
                .HasColumnName("status");
            entity.Property(e => e.UpdDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
        });

        modelBuilder.Entity<CustomerType>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(80);

            entity.ToTable("customer_type", tb => tb.HasTrigger("trg_customer_type_Change"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AllowDelete).HasDefaultValue(true);
            entity.Property(e => e.AllowUpdate).HasDefaultValue(true);
            entity.Property(e => e.AudVer).HasColumnName("AUD_VER");
            entity.Property(e => e.CtName)
                .HasMaxLength(150)
                .HasColumnName("ct_name");
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.NumberSort).HasDefaultValue(0);
            entity.Property(e => e.Status)
                .HasDefaultValue(1)
                .HasColumnName("status");
            entity.Property(e => e.UpdDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
        });

        modelBuilder.Entity<NPaymentVoucher>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__N_Paymen__3214EC07DA973270")
                .HasFillFactor(80);

            entity.ToTable("N_PaymentVoucher", tb =>
                {
                    tb.HasTrigger("trg_InsertNotificationAfterInsertUpdatePaymentVoucher");
                    tb.HasTrigger("trg_N_PaymentVoucher_Change");
                });

            entity.HasIndex(e => new { e.OrderId, e.VoucherDttm, e.Status, e.InsUid, e.InsDttm, e.LoaiPhieuThu, e.OrderProviderMoneyId }, "INX_NPaymentVoucher_OrderId").HasFillFactor(80);

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.AudDttm)
                .HasColumnType("datetime")
                .HasColumnName("AUD_DTTM");
            entity.Property(e => e.AudUid).HasColumnName("AUD_UID");
            entity.Property(e => e.ChangeVoucher).HasDefaultValue(0);
            entity.Property(e => e.DateCreator)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileUpload).HasColumnName("fileUpload");
            entity.Property(e => e.IdPaymentMethod).HasDefaultValue(0);
            entity.Property(e => e.IdsNguoiTheoDoi).HasMaxLength(250);
            entity.Property(e => e.InsDttm)
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.IsSingle).HasDefaultValue(false);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.OrderId).HasColumnName("Order_Id");
            entity.Property(e => e.OrderProviderMoneyId).HasColumnName("Order_Provider_Money_Id");
            entity.Property(e => e.ParentId).HasDefaultValue(0);
            entity.Property(e => e.Partner).HasMaxLength(500);
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(255)
                .HasColumnName("Payment_Method");
            entity.Property(e => e.PaymentMoney)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Payment_Money");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Phone_Number");
            entity.Property(e => e.PrePayment).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProviderServiceOrderId)
                .HasDefaultValue(0)
                .HasColumnName("Provider_Service_Order_Id");
            entity.Property(e => e.ReceiverName)
                .HasMaxLength(255)
                .HasColumnName("Receiver_Name");
            entity.Property(e => e.Signature).HasColumnName("signature");
            entity.Property(e => e.TotalMoneyByChilds)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TourGuideId).HasDefaultValue(0);
            entity.Property(e => e.VoucherCode)
                .HasMaxLength(255)
                .HasColumnName("Voucher_Code");
            entity.Property(e => e.VoucherDttm)
                .HasColumnType("datetime")
                .HasColumnName("Voucher_Dttm");
            entity.Property(e => e.VoucherTitle)
                .HasMaxLength(255)
                .HasColumnName("Voucher_Title");
        });

        modelBuilder.Entity<NReceiptVoucher>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__N_Receip__3214EC075E6EAFF5")
                .HasFillFactor(80);

            entity.ToTable("N_ReceiptVoucher", tb =>
                {
                    tb.HasTrigger("trg_InsertNotificationAfterInsertReceiptVoucher");
                    tb.HasTrigger("trg_N_ReceiptVoucher_Change");
                });

            entity.HasIndex(e => new { e.OrderId, e.VoucherDttm, e.OrderChiId, e.Status, e.InsUid, e.InsDttm, e.LoaiPhieuChi, e.OrderProviderMoneyId }, "INX_NReceiptVoucher_OrderChiId").HasFillFactor(80);

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.AudDttm)
                .HasColumnType("datetime")
                .HasColumnName("AUD_DTTM");
            entity.Property(e => e.AudUid).HasColumnName("AUD_UID");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IdPaymentMethod).HasDefaultValue(0);
            entity.Property(e => e.IdUserSign).HasMaxLength(255);
            entity.Property(e => e.InsDttm)
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.IsFundDeduction).HasDefaultValue(false);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.OrderChiId).HasColumnName("Order_Chi_Id");
            entity.Property(e => e.OrderId)
                .HasDefaultValue(0)
                .HasColumnName("Order_Id");
            entity.Property(e => e.OrderProviderMoneyId).HasColumnName("Order_Provider_Money_Id");
            entity.Property(e => e.ParentId).HasDefaultValue(0);
            entity.Property(e => e.Partner).HasMaxLength(500);
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(255)
                .HasColumnName("Payment_Method");
            entity.Property(e => e.PaymentMoney)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Payment_Money");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Phone_Number");
            entity.Property(e => e.PreReceipt).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ReceiverName)
                .HasMaxLength(255)
                .HasColumnName("Receiver_Name");
            entity.Property(e => e.TotalMoneyByChilds)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TourGuideId).HasDefaultValue(0);
            entity.Property(e => e.TrangThaiChi).HasDefaultValue(1);
            entity.Property(e => e.UserApproveDepartment)
                .HasMaxLength(255)
                .HasColumnName("UserApprove_Department");
            entity.Property(e => e.VoucherCode)
                .HasMaxLength(255)
                .HasColumnName("Voucher_Code");
            entity.Property(e => e.VoucherDttm)
                .HasColumnType("datetime")
                .HasColumnName("Voucher_Dttm");
            entity.Property(e => e.VoucherTitle)
                .HasMaxLength(255)
                .HasColumnName("Voucher_Title");
        });

        modelBuilder.Entity<NotificationOfEachUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC07786EE07E");

            entity.ToTable("NotificationOfEachUser", tb => tb.HasTrigger("trg_SendToPushDb"));

            entity.HasIndex(e => new { e.UserId, e.IsRead, e.InsDttm }, "IX_NotificationOfEachUser_UserId_IsRead_Date").IsDescending(false, false, true);

            entity.Property(e => e.CheckApproval).HasDefaultValue(0);
            entity.Property(e => e.Content).HasMaxLength(255);
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.ReferenceCode).HasMaxLength(255);
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__Orders__3214EC07A9784AB4")
                .HasFillFactor(80);

            entity.ToTable(tb => tb.HasTrigger("trg_Orders_Change"));

            entity.HasIndex(e => new { e.TourId, e.BookingType, e.CustomerId, e.Status, e.InsUid, e.InsDttm, e.IsGhiNhanDongTien }, "Orders_index").HasFillFactor(80);

            entity.Property(e => e.ApprovedRevenue)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ApprovedRevenueSingle)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ApprovedSpent)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ApprovedSpentSingle).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AudDttm)
                .HasColumnType("datetime")
                .HasColumnName("AUD_DTTM");
            entity.Property(e => e.AudUid).HasColumnName("AUD_UID");
            entity.Property(e => e.BookingType).HasColumnName("Booking_type");
            entity.Property(e => e.CustomerId).HasColumnName("Customer_Id");
            entity.Property(e => e.InsDttm)
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TotalChiDkMoneySale)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_ChiDK_Money_Sale");
            entity.Property(e => e.TotalChiMoney)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Chi_Money");
            entity.Property(e => e.TotalChiMoneySale)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Chi_Money_Sale");
            entity.Property(e => e.TotalRefund)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalRevenueRoot).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalSpentRoot).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalThuMoney)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Thu_Money");
            entity.Property(e => e.TourId).HasColumnName("Tour_Id");
            entity.Property(e => e.UnapprovedRevenue)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnapprovedSpent)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
        });

        modelBuilder.Entity<OrderChi>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__Order_Ch__3213E83F2E839DB7")
                .HasFillFactor(80);

            entity.ToTable("Order_Chi", tb => tb.HasTrigger("trg_Order_Chi_Change"));

            entity.HasIndex(e => new { e.OrderId, e.TypeService }, "Order_Chi_ReportProvider_index").HasFillFactor(80);

            entity.HasIndex(e => new { e.OrderId, e.ProviderId, e.ServiceId, e.TypeService }, "Order_Chi_index").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CheckEmail)
                .HasDefaultValue(0)
                .HasColumnName("check_email");
            entity.Property(e => e.Coc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("coc");
            entity.Property(e => e.DateSigned)
                .HasColumnType("datetime")
                .HasColumnName("date_signed");
            entity.Property(e => e.ExpectedCost)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FileUpload).HasColumnName("fileUpload");
            entity.Property(e => e.IndexDay).HasDefaultValue(0);
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.NameSigned)
                .HasMaxLength(250)
                .HasColumnName("name_signed");
            entity.Property(e => e.OrderId).HasColumnName("Order_Id");
            entity.Property(e => e.ProviderId).HasColumnName("provider_id");
            entity.Property(e => e.ServiceCodeInTour).HasMaxLength(250);
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.SortNumber).HasDefaultValue(0);
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Surcharge)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TimeSendMailProvider).HasColumnType("datetime");
            entity.Property(e => e.TitleDay).HasMaxLength(255);
            entity.Property(e => e.TotalChi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("total_chi");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
            entity.Property(e => e.Vat)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VAT");
        });

        modelBuilder.Entity<Provider>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__provider__3213E83F18A836BF")
                .HasFillFactor(80);

            entity.ToTable("providers", tb =>
                {
                    tb.HasTrigger("trg_InsertNotificationAfterInsertTourGuide");
                    tb.HasTrigger("trg_providers_Change");
                });

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasColumnName("address");
            entity.Property(e => e.AudVer)
                .HasDefaultValueSql("('0')")
                .HasColumnName("AUD_VER");
            entity.Property(e => e.BankName).HasMaxLength(250);
            entity.Property(e => e.BankUserAccount).HasMaxLength(250);
            entity.Property(e => e.BankUserName).HasMaxLength(250);
            entity.Property(e => e.BuildYear).HasMaxLength(100);
            entity.Property(e => e.CarType).HasColumnName("car_type");
            entity.Property(e => e.City)
                .HasMaxLength(150)
                .HasColumnName("city");
            entity.Property(e => e.ClassHotelId).HasColumnName("class_hotel_id");
            entity.Property(e => e.ContactPersonInformation)
                .HasMaxLength(250)
                .HasColumnName("contact_person_information");
            entity.Property(e => e.Country)
                .HasMaxLength(150)
                .HasColumnName("country");
            entity.Property(e => e.DataServices).HasColumnName("dataServices");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EmailContact)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("email_contact");
            entity.Property(e => e.FileUpload).HasColumnName("fileUpload");
            entity.Property(e => e.Frequency).HasDefaultValue(0);
            entity.Property(e => e.Gender).HasDefaultValue(0);
            entity.Property(e => e.HtTypeId).HasColumnName("ht_type_id");
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.Languages).HasMaxLength(255);
            entity.Property(e => e.Linkpolicy).HasColumnName("linkpolicy");
            entity.Property(e => e.Logo)
                .HasMaxLength(255)
                .HasColumnName("logo");
            entity.Property(e => e.MarketId)
                .HasMaxLength(250)
                .HasColumnName("marketId");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.PhoneContact)
                .HasMaxLength(250)
                .HasColumnName("phone_contact");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(250)
                .HasColumnName("phone_number");
            entity.Property(e => e.ProviderCode)
                .HasMaxLength(200)
                .HasColumnName("provider_code");
            entity.Property(e => e.ProviderName)
                .HasMaxLength(100)
                .HasColumnName("provider_name");
            entity.Property(e => e.Rate).HasColumnName("rate");
            entity.Property(e => e.Skill).HasMaxLength(255);
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(255)
                .HasColumnName("tax_code");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
            entity.Property(e => e.Website)
                .HasMaxLength(500)
                .HasColumnName("website");
        });

        modelBuilder.Entity<Tour>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__tours__3213E83F43E67C57")
                .HasFillFactor(80);

            entity.ToTable("tours", tb =>
                {
                    tb.HasTrigger("trg_InsertNotificationAfterInsertUpdateTour");
                    tb.HasTrigger("trg_tours_Change");
                });

            entity.HasIndex(e => new { e.TourCode, e.BookingDate, e.DepartureDate, e.EndDate, e.TourType, e.Status, e.InsDttm, e.MaYeuCau, e.InsUid, e.MarketId }, "toursearch").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AmountAdults).HasColumnName("amount_adults");
            entity.Property(e => e.AmountChildren).HasColumnName("amount_children");
            entity.Property(e => e.AudVer)
                .HasDefaultValueSql("('0')")
                .HasColumnName("AUD_VER");
            entity.Property(e => e.BookingDate)
                .HasColumnType("datetime")
                .HasColumnName("booking_date");
            entity.Property(e => e.BookingTicketId).HasColumnName("bookingTicketId");
            entity.Property(e => e.ChangeTour).HasColumnName("changeTour");
            entity.Property(e => e.CheckList).HasColumnName("checkList");
            entity.Property(e => e.ChiTietKichBanId)
                .HasDefaultValue(0)
                .HasColumnName("ChiTietKichBan_Id");
            entity.Property(e => e.DateClosedComission).HasColumnType("datetime");
            entity.Property(e => e.DateImportant)
                .HasColumnType("datetime")
                .HasColumnName("Date_important");
            entity.Property(e => e.DepartureDate)
                .HasColumnType("datetime")
                .HasColumnName("departure_date");
            entity.Property(e => e.DepartureTime).HasColumnName("departure_time");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.FileUpload).HasColumnName("fileUpload");
            entity.Property(e => e.GoiDichVu).HasColumnName("goi_dich_vu");
            entity.Property(e => e.IdsNguoiTheoDoi).HasMaxLength(250);
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.IsGhiNhanDongTien).HasDefaultValue(0);
            entity.Property(e => e.KichBanId)
                .HasDefaultValue(0)
                .HasColumnName("KichBan_Id");
            entity.Property(e => e.LoaiHinh).HasColumnName("loai_hinh");
            entity.Property(e => e.MaYeuCau)
                .HasMaxLength(250)
                .HasColumnName("ma_yeu_cau");
            entity.Property(e => e.ManagerIds).HasMaxLength(250);
            entity.Property(e => e.MarketId).HasColumnName("marketId");
            entity.Property(e => e.NgayDenHanTt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NgayDenHanTT");
            entity.Property(e => e.PaidDate)
                .HasColumnType("datetime")
                .HasColumnName("paid_date");
            entity.Property(e => e.ParentId).HasColumnName("parentId");
            entity.Property(e => e.PhanThu).HasColumnName("phan_thu");
            entity.Property(e => e.QuoteSample).HasMaxLength(10);
            entity.Property(e => e.Services).HasColumnName("services");
            entity.Property(e => e.SoLuong)
                .HasColumnType("decimal(18, 1)")
                .HasColumnName("so_luong");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.StatusComission).HasDefaultValue(0);
            entity.Property(e => e.TienChuaPhuThu)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("tien_chua_phu_thu");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.TourCode)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("tour_code");
            entity.Property(e => e.TourType).HasColumnName("tour_type");
            entity.Property(e => e.TypeOf).HasColumnName("typeOf");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
        });

        modelBuilder.Entity<TourCustomer>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__tour_cus__3213E83F1AB43E4E")
                .HasFillFactor(80);

            entity.ToTable("tour_customers", tb =>
                {
                    tb.HasTrigger("trg_InsertNotificationAfterInsertTourCustomers");
                    tb.HasTrigger("trg_tour_customers_Change");
                });

            entity.HasIndex(e => new { e.TourId, e.CustomerId, e.BookingType, e.InsUid, e.IsMainContact, e.Status }, "IDX_TourSample_TourCustomer").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AmountChildren).HasColumnName("amount_children");
            entity.Property(e => e.AmountChildrenOld)
                .HasDefaultValue(0)
                .HasColumnName("amount_children_old");
            entity.Property(e => e.AmountChildrenSmall).HasColumnName("amount_children_small");
            entity.Property(e => e.AmountChildrenSmallOld)
                .HasDefaultValue(0)
                .HasColumnName("amount_children_small_old");
            entity.Property(e => e.AudVer).HasColumnName("AUD_VER");
            entity.Property(e => e.BabySurcharge)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("baby_surcharge");
            entity.Property(e => e.BookingDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("booking_date");
            entity.Property(e => e.BookingTicketId).HasColumnName("bookingTicketId");
            entity.Property(e => e.BookingType)
                .HasDefaultValueSql("('1')")
                .HasComment("1: tour le, 2: tour mau")
                .HasColumnName("booking_type");
            entity.Property(e => e.ChildsAge).HasColumnName("childs_age");
            entity.Property(e => e.ChildsSurcharge)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("childs_surcharge");
            entity.Property(e => e.ChildsSurchargeSmall)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("childs_surcharge_small");
            entity.Property(e => e.CodeTaagency)
                .HasMaxLength(255)
                .HasColumnName("codeTAAgency");
            entity.Property(e => e.Comission)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("comission");
            entity.Property(e => e.ComissionBaby)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("comission_baby");
            entity.Property(e => e.ComissionChilds)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("comission_childs");
            entity.Property(e => e.ComissionChildsSmall)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("comission_childs_small");
            entity.Property(e => e.CustomerId).HasColumnName("customer_id");
            entity.Property(e => e.DataServices).HasColumnName("dataServices");
            entity.Property(e => e.DateFingerprinting)
                .HasColumnType("datetime")
                .HasColumnName("date_fingerprinting");
            entity.Property(e => e.DateReception)
                .HasColumnType("datetime")
                .HasColumnName("date_reception");
            entity.Property(e => e.DateSignature).HasColumnType("datetime");
            entity.Property(e => e.Discount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("discount");
            entity.Property(e => e.DiscountBaby)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("discount_baby");
            entity.Property(e => e.DiscountChilds)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("discount_childs");
            entity.Property(e => e.DiscountChildsSmall)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("discount_childs_small");
            entity.Property(e => e.IdPaymentMethod).HasDefaultValue(0);
            entity.Property(e => e.IdTaagency).HasColumnName("idTAAgency");
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.IsMainContact)
                .IsRequired()
                .HasDefaultValueSql("('0')")
                .HasColumnName("is_main_contact");
            entity.Property(e => e.Note).HasColumnName("note");
            entity.Property(e => e.NoteBaby).HasColumnName("note_baby");
            entity.Property(e => e.NoteChilds).HasColumnName("note_childs");
            entity.Property(e => e.NoteChildsSmall).HasColumnName("note_childs_small");
            entity.Property(e => e.Partner)
                .HasMaxLength(100)
                .HasColumnName("partner");
            entity.Property(e => e.PlacePickdown)
                .HasMaxLength(255)
                .HasColumnName("place_pickdown");
            entity.Property(e => e.PlacePickup)
                .HasMaxLength(255)
                .HasColumnName("place_pickup");
            entity.Property(e => e.PriceBaby)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_baby");
            entity.Property(e => e.PriceChildSmall)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_child_small");
            entity.Property(e => e.PriceChilds)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_childs");
            entity.Property(e => e.PricePerSlot)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_per_slot");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.QuantityBaby).HasColumnName("quantity_baby");
            entity.Property(e => e.QuantityBabyOld)
                .HasDefaultValue(0)
                .HasColumnName("quantity_baby_old");
            entity.Property(e => e.QuantityOld)
                .HasDefaultValue(0)
                .HasColumnName("quantity_old");
            entity.Property(e => e.ReservationCode)
                .HasMaxLength(250)
                .HasColumnName("reservation_code");
            entity.Property(e => e.SeatSelected)
                .HasMaxLength(255)
                .HasColumnName("seat_selected");
            entity.Property(e => e.Signature).HasColumnName("signature");
            entity.Property(e => e.SignatureXndv).HasColumnName("signature_xndv");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Surcharge)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("surcharge");
            entity.Property(e => e.TimeRemaining)
                .HasColumnType("datetime")
                .HasColumnName("timeRemaining");
            entity.Property(e => e.TimeSendMailCustomer).HasColumnType("datetime");
            entity.Property(e => e.TourId).HasColumnName("tour_id");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
            entity.Property(e => e.UpfrontAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("upfront_amount");
            entity.Property(e => e.UsersConfirmRate).HasMaxLength(250);
        });

        modelBuilder.Entity<TourSample>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__tour_sam__3213E83F3FAFCAA2")
                .HasFillFactor(80);

            entity.ToTable("tour_samples", tb =>
                {
                    tb.HasTrigger("trg_InsertOrUpdateNotificationAfterTourSample");
                    tb.HasTrigger("trg_tour_samples_Change");
                });

            entity.HasIndex(e => new { e.TourCode, e.BookingDate, e.DepartureDate, e.EndDate, e.Status, e.BookingDays, e.InsDttm, e.InsUid, e.TourType }, "IndexTourSample");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AudVer)
                .HasDefaultValueSql("('0')")
                .HasColumnName("AUD_VER");
            entity.Property(e => e.BookingDate)
                .HasColumnType("datetime")
                .HasColumnName("booking_date");
            entity.Property(e => e.BookingDays)
                .HasColumnType("datetime")
                .HasColumnName("booking_days");
            entity.Property(e => e.CarSeat)
                .HasMaxLength(255)
                .HasColumnName("car_seat");
            entity.Property(e => e.CommissionAdults)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("commission_adults");
            entity.Property(e => e.CommissionBaby)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("commission_baby");
            entity.Property(e => e.CommissionChilds)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("commission_childs");
            entity.Property(e => e.CommissionChildsSmall)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("commission_childs_small");
            entity.Property(e => e.DepartureDate)
                .HasColumnType("datetime")
                .HasColumnName("departure_date");
            entity.Property(e => e.Discount)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EndDate)
                .HasColumnType("datetime")
                .HasColumnName("end_date");
            entity.Property(e => e.FileUpload).HasColumnName("fileUpload");
            entity.Property(e => e.FlightItinerary).HasColumnName("flight_itinerary");
            entity.Property(e => e.IdsNguoiTheoDoi).HasMaxLength(250);
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.LinkItinerarys).HasColumnName("linkItinerarys");
            entity.Property(e => e.MarketId)
                .HasMaxLength(250)
                .HasColumnName("marketId");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.NumerOfSlots).HasColumnName("numer_of_slots");
            entity.Property(e => e.OversoldSeats).HasColumnName("oversold_seats");
            entity.Property(e => e.ParentTourIdFromPricing).HasDefaultValue(0);
            entity.Property(e => e.PlacePickDownVehicle).HasColumnName("placePickDownVehicle");
            entity.Property(e => e.PlacePickDownVehicleBack).HasColumnName("placePickDownVehicleBack");
            entity.Property(e => e.PlacePickUpVehicle).HasColumnName("placePickUpVehicle");
            entity.Property(e => e.PlacePickUpVehicleGo).HasColumnName("placePickUpVehicleGo");
            entity.Property(e => e.PlacePickdown)
                .HasMaxLength(252)
                .HasColumnName("place_pickdown");
            entity.Property(e => e.PlacePickup)
                .HasMaxLength(255)
                .HasColumnName("place_pickup");
            entity.Property(e => e.PriceBaby)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_baby");
            entity.Property(e => e.PriceChilds)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_childs");
            entity.Property(e => e.PriceChildsSmall)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_childs_small");
            entity.Property(e => e.PricePerSlot)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price_per_slot");
            entity.Property(e => e.ReversationTime).HasColumnName("Reversation_Time");
            entity.Property(e => e.Services).HasColumnName("services");
            entity.Property(e => e.Status)
                .HasDefaultValue((short)1)
                .HasColumnName("status");
            entity.Property(e => e.Title).HasColumnName("title");
            entity.Property(e => e.TourCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tour_code");
            entity.Property(e => e.TourGuide)
                .HasMaxLength(250)
                .HasColumnName("tourGuide");
            entity.Property(e => e.TourPrice)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TourType)
                .HasDefaultValue(2)
                .HasColumnName("tour_type");
            entity.Property(e => e.Transportation).HasColumnName("transportation");
            entity.Property(e => e.TypeCommissionAdults).HasColumnName("type_commission_adults");
            entity.Property(e => e.TypeCommissionBaby).HasColumnName("type_commission_baby");
            entity.Property(e => e.TypeCommissionChilds).HasColumnName("type_commission_childs");
            entity.Property(e => e.TypeCommissionChildsSmall).HasColumnName("type_commission_childs_small");
            entity.Property(e => e.TypeOf).HasColumnName("typeOf");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
        });

        modelBuilder.Entity<TourSeller>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tour_sellers", tb => tb.HasTrigger("trg_tour_sellers_Change"));

            entity.HasIndex(e => new { e.TourId, e.UserId }, "UK_TourSellers")
                .IsUnique()
                .HasFillFactor(80);

            entity.HasIndex(e => new { e.TourId, e.UserId, e.InsDttm }, "tour_sellers_index").HasFillFactor(80);

            entity.Property(e => e.AudVer).HasColumnName("AUD_VER");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.InsDttm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.Status)
                .HasDefaultValue((short)1)
                .HasComment("1 active, 4: xoa")
                .HasColumnName("status");
            entity.Property(e => e.TourId).HasColumnName("tour_id");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
            entity.Property(e => e.UserId).HasColumnName("user_id");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__users__3213E83FE312F39E")
                .HasFillFactor(80);

            entity.ToTable("users", tb => tb.HasTrigger("trg_users_Change"));

            entity.HasIndex(e => e.DoopageStaffId, "IX_users_doopage_staff_id").HasFilter("([doopage_staff_id] IS NOT NULL)");

            entity.HasIndex(e => new { e.Id, e.FullName, e.UserName, e.ChiNhanh }, "users_index").HasFillFactor(80);

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AudVer).HasColumnName("AUD_VER");
            entity.Property(e => e.CapBac).HasMaxLength(250);
            entity.Property(e => e.Cccd)
                .HasMaxLength(250)
                .HasColumnName("CCCD");
            entity.Property(e => e.ChiNhanh).HasMaxLength(250);
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DanToc).HasMaxLength(250);
            entity.Property(e => e.DoopageStaffId)
                .HasMaxLength(100)
                .HasColumnName("doopage_staff_id");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FacebookId)
                .HasMaxLength(100)
                .HasColumnName("facebookId");
            entity.Property(e => e.FcmToken)
                .HasMaxLength(500)
                .HasColumnName("fcm_token");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
            entity.Property(e => e.GroupTypeId).HasMaxLength(250);
            entity.Property(e => e.HocVanDenNgay)
                .HasColumnType("datetime")
                .HasColumnName("HocVan_DenNgay");
            entity.Property(e => e.HocVanTuNgay)
                .HasColumnType("datetime")
                .HasColumnName("HocVan_TuNgay");
            entity.Property(e => e.HonNhan).HasDefaultValue(false);
            entity.Property(e => e.IdsNguoiTheoDoi).HasMaxLength(250);
            entity.Property(e => e.InsDttm)
                .HasColumnType("datetime")
                .HasColumnName("INS_DTTM");
            entity.Property(e => e.InsUid).HasColumnName("INS_UID");
            entity.Property(e => e.IsFullPermission).HasDefaultValueSql("(NULL)");
            entity.Property(e => e.IsManagerHrm).HasDefaultValue(false);
            entity.Property(e => e.Language).HasMaxLength(50);
            entity.Property(e => e.MaSoThue).HasMaxLength(250);
            entity.Property(e => e.NganHang).HasMaxLength(250);
            entity.Property(e => e.NgayCap).HasColumnType("datetime");
            entity.Property(e => e.NgaySinh).HasColumnType("datetime");
            entity.Property(e => e.NgayVao).HasColumnType("datetime");
            entity.Property(e => e.NgayVaoChinhThuc).HasColumnType("datetime");
            entity.Property(e => e.NoiCap).HasMaxLength(250);
            entity.Property(e => e.NoiDung).HasMaxLength(250);
            entity.Property(e => e.Noisinh).HasMaxLength(250);
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasDefaultValueSql("(NULL)");
            entity.Property(e => e.PasswordApp).HasMaxLength(250);
            entity.Property(e => e.PasswordAppCcall).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.Platform)
                .HasMaxLength(10)
                .HasColumnName("platform");
            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.QuocTich).HasMaxLength(250);
            entity.Property(e => e.SipUser).HasMaxLength(50);
            entity.Property(e => e.SipUserCcall).HasMaxLength(50);
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(250);
            entity.Property(e => e.Status).HasDefaultValueSql("('2')");
            entity.Property(e => e.TenTaiKhoan).HasMaxLength(250);
            entity.Property(e => e.TonGiao).HasMaxLength(250);
            entity.Property(e => e.TrinhDo).HasMaxLength(50);
            entity.Property(e => e.Typeuser).HasColumnName("typeuser");
            entity.Property(e => e.UpdDttm)
                .HasColumnType("datetime")
                .HasColumnName("UPD_DTTM");
            entity.Property(e => e.UpdUid).HasColumnName("UPD_UID");
            entity.Property(e => e.UserName)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("user_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
