using Microsoft.EntityFrameworkCore;
using SupplierService.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SupplierService.Data;

public partial class SupplierDbContext : DbContext
{
    public SupplierDbContext()
    {
    }

    public SupplierDbContext(DbContextOptions<SupplierDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<Inventory> Inventories { get; set; }

    public virtual DbSet<InventoryStockHistory> InventoryStockHistories { get; set; }

    public virtual DbSet<Quotation> Quotations { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierNotification> SupplierNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.DeliveryId).HasName("PRIMARY");

            entity.ToTable("delivery");

            entity.HasIndex(e => e.OrderId, "uq_delivery_order").IsUnique();

            entity.HasIndex(e => e.QuotationId, "uq_delivery_quotation").IsUnique();

            entity.Property(e => e.DeliveryId).HasColumnName("DeliveryID");
            entity.Property(e => e.DeliveredDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryStatus)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Processing'");
            entity.Property(e => e.DispatchedDate).HasColumnType("datetime");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.QuotationId).HasColumnName("QuotationID");
            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Quotation).WithOne(p => p.Delivery)
                .HasForeignKey<Delivery>(d => d.QuotationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_delivery_quotation");
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("PRIMARY");

            entity.ToTable("inventory");

            entity.HasIndex(e => e.ItemCategory, "idx_inventory_category");

            entity.HasIndex(e => e.SupplierId, "idx_inventory_supplier");

            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.ExpiryDate).HasColumnType("date");
            entity.Property(e => e.ItemCategory)
                .HasMaxLength(100)
                .HasDefaultValueSql("'General'");
            entity.Property(e => e.ItemImage).HasMaxLength(255);
            entity.Property(e => e.ItemName).HasMaxLength(150);
            entity.Property(e => e.QtyInStock).HasPrecision(10);
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasDefaultValueSql("'kg'");
            entity.Property(e => e.UnitPrice).HasPrecision(10);
            entity.Property(e => e.UpdatedAt)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("fk_inventory_supplier");
        });

        modelBuilder.Entity<InventoryStockHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PRIMARY");

            entity.ToTable("inventory_stock_history");

            entity.HasIndex(e => e.ItemId, "idx_stockhistory_item");

            entity.HasIndex(e => e.OrderId, "idx_stockhistory_order");

            entity.Property(e => e.HistoryId).HasColumnName("HistoryID");
            entity.Property(e => e.ChangeType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Adjustment'");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.NewQty).HasPrecision(10);
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PreviousQty).HasPrecision(10);
            entity.Property(e => e.QuantityChange).HasPrecision(10);
            entity.Property(e => e.Remarks).HasMaxLength(255);

            entity.HasOne(d => d.Item).WithMany(p => p.InventoryStockHistories)
                .HasForeignKey(d => d.ItemId)
                .HasConstraintName("fk_stockhistory_item");
        });

        modelBuilder.Entity<Quotation>(entity =>
        {
            entity.HasKey(e => e.QuotationId).HasName("PRIMARY");

            entity.ToTable("quotation");

            entity.HasIndex(e => e.FarmerId, "idx_quotation_farmer");

            entity.HasIndex(e => e.ItemId, "idx_quotation_item");

            entity.HasIndex(e => e.RequestId, "idx_quotation_request");

            entity.HasIndex(e => e.SupplierId, "idx_quotation_supplier");

            entity.HasIndex(e => new { e.SupplierId, e.RequestId }, "uq_quotation_supplier_request").IsUnique();

            entity.Property(e => e.QuotationId).HasColumnName("QuotationID");
            entity.Property(e => e.AvailableStock).HasPrecision(10);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryEstimate).HasMaxLength(100);
            entity.Property(e => e.EstimatedDeliveryDate).HasColumnType("date");
            entity.Property(e => e.FarmerId).HasColumnName("FarmerID");
            entity.Property(e => e.ItemId).HasColumnName("ItemID");
            entity.Property(e => e.QuotedPrice).HasPrecision(12);
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.ReviewNote).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pending Verification'");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");

            entity.HasOne(d => d.Item).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.ItemId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_quotation_item");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Quotations)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_quotation_supplier");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PRIMARY");

            entity.ToTable("supplier");

            entity.HasIndex(e => e.District, "idx_supplier_district");

            entity.HasIndex(e => e.ContactNo, "uq_supplier_contact").IsUnique();

            entity.HasIndex(e => e.Email, "uq_supplier_email").IsUnique();

            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.AccountStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.AddressLine1).HasMaxLength(250);
            entity.Property(e => e.AddressLine2).HasMaxLength(100);
            entity.Property(e => e.AddressLine3).HasMaxLength(100);
            entity.Property(e => e.CompanyName).HasMaxLength(120);
            entity.Property(e => e.ContactNo).HasMaxLength(15);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.ProfilePic).HasMaxLength(255);
        });

        modelBuilder.Entity<SupplierNotification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PRIMARY");

            entity.ToTable("supplier_notification");

            entity.HasIndex(e => e.IsRead, "idx_supplier_notif_read");

            entity.HasIndex(e => e.SupplierId, "idx_supplier_notif_supplier");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Link).HasMaxLength(255);
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
            entity.Property(e => e.ReferenceType).HasMaxLength(50);
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasDefaultValueSql("'Notification'");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierNotifications)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("fk_supplier_notif_supplier");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}