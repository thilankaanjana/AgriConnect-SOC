using FarmerService.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FarmerService.Data;

public partial class FarmerDbContext : DbContext
{
    public FarmerDbContext()
    {
    }

    public FarmerDbContext(DbContextOptions<FarmerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CropOrder> CropOrders { get; set; }

    public virtual DbSet<Croplisting> Croplistings { get; set; }

    public virtual DbSet<Farmer> Farmers { get; set; }

    public virtual DbSet<FarmerNotification> FarmerNotifications { get; set; }

    public virtual DbSet<OrderInfo> OrderInfos { get; set; }

    public virtual DbSet<Supplyrequest> Supplyrequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CropOrder>(entity =>
        {
            entity.HasKey(e => e.CropOrderId).HasName("PRIMARY");

            entity.ToTable("crop_order");

            entity.HasIndex(e => e.BuyerUserId, "idx_croporder_buyer");

            entity.HasIndex(e => e.CropId, "idx_croporder_crop");

            entity.Property(e => e.CropOrderId).HasColumnName("CropOrderID");
            entity.Property(e => e.BuyerContact).HasMaxLength(15);
            entity.Property(e => e.BuyerEmail).HasMaxLength(100);
            entity.Property(e => e.BuyerName).HasMaxLength(100);
            entity.Property(e => e.BuyerNote).HasMaxLength(500);
            entity.Property(e => e.BuyerRole)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Buyer'");
            entity.Property(e => e.BuyerUserId).HasColumnName("BuyerUserID");
            entity.Property(e => e.CropId).HasColumnName("CropID");
            entity.Property(e => e.DeliveryAddressLine1).HasMaxLength(250);
            entity.Property(e => e.DeliveryAddressLine2).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddressLine3).HasMaxLength(100);
            entity.Property(e => e.DeliveryDistrict).HasMaxLength(50);
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.OrderedQty).HasPrecision(10);
            entity.Property(e => e.TotalAmount).HasPrecision(12);
            entity.Property(e => e.UnitPriceAtOrder).HasPrecision(10);

            entity.HasOne(d => d.Crop).WithMany(p => p.CropOrders)
                .HasForeignKey(d => d.CropId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_croporder_crop");
        });

        modelBuilder.Entity<Croplisting>(entity =>
        {
            entity.HasKey(e => e.CropId).HasName("PRIMARY");

            entity.ToTable("croplisting");

            entity.HasIndex(e => e.FarmerId, "idx_croplisting_farmer");

            entity.HasIndex(e => e.Status, "idx_croplisting_status");

            entity.Property(e => e.CropId).HasColumnName("CropID");
            entity.Property(e => e.AvailableQty).HasPrecision(10);
            entity.Property(e => e.ContactNo).HasMaxLength(20);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.CropImage).HasMaxLength(255);
            entity.Property(e => e.CropName).HasMaxLength(100);
            entity.Property(e => e.ExpiryDate).HasColumnType("date");
            entity.Property(e => e.FarmerId).HasColumnName("FarmerID");
            entity.Property(e => e.HarvestDate).HasColumnType("date");
            entity.Property(e => e.Location).HasMaxLength(150);
            entity.Property(e => e.QtyText).HasMaxLength(50);
            entity.Property(e => e.QualityLabel)
                .HasMaxLength(50)
                .HasDefaultValueSql("''");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Available'");
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasDefaultValueSql("'kg'");
            entity.Property(e => e.UnitPrice).HasPrecision(10);
            entity.Property(e => e.Variety).HasMaxLength(100);

            entity.HasOne(d => d.Farmer).WithMany(p => p.Croplistings)
                .HasForeignKey(d => d.FarmerId)
                .HasConstraintName("fk_croplisting_farmer");
        });

        modelBuilder.Entity<Farmer>(entity =>
        {
            entity.HasKey(e => e.FarmerId).HasName("PRIMARY");

            entity.ToTable("farmer");

            entity.HasIndex(e => e.District, "idx_farmer_district");

            entity.HasIndex(e => e.ContactNo, "uq_farmer_contact").IsUnique();

            entity.HasIndex(e => e.Email, "uq_farmer_email").IsUnique();

            entity.Property(e => e.FarmerId).HasColumnName("FarmerID");
            entity.Property(e => e.AccountStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.AddressLine1).HasMaxLength(250);
            entity.Property(e => e.AddressLine2).HasMaxLength(100);
            entity.Property(e => e.AddressLine3).HasMaxLength(100);
            entity.Property(e => e.ContactNo).HasMaxLength(15);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.ProfilePic).HasMaxLength(255);
        });

        modelBuilder.Entity<FarmerNotification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PRIMARY");

            entity.ToTable("farmer_notification");

            entity.HasIndex(e => e.FarmerId, "idx_farmer_notif_farmer");

            entity.HasIndex(e => e.IsRead, "idx_farmer_notif_read");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.FarmerId).HasColumnName("FarmerID");
            entity.Property(e => e.Link).HasMaxLength(255);
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
            entity.Property(e => e.ReferenceType).HasMaxLength(50);
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasDefaultValueSql("'Notification'");

            entity.HasOne(d => d.Farmer).WithMany(p => p.FarmerNotifications)
                .HasForeignKey(d => d.FarmerId)
                .HasConstraintName("fk_farmer_notif_farmer");
        });

        modelBuilder.Entity<OrderInfo>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("order_info");

            entity.HasIndex(e => e.SupplierId, "idx_order_supplier");

            entity.HasIndex(e => e.QuotationId, "uq_order_quotation").IsUnique();

            entity.HasIndex(e => e.RequestId, "uq_order_request").IsUnique();

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Processing'");
            entity.Property(e => e.QuotationId).HasColumnName("QuotationID");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.TotalAmount).HasPrecision(12);

            entity.HasOne(d => d.Request).WithOne(p => p.OrderInfo)
                .HasForeignKey<OrderInfo>(d => d.RequestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_order_request");
        });

        modelBuilder.Entity<Supplyrequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PRIMARY");

            entity.ToTable("supplyrequest");

            entity.HasIndex(e => e.DeliveryDistrict, "idx_supplyrequest_district");

            entity.HasIndex(e => e.FarmerId, "idx_supplyrequest_farmer");

            entity.HasIndex(e => e.AssignedOfficerId, "idx_supplyrequest_officer");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.AssignedOfficerId).HasColumnName("AssignedOfficerID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryAddressLine1).HasMaxLength(250);
            entity.Property(e => e.DeliveryAddressLine2).HasMaxLength(100);
            entity.Property(e => e.DeliveryAddressLine3).HasMaxLength(100);
            entity.Property(e => e.DeliveryDistrict).HasMaxLength(50);
            entity.Property(e => e.ExpectedDate).HasColumnType("date");
            entity.Property(e => e.FarmerId).HasColumnName("FarmerID");
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(100)
                .HasDefaultValueSql("'General'");
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.RequiredQty).HasPrecision(10);
            entity.Property(e => e.ReviewNote).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pending Verification'");
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasDefaultValueSql("'kg'");

            entity.HasOne(d => d.Farmer).WithMany(p => p.Supplyrequests)
                .HasForeignKey(d => d.FarmerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_supplyrequest_farmer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}